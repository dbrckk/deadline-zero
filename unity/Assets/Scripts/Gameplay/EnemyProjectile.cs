using System;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/EnemyProjectile.gd (DZEnemyProjectile): pooled hostile bolt.
    /// 4 s lifetime, 0.72 m hit radius, 8.6 m/s default speed, hot-orange (amber in
    /// colorblind mode) core/halo/trail driven by DzAccessibility.HostileBoltColor().
    /// Ticked by ProjectilePool (no own Update) so all projectile simulation shares one loop.
    /// </summary>
    public class EnemyProjectile : MonoBehaviour
    {
        public const float DEFAULT_LIFETIME = 4.0f;
        public const float DEFAULT_HIT_RADIUS = 0.72f;
        public const float DEFAULT_SPEED = 8.6f;
        public const float CORE_RADIUS = 0.13f;
        public const float HALO_RADIUS = 0.24f;
        public const float TRAIL_WIDTH = 0.07f;
        public const float TRAIL_LENGTH = 0.78f;
        public const float TRAIL_BEHIND = 0.42f;

        private Transform _core;
        private Transform _halo;
        private Transform _trail;
        private MeshRenderer _coreRenderer;
        private MeshRenderer _haloRenderer;
        private MeshRenderer _trailRenderer;
        private int _materialColorblindMode = -1;

        public Vector3 Velocity { get; private set; }
        public float Damage { get; private set; }
        public PlayerController Target { get; private set; }
        public float Lifetime { get; private set; }
        public float HitRadius { get; private set; } = DEFAULT_HIT_RADIUS;
        public bool CombatEnabled { get; set; } = true;
        public bool Resolved { get; private set; }
        public bool Active { get; private set; }

        /// <summary>Raised when the bolt reaches the player (position is the bolt position).</summary>
        public event Action<EnemyProjectile, Vector3> Impacted;

        /// <summary>Raised when the bolt expires without hitting.</summary>
        public event Action<EnemyProjectile> Expired;

        public Vector3 Position
        {
            get { return transform.position; }
        }

        /// <summary>Hostile core color: orange (1.0, 0.30, 0.08) or colorblind amber; never player cyan.</summary>
        public static Color HostileColor()
        {
            return DzAccessibility.HostileBoltColor();
        }

        public static Color CoreColor()
        {
            return Color.Lerp(HostileColor(), Color.white, 0.08f);
        }

        public static Color CoreEmissionColor()
        {
            return Color.Lerp(HostileColor(), Color.black, 0.12f);
        }

        public static Color HaloColor()
        {
            Color bolt = HostileColor();
            return new Color(bolt.r, bolt.g, bolt.b, 0.18f);
        }

        public static Color HaloEmissionColor()
        {
            return Color.Lerp(HostileColor(), Color.black, 0.18f);
        }

        public static Color TrailColor()
        {
            Color bolt = HostileColor();
            return new Color(bolt.r, bolt.g, bolt.b, 0.86f);
        }

        /// <summary>DZEnemyProjectile.configure: aims at a planar target position (default speed 8.6).</summary>
        public void Launch(Vector3 origin, Vector3 targetPosition, PlayerController chaseTarget, float amount, float speed = DEFAULT_SPEED)
        {
            EnsureVisual();
            transform.position = origin;
            Target = chaseTarget;
            Damage = amount;
            Lifetime = DEFAULT_LIFETIME;
            HitRadius = DEFAULT_HIT_RADIUS;
            Resolved = false;
            Active = true;
            CombatEnabled = true;

            Vector3 direction = targetPosition - origin;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.001f)
            {
                // Godot Vector3.FORWARD is -Z.
                direction = new Vector3(0f, 0f, -1f);
            }
            Velocity = direction.normalized * speed;
            if (Velocity.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(Velocity.normalized, Vector3.up);
            }
            gameObject.SetActive(true);
        }

        public void SetCombatEnabled(bool enabled)
        {
            CombatEnabled = enabled;
            if (!enabled)
            {
                Velocity = Vector3.zero;
            }
        }

        /// <summary>
        /// Advances the bolt. Returns true while it remains active. On hit/expiry the pool
        /// is expected to call Deactivate after this returns false.
        /// </summary>
        public bool Tick(float delta)
        {
            if (!Active || Resolved)
            {
                return false;
            }
            if (!CombatEnabled)
            {
                return true;
            }
            Lifetime -= delta;
            if (Lifetime <= 0f)
            {
                Active = false;
                Action<EnemyProjectile> expired = Expired;
                if (expired != null)
                {
                    expired(this);
                }
                return false;
            }
            transform.position = transform.position + Velocity * delta;
            if (Target == null)
            {
                return true;
            }
            Vector3 offset = Target.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude <= HitRadius * HitRadius)
            {
                HitTarget();
                return false;
            }
            return true;
        }

        private void HitTarget()
        {
            if (Resolved)
            {
                return;
            }
            Resolved = true;
            if (Target != null)
            {
                Target.TakeDamage(Damage, transform.position);
            }
            Active = false;
            Action<EnemyProjectile, Vector3> impacted = Impacted;
            if (impacted != null)
            {
                impacted(this, transform.position);
            }
        }

        public void Deactivate()
        {
            Active = false;
            Resolved = false;
            Velocity = Vector3.zero;
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }

        private void EnsureVisual()
        {
            if (_core == null)
            {
                Material coreMaterial = DzGameplayVisuals.Unlit(CoreColor(), 4.6f);
                GameObject corePart = DzGameplayVisuals.Part(
                    "HarrierBoltCore",
                    transform,
                    DzGameplayVisuals.Sphere,
                    Vector3.zero,
                    new Vector3(CORE_RADIUS * 2f, CORE_RADIUS * 2f, CORE_RADIUS * 2f),
                    coreMaterial);
                _core = corePart.transform;
                _coreRenderer = corePart.GetComponent<MeshRenderer>();

                Material haloMaterial = DzGameplayVisuals.Unlit(HaloColor(), 2.0f, true);
                GameObject haloPart = DzGameplayVisuals.Part(
                    "HarrierBoltHalo",
                    transform,
                    DzGameplayVisuals.Sphere,
                    Vector3.zero,
                    new Vector3(HALO_RADIUS * 2f, HALO_RADIUS * 2f, HALO_RADIUS * 2f),
                    haloMaterial);
                _halo = haloPart.transform;
                _haloRenderer = haloPart.GetComponent<MeshRenderer>();

                Material trailMaterial = DzGameplayVisuals.Unlit(TrailColor(), 2.9f, true);
                GameObject trailPart = DzGameplayVisuals.Part(
                    "HarrierBoltTrail",
                    transform,
                    DzGameplayVisuals.Cube,
                    new Vector3(0f, 0f, -TRAIL_BEHIND),
                    new Vector3(TRAIL_WIDTH, TRAIL_WIDTH, TRAIL_LENGTH),
                    trailMaterial);
                _trail = trailPart.transform;
                _trailRenderer = trailPart.GetComponent<MeshRenderer>();
                _materialColorblindMode = DzAccessibility.ColorblindSafe ? 1 : 0;
                return;
            }

            RefreshAccessibilityMaterials();
        }

        /// <summary>DZEnemyProjectile._sync_material_mode: recolor when colorblind mode changes.</summary>
        private void RefreshAccessibilityMaterials()
        {
            int mode = DzAccessibility.ColorblindSafe ? 1 : 0;
            if (mode == _materialColorblindMode)
            {
                return;
            }
            _materialColorblindMode = mode;
            if (_coreRenderer != null && _coreRenderer.sharedMaterial != null)
            {
                _coreRenderer.sharedMaterial.color = CoreColor();
                _coreRenderer.sharedMaterial.SetColor("_BaseColor", CoreColor());
                _coreRenderer.sharedMaterial.SetColor("_EmissionColor", CoreEmissionColor() * 4.6f);
            }
            if (_haloRenderer != null && _haloRenderer.sharedMaterial != null)
            {
                _haloRenderer.sharedMaterial.color = HaloColor();
                _haloRenderer.sharedMaterial.SetColor("_BaseColor", HaloColor());
                _haloRenderer.sharedMaterial.SetColor("_EmissionColor", HaloEmissionColor() * 2.0f);
            }
            if (_trailRenderer != null && _trailRenderer.sharedMaterial != null)
            {
                _trailRenderer.sharedMaterial.color = TrailColor();
                _trailRenderer.sharedMaterial.SetColor("_BaseColor", TrailColor());
            }
        }
    }
}
