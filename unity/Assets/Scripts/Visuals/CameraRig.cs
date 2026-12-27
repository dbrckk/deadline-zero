using UnityEngine;
using UnityEngine.Rendering.Universal;
using DeadlineZero.Gameplay;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Port of the combat camera from godot/scripts/Main.gd (constants and _process camera block).
    /// Top-down follow camera with inertial look-ahead, boss reveal, victory beat, focus smoothing,
    /// kick shake and impact FOV pulse. Uses exponential smoothing identical to
    /// _camera_smooth_vector (previous.lerp(desired, 1 - exp(-delta * response))).
    /// </summary>
    public sealed class CameraRig : MonoBehaviour
    {
        // Exact Main.gd constants.
        public const float BaseHeight = 16.0f;
        public const float BaseTrail = 11.4f;
        public const float BaseFov = 56.0f;
        public const float LookAheadMax = 0.9f;
        public const float LookAheadResponse = 7.5f;
        public const float FocusResponse = 9.0f;
        public const float RevealHeight = 18.2f;
        public const float RevealTrail = 12.8f;
        public const float RevealFovDelta = 5.5f;
        public const float BossRevealDuration = 1.15f;
        public const float BossRevealFocus = 0.58f;

        public const float BaseFocusHeight = 0.65f;
        public const float InitialLookAtHeight = 0.6f;
        public const float LookAheadFocusWeight = 0.72f;
        public const float LookAheadDesiredWeight = 0.42f;
        public const float PositionResponse = 4.5f;
        public const float FovResponse = 5.5f;
        public const float KickDecayPerSecond = 0.95f;
        public const float KickPhaseSpeed = 38.0f;
        public const float FovPulseDecayPerSecond = 4.8f;
        public const float BossRevealFocusLift = 0.78f;
        public const float BossRevealDesiredWeight = 0.72f;

        // Victory beat constants (Main.gd _process victory branch).
        public const float VictoryBeatSeconds = 1.05f;
        public const float VictoryFocusMix = 0.56f;
        public const float VictoryFocusLift = 0.66f;
        public const float VictoryFocusWeight = 0.82f;
        public const float VictoryRevealHeight = 17.4f;
        public const float VictoryRevealTrail = 12.4f;
        public const float VictoryDesiredWeight = 0.50f;
        public const float VictoryFovBoost = 3.4f;

        public Camera Camera;
        public Transform Player;
        public Vector3 PlayerVelocity;
        public bool CameraShakeEnabled = true;
        public bool AutoTick = true;

        private Vector3 _lookAhead = Vector3.zero;
        private Vector3 _focusPosition = new Vector3(0f, BaseFocusHeight, 0f);
        private float _cameraKick;
        private float _cameraKickPhase;
        private float _impactFovPulse;
        private bool _bossRevealActive;
        private Transform _bossRevealTarget;
        private float _bossRevealLeft;
        private bool _victoryPending;
        private float _victoryBeatLeft;
        private Vector3 _victoryFocusPosition;
        private bool _victoryFocusValid;

        public Vector3 FocusPosition { get { return _focusPosition; } }
        public Vector3 LookAhead { get { return _lookAhead; } }
        public float CameraKick { get { return _cameraKick; } }
        public float ImpactFovPulse { get { return _impactFovPulse; } }
        public bool BossRevealActive { get { return _bossRevealActive && _bossRevealLeft > 0f; } }
        public bool VictoryPending { get { return _victoryPending; } }

        public float CurrentFov
        {
            get { return Camera != null ? Camera.fieldOfView : BaseFov; }
        }

        private void Awake()
        {
            if (Camera == null)
            {
                Camera = GetComponent<Camera>();
            }
        }

        /// <summary>
        /// v13: enables URP volume post-processing and temporal anti-aliasing on the gameplay camera
        /// (SMAA when flashes are reduced). Adds the URP camera data component if missing.
        /// </summary>
        public static void ApplyAntiAliasing(Camera camera, bool reduced)
        {
            if (camera == null)
            {
                return;
            }
            UniversalAdditionalCameraData data = camera.GetComponent<UniversalAdditionalCameraData>();
            if (data == null)
            {
                data = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            }
            data.renderPostProcessing = true;
            data.renderShadows = true;
            if (reduced)
            {
                data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                data.antialiasingQuality = AntialiasingQuality.Medium;
            }
            else
            {
                data.antialiasing = AntialiasingMode.TemporalAntiAliasing;
                data.antialiasingQuality = AntialiasingQuality.High;
            }
        }

        /// <summary>Positions the camera exactly like Main._ready (base height/trail, look at 0,0.6,0).</summary>
        public void Initialize(Camera camera)
        {
            if (camera != null)
            {
                Camera = camera;
            }
            _lookAhead = Vector3.zero;
            _focusPosition = new Vector3(0f, BaseFocusHeight, 0f);
            _cameraKick = 0f;
            _cameraKickPhase = 0f;
            _impactFovPulse = 0f;
            _bossRevealActive = false;
            _bossRevealTarget = null;
            _bossRevealLeft = 0f;
            _victoryPending = false;
            _victoryBeatLeft = 0f;
            _victoryFocusValid = false;
            if (Camera != null)
            {
                Camera.fieldOfView = BaseFov;
                Camera.transform.position = new Vector3(0f, BaseHeight, BaseTrail);
                LookAtPoint(new Vector3(0f, InitialLookAtHeight, 0f));
            }
        }

        public void SetPlayer(Transform player, Vector3 velocity)
        {
            Player = player;
            PlayerVelocity = velocity;
        }

        public void BeginBossReveal(Transform target)
        {
            _bossRevealTarget = target;
            _bossRevealLeft = BossRevealDuration;
            _bossRevealActive = target != null;
        }

        public void CancelBossReveal()
        {
            _bossRevealLeft = 0f;
            _bossRevealTarget = null;
            _bossRevealActive = false;
        }

        public void BeginVictoryBeat(Vector3 focusPosition)
        {
            _victoryPending = true;
            _victoryBeatLeft = VictoryBeatSeconds;
            _victoryFocusPosition = focusPosition;
            _victoryFocusValid = true;
            _bossRevealLeft = 0f;
            _bossRevealTarget = null;
            _bossRevealActive = false;
        }

        public void CancelVictoryBeat()
        {
            _victoryPending = false;
            _victoryBeatLeft = 0f;
            _victoryFocusValid = false;
        }

        public void AddKick(float amount)
        {
            if (!CameraShakeEnabled)
            {
                return;
            }
            _cameraKick = Mathf.Max(_cameraKick, amount);
        }

        public void AddFovPulse(float amount)
        {
            if (!CameraShakeEnabled)
            {
                return;
            }
            _impactFovPulse = Mathf.Max(_impactFovPulse, amount);
        }

        /// <summary>Port of Main._on_enemy_impact camera feedback.</summary>
        public void KickFromImpact(bool critical, bool killed, bool boss)
        {
            if (!CameraShakeEnabled)
            {
                return;
            }
            _cameraKick = Mathf.Max(_cameraKick, DzCombatFeel.CameraKick(critical, killed, boss));
            _impactFovPulse = Mathf.Max(_impactFovPulse, DzCombatFeel.ImpactFovPulse(critical, killed, boss));
        }

        public void SetCameraShakeEnabled(bool enabled)
        {
            CameraShakeEnabled = enabled;
            if (!enabled)
            {
                _cameraKick = 0f;
                _impactFovPulse = 0f;
            }
        }

        public void ResetEffects()
        {
            _cameraKick = 0f;
            _impactFovPulse = 0f;
            _bossRevealLeft = 0f;
            _bossRevealTarget = null;
            _bossRevealActive = false;
        }

        private void LateUpdate()
        {
            if (AutoTick)
            {
                Tick(Time.deltaTime);
            }
        }

        public void Tick(float delta)
        {
            float dt = Mathf.Max(0f, delta);
            _cameraKick = Mathf.MoveTowards(_cameraKick, 0f, dt * KickDecayPerSecond);
            _cameraKickPhase += dt * KickPhaseSpeed;
            _impactFovPulse = Mathf.MoveTowards(_impactFovPulse, 0f, dt * FovPulseDecayPerSecond);

            if (_victoryPending)
            {
                _victoryBeatLeft = Mathf.Max(0f, _victoryBeatLeft - dt);
                if (_victoryBeatLeft <= 0f)
                {
                    _victoryPending = false;
                    _victoryFocusValid = false;
                }
            }

            if (Camera == null || Player == null)
            {
                return;
            }

            // Inertial look-ahead prevents camera hunting as the survivor rapidly
            // changes strafe directions in a dense melee.
            _lookAhead = SmoothVector(_lookAhead, MotionLookAhead(PlayerVelocity), dt, LookAheadResponse);
            Vector3 focusPoint = Player.position + new Vector3(0f, BaseFocusHeight, 0f) + _lookAhead * LookAheadFocusWeight;
            Vector3 desired = Player.position + new Vector3(0f, BaseHeight, BaseTrail) + _lookAhead * LookAheadDesiredWeight;
            float targetFov = BaseFov;

            if (_victoryPending && _victoryFocusValid && _victoryBeatLeft > 0f)
            {
                _bossRevealLeft = 0f;
                _bossRevealTarget = null;
                _bossRevealActive = false;
                float victoryProgress = 1f - Mathf.Clamp01(_victoryBeatLeft / VictoryBeatSeconds);
                float victoryEnvelope = Mathf.Sin(victoryProgress * Mathf.PI);
                Vector3 victoryMidpoint = Vector3.Lerp(Player.position, _victoryFocusPosition, VictoryFocusMix);
                focusPoint = Vector3.Lerp(focusPoint, victoryMidpoint + new Vector3(0f, VictoryFocusLift, 0f), victoryEnvelope * VictoryFocusWeight);
                desired = Vector3.Lerp(desired, victoryMidpoint + new Vector3(0f, VictoryRevealHeight, VictoryRevealTrail), victoryEnvelope * VictoryDesiredWeight);
                targetFov = BaseFov + VictoryFovBoost * victoryEnvelope;
            }
            else if (_bossRevealLeft > 0f && _bossRevealTarget != null)
            {
                _bossRevealLeft = Mathf.Max(0f, _bossRevealLeft - dt);
                float normalized = Mathf.Clamp01(_bossRevealLeft / BossRevealDuration);
                float envelope = Mathf.Sin((1f - normalized) * Mathf.PI);
                Vector3 midpoint = Vector3.Lerp(Player.position, _bossRevealTarget.position, BossRevealFocus);
                focusPoint = Vector3.Lerp(focusPoint, midpoint + new Vector3(0f, BossRevealFocusLift, 0f), envelope);
                desired = Vector3.Lerp(desired, midpoint + new Vector3(0f, RevealHeight, RevealTrail), envelope * BossRevealDesiredWeight);
                targetFov = BaseFov + RevealFovDelta * envelope;
                if (_bossRevealLeft <= 0f)
                {
                    _bossRevealTarget = null;
                    _bossRevealActive = false;
                }
            }
            else
            {
                _bossRevealLeft = 0f;
                _bossRevealTarget = null;
                _bossRevealActive = false;
            }

            targetFov += _impactFovPulse;

            Vector3 kickOffset = new Vector3(Mathf.Sin(_cameraKickPhase), 0f, Mathf.Cos(_cameraKickPhase * 1.27f)) * _cameraKick;
            Transform camTransform = Camera.transform;
            Vector3 currentPosition = camTransform.position;
            camTransform.position = Vector3.Lerp(currentPosition, desired + kickOffset, 1f - Mathf.Exp(-dt * PositionResponse));
            Camera.fieldOfView = Mathf.Lerp(Camera.fieldOfView, targetFov, 1f - Mathf.Exp(-dt * FovResponse));

            // Smooth the look-at point independently of camera translation.
            _focusPosition = SmoothVector(_focusPosition, focusPoint, dt, FocusResponse);
            LookAtPoint(_focusPosition);
        }

        private void LookAtPoint(Vector3 point)
        {
            if (Camera == null)
            {
                return;
            }
            Vector3 direction = point - Camera.transform.position;
            if (direction.sqrMagnitude < 0.000001f)
            {
                return;
            }
            Camera.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        public static Vector3 SmoothVector(Vector3 previous, Vector3 desired, float delta, float response)
        {
            return Vector3.Lerp(previous, desired, 1f - Mathf.Exp(-Mathf.Max(delta, 0f) * response));
        }

        public static Vector3 MotionLookAhead(Vector3 velocity)
        {
            Vector3 planar = new Vector3(velocity.x, 0f, velocity.z);
            float speed = planar.magnitude;
            if (speed <= 0.05f)
            {
                return Vector3.zero;
            }
            return planar / speed * Mathf.Min(speed * 0.24f, LookAheadMax);
        }
    }
}
