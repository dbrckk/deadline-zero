using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Pooled additive billboard VFX (muzzle flare, impact sparks, shock rings, dash streaks).
    /// A hidden runner owns a fixed pool of camera-facing quads sharing cached
    /// DeadlineZero/DZFxBillboard materials (one per generated FX sprite). Motion and fading
    /// run in Update; spawns while EffectsReduced() emit fewer particles.
    /// </summary>
    public static class DzFx
    {
        public const int PoolSize = 40;

        public static int ActiveCount
        {
            get { return _runner != null ? _runner.ActiveCount : 0; }
        }

        public static int DebrisActiveCount
        {
            get { return _debris != null ? _debris.ActiveCount : 0; }
        }

        private static Runner _runner;
        private static DebrisField _debris;
        private static Mesh _quad;

        public static void Muzzle(Vector3 position, Vector3 direction, Color color, float scale = 1f)
        {
            Vector3 forward = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            float s = Mathf.Max(0.2f, scale);
            _runner.Spawn("fx_flare", position + forward * 0.06f, Vector3.zero, color,
                0.40f * s, 0.62f * s, 0.07f, false, 1f, 0f, 0f, 0f, 0f);
            _runner.Spawn("fx_puff", position + forward * 0.12f, forward * 0.7f + new Vector3(0f, 0.35f, 0f),
                new Color(0.62f, 0.62f, 0.64f, 0.42f), 0.10f * s, 0.34f * s, 0.26f, false, 1f, -0.4f, 1.8f, 0f,
                Random.Range(0f, 360f));
            if (DzPerformance.EffectsReduced())
            {
                return;
            }
            for (int i = 0; i < 2; i++)
            {
                Vector3 jitter = Random.insideUnitSphere * 1.4f;
                Vector3 velocity = forward * 5.5f + jitter;
                _runner.Spawn("fx_spark", position, velocity, color,
                    0.16f * s, 0.03f * s, 0.16f, false, 1f, 1.4f, 2.5f, 0f, 0f);
            }
        }

        public static void Impact(Vector3 position, Color color, float scale = 1f, bool kill = false)
        {
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            bool reduced = DzPerformance.EffectsReduced();
            float s = Mathf.Max(0.2f, scale * (kill ? 1.25f : 1f));
            _runner.Spawn("fx_flare", position, Vector3.zero, color,
                0.34f * s, 0.72f * s, 0.09f, false, 1f, 0f, 0f, 0f, 0f);
            _runner.Spawn("fx_ring", position + new Vector3(0f, 0.025f, 0f), Vector3.zero, color,
                (kill ? 0.55f : 0.34f) * s, (kill ? 2.1f : 1.15f) * s, kill ? 0.36f : 0.24f,
                true, 1f, 0f, 0f, 0f, 0f);
            int sparks = (kill ? 8 : 4) / (reduced ? 2 : 1);
            if (kill)
            {
                Scorch(new Vector3(position.x, 0.03f, position.z), 0.9f * s);
                ShardBurst(position, color, s);
                int puffs = reduced ? 1 : 3;
                for (int i = 0; i < puffs; i++)
                {
                    Vector3 offset = new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(0.15f, 0.55f), Random.Range(-0.25f, 0.25f)) * s;
                    _runner.Spawn("fx_puff", position + offset, new Vector3(0f, Random.Range(0.25f, 0.55f), 0f),
                        new Color(0.55f, 0.50f, 0.45f, 0.55f), 0.30f * s, 0.95f * s, Random.Range(0.36f, 0.52f),
                        false, 1f, -0.4f, 1.5f, 0f, Random.Range(0f, 360f));
                }
            }
            for (int i = 0; i < sparks; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.85f + 0.15f;
                Vector3 velocity = dir.normalized * Random.Range(2.4f, 5.2f) * s;
                float life = Random.Range(0.20f, 0.38f);
                _runner.Spawn("fx_spark", position, velocity, color,
                    Random.Range(0.09f, 0.15f) * s, 0.02f * s, life, false, 1f, 4.0f, 1.6f, 0f, 0f);
            }
        }

        public static void DashBurst(Vector3 position, Color color, float scale = 1f)
        {
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            bool reduced = DzPerformance.EffectsReduced();
            float s = Mathf.Max(0.2f, scale);
            _runner.Spawn("fx_ring", position + new Vector3(0f, 0.06f, 0f), Vector3.zero, color,
                0.45f * s, 1.75f * s, 0.30f, true, 1f, 0f, 0f, 0f, 0f);
            if (reduced)
            {
                return;
            }
            for (int i = 0; i < 6; i++)
            {
                float angle = (i / 6f) * Mathf.PI * 2f + Random.Range(-0.3f, 0.3f);
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 velocity = dir * Random.Range(1.8f, 3.2f) + new Vector3(0f, 0.35f, 0f);
                _runner.Spawn("fx_streak", position + new Vector3(0f, 0.18f, 0f), velocity, color,
                    0.55f * s, 0.20f * s, 0.20f, false, 4.2f, 0f, 2.0f, 0f, 2.4f);
            }
            for (int i = 0; i < 3; i++)
            {
                float angle = (i / 3f) * Mathf.PI * 2f + 0.4f;
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                _runner.Spawn("fx_puff", position + dir * 0.18f + new Vector3(0f, 0.12f, 0f),
                    dir * 0.9f + new Vector3(0f, 0.22f, 0f), new Color(0.58f, 0.60f, 0.62f, 0.42f),
                    0.26f * s, 0.78f * s, Random.Range(0.30f, 0.42f), false, 1f, -0.35f, 1.8f, 0f,
                    Random.Range(0f, 360f));
            }
        }

        public static void Collect(Vector3 position, Color color, float scale = 1f)
        {
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            bool reduced = DzPerformance.EffectsReduced();
            float s = Mathf.Max(0.2f, scale);
            _runner.Spawn("fx_ring", position + new Vector3(0f, 0.04f, 0f), Vector3.zero, color,
                0.25f * s, 0.95f * s, 0.28f, true, 1f, 0f, 0f, 0f, 0f);
            _runner.Spawn("fx_flare", position, Vector3.zero, color,
                0.25f * s, 0.58f * s, 0.12f, false, 1f, 0f, 0f, 0f, 0f);
            int sparks = reduced ? 2 : 5;
            for (int i = 0; i < sparks; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.9f + 0.25f;
                Vector3 velocity = dir.normalized * Random.Range(1.2f, 2.6f) * s;
                _runner.Spawn("fx_spark", position, velocity, color,
                    Random.Range(0.07f, 0.11f) * s, 0.02f * s, Random.Range(0.22f, 0.34f),
                    false, 1f, 1.2f, 2.0f, 0f, 0f);
            }
        }

        public static void Ember(Vector3 position, Color color, float scale = 1f)
        {
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            float s = Mathf.Max(0.2f, scale);
            Vector3 drift = new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(0.9f, 1.8f), Random.Range(-0.35f, 0.35f)) * s;
            _runner.Spawn("fx_spark", position, drift, color, Random.Range(0.07f, 0.11f) * s, 0.015f * s,
                Random.Range(0.28f, 0.44f), false, 1f, -0.55f, 1.4f, 0f, 0f);
        }

        public static void Shock(Vector3 position, Color color, float scale = 1f)
        {
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            float s = Mathf.Max(0.2f, scale);
            _runner.Spawn("fx_flare", position, Vector3.zero, color, 0.14f * s, 0.34f * s, 0.08f,
                false, 1f, 0f, 0f, 0f, 0f);
            int streaks = DzPerformance.EffectsReduced() ? 1 : 2;
            for (int i = 0; i < streaks; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y *= 0.35f;
                if (dir.sqrMagnitude < 0.01f)
                {
                    dir = Vector3.right;
                }
                _runner.Spawn("fx_streak", position, dir.normalized * Random.Range(1.6f, 2.8f) * s, color,
                    Random.Range(0.26f, 0.38f) * s, 0.08f * s, 0.12f, false, 3.2f, 0f, 3.0f, 0f,
                    Random.Range(-40f, 40f));
            }
        }

        public static void Puff(Vector3 position, Color color, float scale = 1f)
        {
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            float s = Mathf.Max(0.2f, scale);
            Vector3 drift = new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(0.25f, 0.5f), Random.Range(-0.15f, 0.15f)) * s;
            _runner.Spawn("fx_puff", position, drift, color, 0.32f * s, 0.95f * s,
                Random.Range(0.32f, 0.5f), false, 1f, -0.45f, 1.6f, 0f, Random.Range(0f, 360f));
        }

        public static void Scorch(Vector3 position, float scale = 1f)
        {
            EnsureRunner();
            if (_runner == null)
            {
                return;
            }
            float s = Mathf.Max(0.35f, scale);
            for (int i = 0; i < 2; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-0.22f, 0.22f), 0.02f, Random.Range(-0.22f, 0.22f)) * s;
                _runner.Spawn("fx_puff", position + offset, Vector3.zero,
                    new Color(0.10f, 0.09f, 0.08f, 0.52f), 0.75f * s, 1.25f * s, 3.4f, true, 1f, 0f, 0.35f,
                    0f, Random.Range(0f, 360f));
            }
        }

        /// <summary>v13: throws additive 3D cube shards that bounce and shrink (kill feedback).</summary>
        public static void ShardBurst(Vector3 position, Color color, float scale = 1f)
        {
            EnsureDebris();
            if (_debris == null)
            {
                return;
            }
            bool reduced = DzPerformance.EffectsReduced();
            _debris.Burst(position, color, Mathf.Max(0.25f, scale), reduced ? 2 : 6);
        }

        public static void ResetForProbe()
        {
            if (_runner != null)
            {
                GameObject go = _runner.gameObject;
                _runner = null;
                if (Application.isPlaying)
                {
                    Object.Destroy(go);
                }
                else
                {
                    Object.DestroyImmediate(go);
                }
            }
            if (_debris != null)
            {
                GameObject go = _debris.gameObject;
                _debris = null;
                if (Application.isPlaying)
                {
                    Object.Destroy(go);
                }
                else
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        private static void EnsureDebris()
        {
            if (_debris != null)
            {
                return;
            }
            GameObject host = new GameObject("DzDebrisPool");
            if (Application.isPlaying)
            {
                Object.DontDestroyOnLoad(host);
            }
            _debris = host.AddComponent<DebrisField>();
            _debris.Configure();
        }

        private static void EnsureRunner()
        {
            if (_runner != null)
            {
                return;
            }
            if (_quad == null)
            {
                _quad = BuildQuadMesh();
            }
            if (_quad == null)
            {
                return;
            }
            GameObject host = new GameObject("DzFxPool");
            if (Application.isPlaying)
            {
                Object.DontDestroyOnLoad(host);
            }
            _runner = host.AddComponent<Runner>();
            _runner.Configure(_quad);
        }

        private static Mesh BuildQuadMesh()
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Quad);
            MeshFilter filter = temp.GetComponent<MeshFilter>();
            Mesh mesh = filter != null ? filter.sharedMesh : null;
            Collider collider = temp.GetComponent<Collider>();
            if (collider != null)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(collider);
                }
                else
                {
                    Object.DestroyImmediate(collider);
                }
            }
            if (Application.isPlaying)
            {
                Object.Destroy(temp);
            }
            else
            {
                Object.DestroyImmediate(temp);
            }
            return mesh;
        }

        private sealed class Particle
        {
            public GameObject Go;
            public Transform T;
            public MeshRenderer Renderer;
            public MaterialPropertyBlock Block;
            public bool Active;
            public bool Flat;
            public float Aspect;
            public float Age;
            public float Life;
            public float StartScale;
            public float EndScale;
            public float Gravity;
            public float Drag;
            public float Spin;
            public float Angle;
            public Vector3 Velocity;
            public Color Color;
        }

        private sealed class DebrisShard
        {
            public GameObject Go;
            public Transform T;
            public MeshRenderer Renderer;
            public MaterialPropertyBlock Block;
            public Vector3 Velocity;
            public Vector3 Spin;
            public Color Tint;
            public float Age;
            public float Life;
            public float Scale;
            public bool Active;
        }

        /// <summary>Bounded pool of glowing 3D cube shards with gravity and a simple ground bounce.</summary>
        private sealed class DebrisField : MonoBehaviour
        {
            private const int PoolSize = 28;
            private readonly DebrisShard[] _shards = new DebrisShard[PoolSize];
            private Mesh _cube;
            private Material _material;
            private int _next;
            private int _active;

            public int ActiveCount
            {
                get { return _active; }
            }

            public void Configure()
            {
                GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                MeshFilter filter = temp.GetComponent<MeshFilter>();
                _cube = filter != null ? filter.sharedMesh : null;
                Collider collider = temp.GetComponent<Collider>();
                if (collider != null)
                {
                    if (Application.isPlaying) Object.Destroy(collider);
                    else Object.DestroyImmediate(collider);
                }
                if (Application.isPlaying) Object.Destroy(temp);
                else Object.DestroyImmediate(temp);
                _material = DzAssetLibrary.FxMaterial("fx_spark");
            }

            public void Burst(Vector3 position, Color color, float scale, int count)
            {
                if (_cube == null)
                {
                    return;
                }
                for (int i = 0; i < count; i++)
                {
                    DebrisShard shard = null;
                    for (int attempt = 0; attempt < PoolSize; attempt++)
                    {
                        int index = (_next + attempt) % PoolSize;
                        if (_shards[index] == null || !_shards[index].Active)
                        {
                            shard = _shards[index];
                            _next = (index + 1) % PoolSize;
                            if (shard == null)
                            {
                                shard = CreateShard();
                                _shards[index] = shard;
                            }
                            break;
                        }
                    }
                    if (shard == null)
                    {
                        return;
                    }
                    Vector3 dir = Random.onUnitSphere;
                    dir.y = Mathf.Abs(dir.y) * 0.9f + 0.35f;
                    shard.Active = true;
                    _active++;
                    shard.Age = 0f;
                    shard.Life = Random.Range(0.45f, 0.75f);
                    shard.Scale = Random.Range(0.05f, 0.11f) * scale;
                    shard.Tint = color;
                    shard.T.position = position + Random.insideUnitSphere * (0.12f * scale);
                    shard.T.rotation = Random.rotation;
                    shard.T.localScale = Vector3.one * shard.Scale;
                    shard.Velocity = dir.normalized * Random.Range(2.6f, 5.4f) * scale;
                    shard.Spin = Random.onUnitSphere * Random.Range(260f, 620f);
                    shard.Go.SetActive(true);
                    shard.Block.SetColor("_Color", color);
                    shard.Renderer.SetPropertyBlock(shard.Block);
                }
            }

            private DebrisShard CreateShard()
            {
                GameObject go = new GameObject("Shard");
                go.transform.SetParent(transform, false);
                MeshFilter filter = go.AddComponent<MeshFilter>();
                filter.sharedMesh = _cube;
                MeshRenderer renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = _material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                DebrisShard shard = new DebrisShard
                {
                    Go = go,
                    T = go.transform,
                    Renderer = renderer,
                    Block = new MaterialPropertyBlock()
                };
                go.SetActive(false);
                return shard;
            }

            private void Update()
            {
                float delta = Mathf.Min(Time.deltaTime, 0.05f);
                int active = 0;
                for (int i = 0; i < PoolSize; i++)
                {
                    DebrisShard shard = _shards[i];
                    if (shard == null || !shard.Active)
                    {
                        continue;
                    }
                    shard.Age += delta;
                    if (shard.Age >= shard.Life)
                    {
                        shard.Active = false;
                        shard.Go.SetActive(false);
                        continue;
                    }
                    active++;
                    shard.Velocity += new Vector3(0f, -14f, 0f) * delta;
                    Vector3 position = shard.T.position + shard.Velocity * delta;
                    if (position.y < 0.06f)
                    {
                        position.y = 0.06f;
                        shard.Velocity = new Vector3(shard.Velocity.x * 0.72f, Mathf.Abs(shard.Velocity.y) * 0.38f, shard.Velocity.z * 0.72f);
                    }
                    shard.T.position = position;
                    shard.T.Rotate(shard.Spin * delta, Space.Self);
                    float k = 1f - shard.Age / shard.Life;
                    shard.T.localScale = Vector3.one * (shard.Scale * Mathf.Lerp(0.35f, 1f, k));
                    Color tint = shard.Tint;
                    tint.a *= Mathf.Clamp01(k * 1.4f);
                    shard.Block.SetColor("_Color", tint);
                    shard.Renderer.SetPropertyBlock(shard.Block);
                }
                _active = active;
            }
        }

        private sealed class Runner : MonoBehaviour
        {
            private readonly Particle[] _particles = new Particle[PoolSize];
            private Mesh _quad;
            private int _nextIndex;
            private int _activeCount;

            public int ActiveCount
            {
                get { return _activeCount; }
            }

            public void Configure(Mesh quad)
            {
                _quad = quad;
            }

            public void Spawn(string kind, Vector3 position, Vector3 velocity, Color color,
                float startScale, float endScale, float life, bool flat, float aspect,
                float gravity, float drag, float spin, float angle)
            {
                Particle particle = null;
                for (int attempt = 0; attempt < PoolSize; attempt++)
                {
                    int index = (_nextIndex + attempt) % PoolSize;
                    if (_particles[index] == null || !_particles[index].Active)
                    {
                        particle = _particles[index];
                        _nextIndex = (index + 1) % PoolSize;
                        if (particle == null)
                        {
                            particle = CreateParticle();
                            _particles[index] = particle;
                        }
                        break;
                    }
                }
                if (particle == null)
                {
                    int index = _nextIndex % PoolSize;
                    _nextIndex = (index + 1) % PoolSize;
                    particle = _particles[index];
                    if (particle == null)
                    {
                        particle = CreateParticle();
                        _particles[index] = particle;
                    }
                    if (particle.Active)
                    {
                        particle.Active = false;
                        _activeCount = Mathf.Max(0, _activeCount - 1);
                    }
                }
                particle.Active = true;
                _activeCount++;
                particle.Flat = flat;
                particle.Aspect = Mathf.Max(0.1f, aspect);
                particle.Age = 0f;
                particle.Life = Mathf.Max(0.02f, life);
                particle.StartScale = Mathf.Max(0.01f, startScale);
                particle.EndScale = Mathf.Max(0.01f, endScale);
                particle.Gravity = gravity;
                particle.Drag = drag;
                particle.Spin = spin;
                particle.Angle = angle;
                particle.Velocity = velocity;
                particle.Color = color;
                particle.Renderer.sharedMaterial = kind == "fx_puff"
                    ? DzAssetLibrary.SmokeMaterial(kind)
                    : DzAssetLibrary.FxMaterial(kind);
                particle.T.position = position;
                particle.Go.SetActive(true);
                particle.Block.SetColor("_Color", color);
                particle.Renderer.SetPropertyBlock(particle.Block);
                ApplyTransform(particle, 0f);
            }

            private Particle CreateParticle()
            {
                GameObject go = new GameObject("DzFxQuad");
                go.transform.SetParent(transform, false);
                MeshFilter filter = go.AddComponent<MeshFilter>();
                filter.sharedMesh = _quad;
                MeshRenderer renderer = go.AddComponent<MeshRenderer>();
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                return new Particle
                {
                    Go = go,
                    T = go.transform,
                    Renderer = renderer,
                    Block = block
                };
            }

            private void Update()
            {
                float delta = Time.deltaTime;
                Camera cam = Camera.main;
                Quaternion camRotation = cam != null ? cam.transform.rotation : Quaternion.identity;
                bool any = false;
                for (int i = 0; i < _particles.Length; i++)
                {
                    Particle particle = _particles[i];
                    if (particle == null || !particle.Active)
                    {
                        continue;
                    }
                    particle.Age += delta;
                    if (particle.Age >= particle.Life)
                    {
                        particle.Active = false;
                        _activeCount = Mathf.Max(0, _activeCount - 1);
                        particle.Go.SetActive(false);
                        continue;
                    }
                    any = true;
                    if (particle.Gravity != 0f)
                    {
                        particle.Velocity += new Vector3(0f, -particle.Gravity, 0f) * delta;
                    }
                    if (particle.Drag > 0f)
                    {
                        particle.Velocity *= Mathf.Exp(-particle.Drag * delta);
                    }
                    if (particle.Velocity.sqrMagnitude > 0.000001f)
                    {
                        particle.T.position += particle.Velocity * delta;
                    }
                    particle.Angle += particle.Spin * delta;
                    float t = Mathf.Clamp01(particle.Age / particle.Life);
                    ApplyTransform(particle, t);
                    Quaternion facing = particle.Flat
                        ? Quaternion.Euler(90f, 0f, 0f)
                        : camRotation * Quaternion.Euler(0f, 0f, particle.Angle);
                    particle.T.rotation = facing;
                    Color color = particle.Color;
                    color.a *= Mathf.Pow(1f - t, 1.35f);
                    particle.Block.SetColor("_Color", color);
                    particle.Renderer.SetPropertyBlock(particle.Block);
                }
                if (!any && _activeCount < 0)
                {
                    _activeCount = 0;
                }
            }

            private static void ApplyTransform(Particle particle, float t)
            {
                float size = Mathf.Lerp(particle.StartScale, particle.EndScale, t);
                particle.T.localScale = new Vector3(size * particle.Aspect, size, 1f);
            }
        }
    }
}
