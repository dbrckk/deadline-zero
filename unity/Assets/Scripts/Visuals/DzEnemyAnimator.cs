using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Reusable enemy animation driver ported from the authored_anim usage in
    /// godot/scripts/Enemy.gd (DZEnemy). Plays the imported zombie clips Walk, Run_Arms,
    /// Idle_Attack and Death with a single speed_scale, and owns the 13-bone lookup used by
    /// rigid enemy armor attachments. Every operation is a safe no-op when the imported model
    /// or its clips are missing, so gameplay never depends on presentation assets.
    /// </summary>
    public sealed class DzEnemyAnimator : MonoBehaviour
    {
        public const string Walk = "Walk";
        public const string Run = "Run";
        public const string RunArms = "Run_Arms";
        public const string RunAttack = "Run_Attack";
        public const string Idle = "Idle";
        public const string IdleAttack = "Idle_Attack";
        public const string Punch = "Punch";
        public const string HitReact = "HitReact";
        public const string Jump = "Jump";
        public const string Death = "Death";

        public static readonly string[] ClipNames = { Walk, Run, RunArms, RunAttack, Idle, IdleAttack, Punch, HitReact, Jump, Death };

        /// <summary>The 13 rigid armor bones of the Quaternius zombie rig.</summary>
        public static readonly string[] BoneNames =
        {
            "Hips", "Torso", "Head",
            "UpperArm.L", "UpperArm.R", "LowerArm.L", "LowerArm.R",
            "UpperLeg.L", "UpperLeg.R", "LowerLeg.L", "LowerLeg.R",
            "Foot.L", "Foot.R"
        };

        public const int BoneCount = 13;

        private enum PlaybackMode
        {
            None,
            Animator,
            ManualSample
        }

        private readonly Dictionary<string, AnimationClip> _clips = new Dictionary<string, AnimationClip>(StringComparer.Ordinal);
        private readonly Dictionary<string, Transform> _boneLookup = new Dictionary<string, Transform>(StringComparer.Ordinal);
        private readonly Transform[] _bones = new Transform[BoneCount];

        private Transform _root;
        private Animator _animator;
        private PlaybackMode _mode = PlaybackMode.None;
        private string _current = "";
        private float _speed = 1f;
        private float _time;
        private bool _hasDeathClip;
        private PlayableGraph _graph;
        private AnimationClipPlayable _clipPlayable;
        private AnimationPlayableOutput _playableOutput;
        private AnimationClip _playableClip;
        private AnimationMixerPlayable _mixer;
        private AnimationClipPlayable _fromPlayable;
        private AnimationClipPlayable _toPlayable;
        private AnimationClip _fromClip;
        private float _fromTime;
        private float _blendLeft;
        private float _blendDuration;
        private bool _useMixer;

        public bool IsBlending { get; private set; }
        public float BlendWeight { get; private set; }
        public bool SecondaryMotion { get; set; }
        public float SecondaryMotionAmount = 1f;
        public float Recoil { get { return _recoil; } }
        public bool HasAimTarget { get { return _aimEnabled; } }
        private bool _aimEnabled;
        private Vector3 _aimPoint;
        private float _aimYaw;
        private float _recoil;

        /// <summary>v14: feeds the hero aim offset (world point); disabled while no target.</summary>
        public void SetAimTarget(bool active, Vector3 worldPoint)
        {
            _aimEnabled = active;
            if (active)
            {
                _aimPoint = worldPoint;
            }
        }

        /// <summary>v14: additive recoil pulse (torso/head/arms kick back then relax).</summary>
        public void PulseRecoil(float amount = 1f)
        {
            _recoil = Mathf.Min(1.4f, _recoil + Mathf.Max(0f, amount));
        }

        public bool Available { get; private set; }
        public Transform VisualRoot { get { return _root; } }
        public string CurrentClip { get { return _current; } }

        public float Speed
        {
            get { return _speed; }
        }

        public bool HasDeathClip
        {
            get { return _hasDeathClip; }
        }

        /// <summary>Binds to an instantiated visual root and optionally registers clips.</summary>
        public void Bind(GameObject visualRoot, AnimationClip[] clips = null)
        {
            _root = visualRoot != null ? visualRoot.transform : transform;
            _clips.Clear();
            _current = "";
            _speed = 1f;
            _time = 0f;
            _hasDeathClip = false;
            DestroyGraph();

            if (clips != null)
            {
                for (int i = 0; i < clips.Length; i++)
                {
                    RegisterClip(clips[i] != null ? clips[i].name : "", clips[i]);
                }
            }

            _animator = _root != null ? _root.GetComponentInChildren<Animator>(true) : null;
            bool animatorReady = _animator != null && _animator.runtimeAnimatorController != null;
            if (animatorReady)
            {
                _mode = PlaybackMode.Animator;
            }
            else if (_clips.Count > 0)
            {
                _mode = PlaybackMode.ManualSample;
                EnsurePlayableAnimator();
            }
            else
            {
                _mode = PlaybackMode.None;
            }

            _hasDeathClip = _clips.ContainsKey(Death);
            Available = _mode != PlaybackMode.None;
            CacheBones(_root);
        }

        /// <summary>Registers a clip by its Godot/import name (Walk, Run_Arms, Idle_Attack, Death).</summary>
        public bool RegisterClip(string name, AnimationClip clip)
        {
            if (clip == null)
            {
                return false;
            }
            bool registered = false;
            if (!string.IsNullOrEmpty(name))
            {
                _clips[name] = clip;
                registered = true;
            }
            if (!string.IsNullOrEmpty(clip.name) && clip.name != name)
            {
                _clips[clip.name] = clip;
                registered = true;
            }
            // FBX sub-asset clips are commonly named "<model>|<Clip>"; index the tail so
            // hero clips (Idle_Gun, Run_Gun, Dash, Victory, ...) are found by short name.
            string clipName = !string.IsNullOrEmpty(name) ? name : (clip.name ?? "");
            int barIndex = clipName.LastIndexOf('|');
            if (barIndex >= 0 && barIndex + 1 < clipName.Length)
            {
                _clips[clipName.Substring(barIndex + 1)] = clip;
                registered = true;
            }
            string canonical = CanonicalClipName(name);
            if (canonical == null)
            {
                canonical = CanonicalClipName(clip.name);
            }
            if (canonical != null)
            {
                _clips[canonical] = clip;
                registered = true;
            }
            return registered;
        }

        /// <summary>Maps importer clip names (e.g. "zombie_basic|Walk") to the Godot clip keys.</summary>
        private static string CanonicalClipName(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }
            int bar = raw.LastIndexOf('|');
            string tail = bar >= 0 ? raw.Substring(bar + 1) : raw;
            switch (tail.Trim().ToLowerInvariant().Replace(" ", ""))
            {
                case "walk":
                    return Walk;
                case "run":
                    return Run;
                case "run_arms":
                case "runarms":
                    return RunArms;
                case "run_attack":
                case "runattack":
                    return RunAttack;
                case "idle":
                    return Idle;
                case "idle_attack":
                case "idleattack":
                    return IdleAttack;
                case "punch":
                    return Punch;
                case "hitreact":
                case "hit_react":
                    return HitReact;
                case "jump":
                    return Jump;
                case "death":
                    return Death;
                default:
                    return null;
            }
        }

        public bool HasClip(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }
            AnimationClip clip;
            if (_clips.TryGetValue(name, out clip) && clip != null)
            {
                return true;
            }
            if (_mode == PlaybackMode.Animator && _animator != null)
            {
                return _animator.HasState(0, Animator.StringToHash(name));
            }
            return false;
        }

        /// <summary>Starts a clip. Returns false (and does nothing) when the clip is missing.</summary>
        public bool Play(string name, float fade = 0.10f)
        {
            if (!Available || string.IsNullOrEmpty(name))
            {
                return false;
            }
            if (_mode == PlaybackMode.Animator && _animator != null)
            {
                int hash = Animator.StringToHash(name);
                if (_animator.HasState(0, hash))
                {
                    if (_current != name)
                    {
                        _animator.speed = _speed;
                        _animator.CrossFade(name, Mathf.Max(0f, fade));
                        _current = name;
                    }
                    return true;
                }
                // Controller lacks this state: fall back to manual sampling of an embedded clip.
                AnimationClip fallback;
                if (_clips.TryGetValue(name, out fallback) && fallback != null)
                {
                    EnsurePlayableAnimator();
                    _mode = PlaybackMode.ManualSample;
                }
                else
                {
                    return false;
                }
            }
            if (_mode != PlaybackMode.ManualSample)
            {
                return false;
            }
            AnimationClip clip;
            if (!_clips.TryGetValue(name, out clip) || clip == null)
            {
                return false;
            }
            if (_current == name)
            {
                return true;
            }
            AnimationClip previousClip = null;
            float previousTime = _time;
            AnimationClip previous;
            if (!string.IsNullOrEmpty(_current) && _clips.TryGetValue(_current, out previous) && previous != null)
            {
                previousClip = previous;
            }
            _current = name;
            _time = 0f;
            if (previousClip != null && fade > 0f && _root != null)
            {
                StartCrossfade(previousClip, previousTime, clip, Mathf.Max(fade, 0.01f));
            }
            else
            {
                EndBlendState();
                SampleManual(clip, 0f);
            }
            return true;
        }

        /// <summary>Mirrors authored_anim.speed_scale (0 freezes the current pose).</summary>
        public void SetSpeed(float speed)
        {
            _speed = Mathf.Max(0f, speed);
            if (_mode == PlaybackMode.Animator && _animator != null)
            {
                _animator.speed = _speed;
            }
        }

        public static float MoveTowards(float current, float target, float maxDelta)
        {
            if (Mathf.Abs(target - current) <= maxDelta)
            {
                return target;
            }
            return current + Mathf.Sign(target - current) * maxDelta;
        }

        private void Update()
        {
            if (_mode != PlaybackMode.ManualSample || string.IsNullOrEmpty(_current))
            {
                return;
            }
            if (_speed <= 0f)
            {
                return;
            }
            AnimationClip clip;
            if (!_clips.TryGetValue(_current, out clip) || clip == null)
            {
                return;
            }
            float delta = Time.deltaTime;
            _time = AdvanceTime(clip, _current, _time, delta * _speed);
            if (_useMixer && _graph.IsValid())
            {
                UpdateCrossfade(clip, delta);
                return;
            }
            SampleManual(clip, _time);
        }

        private float AdvanceTime(AnimationClip clip, string clipName, float time, float step)
        {
            float length = clip != null ? clip.length : 0f;
            if (length <= 0f)
            {
                return time + step;
            }
            if (clipName == Death)
            {
                return Mathf.Min(time + step, length);
            }
            return Mathf.Repeat(time + step, length);
        }

        private void StartCrossfade(AnimationClip fromClip, float fromTime, AnimationClip toClip, float duration)
        {
            if (_animator == null)
            {
                EnsurePlayableAnimator();
            }
            if (_root == null || _animator == null || fromClip == null || toClip == null)
            {
                DestroyGraph();
                SampleManual(toClip, 0f);
                return;
            }
            DestroyGraph();
            _fromClip = fromClip;
            _fromTime = Mathf.Max(0f, fromTime);
            _blendLeft = duration;
            _blendDuration = duration;
            _useMixer = true;
            IsBlending = true;
            BlendWeight = 0f;
            _graph = PlayableGraph.Create("DzEnemyAnimatorBlend");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            _fromPlayable = AnimationClipPlayable.Create(_graph, fromClip);
            _fromPlayable.SetApplyFootIK(false);
            _fromPlayable.SetApplyPlayableIK(false);
            _toPlayable = AnimationClipPlayable.Create(_graph, toClip);
            _toPlayable.SetApplyFootIK(false);
            _toPlayable.SetApplyPlayableIK(false);
            _mixer = AnimationMixerPlayable.Create(_graph, 2);
            _graph.Connect(_fromPlayable, 0, _mixer, 0);
            _graph.Connect(_toPlayable, 0, _mixer, 1);
            _playableOutput = AnimationPlayableOutput.Create(_graph, "DzClip", _animator);
            _playableOutput.SetSourcePlayable(_mixer);
            _fromPlayable.SetTime(_fromTime);
            _toPlayable.SetTime(0f);
            _mixer.SetInputWeight(0, 1f);
            _mixer.SetInputWeight(1, 0f);
            _graph.Play();
            _graph.Evaluate(0f);
        }

        private void UpdateCrossfade(AnimationClip currentClip, float delta)
        {
            float step = delta * _speed;
            _toPlayable.SetTime(_time);
            _fromTime = AdvanceTime(_fromClip, "", _fromTime, step);
            _fromPlayable.SetTime(_fromTime);
            _blendLeft -= delta;
            float progress = _blendDuration > 0f ? Mathf.Clamp01(1f - _blendLeft / _blendDuration) : 1f;
            BlendWeight = progress;
            _mixer.SetInputWeight(0, 1f - progress);
            _mixer.SetInputWeight(1, progress);
            _graph.Evaluate(0f);
            if (_blendLeft <= 0f)
            {
                EndBlendState();
                SampleManual(currentClip, _time);
            }
        }

        private void EndBlendState()
        {
            DestroyGraph();
        }

        private void EnsurePlayableAnimator()
        {
            if (_root == null)
            {
                return;
            }
            if (_animator == null || _animator.gameObject != _root.gameObject)
            {
                _animator = _root.GetComponent<Animator>();
                if (_animator == null)
                {
                    _animator = _root.gameObject.AddComponent<Animator>();
                }
            }
            _animator.runtimeAnimatorController = null;
            _animator.applyRootMotion = false;
            _animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            _animator.enabled = true;
        }

        private void SampleManual(AnimationClip clip, float time)
        {
            if (clip == null || _root == null)
            {
                return;
            }
            if (_animator == null)
            {
                EnsurePlayableAnimator();
            }
            if (!_graph.IsValid() || _playableClip != clip)
            {
                RebuildGraph(clip);
            }
            if (!_graph.IsValid())
            {
                return;
            }
            _clipPlayable.SetTime(Mathf.Max(0f, time));
            _graph.Evaluate(0f);
        }

        private void RebuildGraph(AnimationClip clip)
        {
            DestroyGraph();
            if (_animator == null || clip == null)
            {
                return;
            }
            _graph = PlayableGraph.Create("DzEnemyAnimator");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            _clipPlayable = AnimationClipPlayable.Create(_graph, clip);
            _clipPlayable.SetApplyFootIK(false);
            _clipPlayable.SetApplyPlayableIK(false);
            _playableOutput = AnimationPlayableOutput.Create(_graph, "DzClip", _animator);
            _playableOutput.SetSourcePlayable(_clipPlayable);
            _playableClip = clip;
            _graph.Play();
        }

        private void DestroyGraph()
        {
            if (_graph.IsValid())
            {
                _graph.Destroy();
            }
            _graph = default(PlayableGraph);
            _clipPlayable = default(AnimationClipPlayable);
            _playableOutput = default(AnimationPlayableOutput);
            _playableClip = null;
            _mixer = default(AnimationMixerPlayable);
            _fromPlayable = default(AnimationClipPlayable);
            _toPlayable = default(AnimationClipPlayable);
            _fromClip = null;
            _fromTime = 0f;
            _blendLeft = 0f;
            _blendDuration = 0f;
            _useMixer = false;
            IsBlending = false;
            BlendWeight = 0f;
        }

        private void OnDestroy()
        {
            DestroyGraph();
        }

        /// <summary>Probe hook: samples the current manual clip at an absolute clip time.</summary>
        public void SampleAt(float seconds)
        {
            AnimationClip clip;
            if (_mode != PlaybackMode.ManualSample || string.IsNullOrEmpty(_current)
                || !_clips.TryGetValue(_current, out clip) || clip == null)
            {
                return;
            }
            if (_useMixer || IsBlending)
            {
                EndBlendState();
            }
            SampleManual(clip, seconds);
        }

        private void LateUpdate()
        {
            if (_mode != PlaybackMode.ManualSample)
            {
                return;
            }
            float delta = Mathf.Min(Time.deltaTime, 0.05f);
            if (_recoil > 0f)
            {
                float r = _recoil;
                ApplySecondary(1, new Vector3(-2.6f * r, 0f, 0f));
                ApplySecondary(2, new Vector3(1.4f * r, 0f, 0f));
                ApplySecondary(3, new Vector3(-2.2f * r, 0f, -1.0f * r));
                ApplySecondary(4, new Vector3(-3.8f * r, 0f, 1.4f * r));
                _recoil = Mathf.Max(0f, _recoil - delta * 7.5f);
            }
            Vector3 to = _aimPoint - transform.position;
            to.y = 0f;
            float targetYaw = 0f;
            if (_aimEnabled && to.sqrMagnitude > 0.01f)
            {
                Vector3 local = transform.InverseTransformDirection(to.normalized);
                targetYaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -28f, 28f);
            }
            _aimYaw = Mathf.Lerp(_aimYaw, targetYaw, 1f - Mathf.Exp(-delta * 9f));
            if (Mathf.Abs(_aimYaw) > 0.05f)
            {
                ApplySecondary(1, new Vector3(0f, _aimYaw * 0.35f, 0f));
                ApplySecondary(2, new Vector3(0f, _aimYaw * 0.55f, 0f));
            }
            if (!SecondaryMotion || SecondaryMotionAmount <= 0f)
            {
                return;
            }
            float t = Time.time;
            float a = SecondaryMotionAmount;
            ApplySecondary(1, new Vector3(0.9f * Mathf.Sin(t * 1.7f), 0.6f * Mathf.Sin(t * 0.9f), 0.5f * Mathf.Sin(t * 1.13f)) * a);
            ApplySecondary(2, new Vector3(-0.5f * Mathf.Sin(t * 1.7f), 1.7f * Mathf.Sin(t * 0.62f + 0.7f), 0.4f * Mathf.Sin(t * 1.31f)) * a);
            ApplySecondary(3, new Vector3(0.5f * Mathf.Sin(t * 1.7f + 0.4f), 0f, 0f) * a);
            ApplySecondary(4, new Vector3(0.5f * Mathf.Sin(t * 1.7f + 0.9f), 0f, 0f) * a);
        }

        private void ApplySecondary(int boneIndex, Vector3 euler)
        {
            if (boneIndex < 0 || boneIndex >= _bones.Length)
            {
                return;
            }
            Transform bone = _bones[boneIndex];
            if (bone != null)
            {
                bone.localRotation *= Quaternion.Euler(euler);
            }
        }

        // --- Bone attachments -------------------------------------------------------------

        /// <summary>Canonical rig bone for a rigid armor piece name, or "" if unmapped.</summary>
        public static string ArmorBoneFor(string pieceName)
        {
            // Piece names emitted by tools/blender/build_enemy_armor.py -> canonical rig bones.
            if (string.IsNullOrEmpty(pieceName))
            {
                return "";
            }
            string normalized = Normalize(pieceName);
            // Tolerate Blender/Unity numeric suffixes (EnemyHelmet.001 etc.).
            if (normalized.StartsWith("enemyhelmet") || normalized == "helmet") return "Head";
            if (normalized.StartsWith("enemychest") || normalized == "chest") return "Torso";
            if (normalized.StartsWith("enemybelt") || normalized == "belt") return "Hips";
            if (normalized.StartsWith("enemyshoulderl")) return "UpperArm.L";
            if (normalized.StartsWith("enemyshoulderr")) return "UpperArm.R";
            if (normalized.StartsWith("enemybracerl")) return "LowerArm.L";
            if (normalized.StartsWith("enemybracerr")) return "LowerArm.R";
            if (normalized.StartsWith("enemythighl")) return "UpperLeg.L";
            if (normalized.StartsWith("enemythighr")) return "UpperLeg.R";
            if (normalized.StartsWith("enemygreavel")) return "LowerLeg.L";
            if (normalized.StartsWith("enemygreaver")) return "LowerLeg.R";
            if (normalized.StartsWith("enemybootl")) return "Foot.L";
            if (normalized.StartsWith("enemybootr")) return "Foot.R";
            return "";
        }

        public void CacheBones(Transform searchRoot)
        {
            if (searchRoot == null)
            {
                searchRoot = _root != null ? _root : transform;
            }
            _boneLookup.Clear();
            for (int i = 0; i < _bones.Length; i++)
            {
                _bones[i] = null;
            }
            if (searchRoot == null)
            {
                return;
            }
            Transform[] all = searchRoot.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                Transform candidate = all[i];
                if (candidate == null)
                {
                    continue;
                }
                string normalized = Normalize(candidate.name);
                for (int b = 0; b < BoneNames.Length; b++)
                {
                    if (_boneLookup.ContainsKey(BoneNames[b]))
                    {
                        continue;
                    }
                    if (normalized == Normalize(BoneNames[b]))
                    {
                        _boneLookup[BoneNames[b]] = candidate;
                        _bones[b] = candidate;
                        break;
                    }
                }
            }
        }

        public Transform Bone(string boneName)
        {
            if (string.IsNullOrEmpty(boneName))
            {
                return null;
            }
            Transform bone;
            if (_boneLookup.TryGetValue(boneName, out bone))
            {
                return bone;
            }
            // Loose lookup for names such as "UpperArm_L".
            string wanted = Normalize(boneName);
            for (int i = 0; i < BoneNames.Length; i++)
            {
                if (Normalize(BoneNames[i]) == wanted)
                {
                    return _bones[i];
                }
            }
            return null;
        }

        public Transform[] Bones
        {
            get { return _bones; }
        }

        /// <summary>How many of the 13 rig bones were resolved in the current visual.</summary>
        public int ResolvedBoneCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _bones.Length; i++)
                {
                    if (_bones[i] != null)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        /// <summary>Reparents one rigid piece under a rig bone, preserving its rest world pose.</summary>
        public Transform AttachToBone(Transform piece, string boneName)
        {
            if (piece == null)
            {
                return null;
            }
            Transform bone = Bone(boneName);
            if (bone == null)
            {
                return null;
            }
            if (piece.parent == bone)
            {
                return bone;
            }
            piece.SetParent(bone, true);
            return bone;
        }

        /// <summary>
        /// Reparents every mapped rigid armor piece under its bone. Returns the number of
        /// attachments bound (13 for the full basic/chubby armor kits).
        /// </summary>
        public int BindBoneAttachments(GameObject armorRoot)
        {
            if (armorRoot == null)
            {
                return 0;
            }
            if (_boneLookup.Count == 0)
            {
                CacheBones(_root);
            }
            if (_boneLookup.Count == 0)
            {
                return 0;
            }
            Transform armorTransform = armorRoot.transform;
            Transform[] pieces = armorTransform.GetComponentsInChildren<Transform>(true);
            int bound = 0;
            for (int i = 0; i < pieces.Length; i++)
            {
                Transform piece = pieces[i];
                if (piece == null || piece == armorTransform)
                {
                    continue;
                }
                string boneName = ArmorBoneFor(piece.name);
                if (string.IsNullOrEmpty(boneName))
                {
                    continue;
                }
                Transform bone = Bone(boneName);
                if (bone == null)
                {
                    continue;
                }
                if (piece.parent == bone)
                {
                    bound++;
                    continue;
                }
                // Never reparent an ancestor of the bone.
                if (piece.IsChildOf(bone) || bone.IsChildOf(piece))
                {
                    continue;
                }
                piece.SetParent(bone, true);
                bound++;
            }
            return bound;
        }

        private static string Normalize(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return "";
            }
            System.Text.StringBuilder builder = new System.Text.StringBuilder(name.Length);
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (c == '.' || c == '_' || c == '-' || c == ' ')
                {
                    continue;
                }
                builder.Append(char.ToLowerInvariant(c));
            }
            return builder.ToString();
        }
    }
}
