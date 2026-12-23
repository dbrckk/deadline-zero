using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/SpatialHash.gd (DZSpatialHash).
    /// Uniform XZ grid rebuilt every physics tick. Occupied bucket lists are recycled across
    /// rebuilds so a 100+ enemy horde does not allocate new arrays every frame. Query uses a
    /// horizontal (XZ) distance test and always clears the caller-owned result list.
    /// </summary>
    public sealed class SpatialHash<T> where T : Component
    {
        public const float MinimumCellSize = 0.5f;

        private readonly Dictionary<long, List<T>> _buckets = new Dictionary<long, List<T>>();
        private readonly Stack<List<T>> _recycled = new Stack<List<T>>();
        private float _cellSize;

        public SpatialHash(float size = 4f)
        {
            _cellSize = Mathf.Max(MinimumCellSize, size);
        }

        public float CellSize
        {
            get { return _cellSize; }
            set { _cellSize = Mathf.Max(MinimumCellSize, value); }
        }

        public int CellCount
        {
            get { return _buckets.Count; }
        }

        public void Rebuild(IReadOnlyList<T> nodes)
        {
            // Drop references to actors that have moved or died before recycling every cell.
            foreach (List<T> bucket in _buckets.Values)
            {
                bucket.Clear();
                _recycled.Push(bucket);
            }
            _buckets.Clear();
            if (nodes == null)
            {
                return;
            }
            for (int i = 0; i < nodes.Count; i++)
            {
                T node = nodes[i];
                if (node == null)
                {
                    continue;
                }
                Vector3 position = node.transform.position;
                long key = CellKey(CellX(position.x), CellZ(position.z));
                List<T> bucket;
                if (!_buckets.TryGetValue(key, out bucket))
                {
                    bucket = _recycled.Count > 0 ? _recycled.Pop() : new List<T>();
                    _buckets[key] = bucket;
                }
                bucket.Add(node);
            }
        }

        public List<T> Query(Vector3 position, float radius)
        {
            List<T> result = new List<T>();
            QueryInto(position, radius, result);
            return result;
        }

        /// <summary>
        /// Fills a caller-owned candidate list. The list is cleared even on empty queries so no
        /// stale actor references survive across frames.
        /// </summary>
        public void QueryInto(Vector3 position, float radius, List<T> result)
        {
            if (result == null)
            {
                return;
            }
            result.Clear();
            float safeRadius = Mathf.Max(0f, radius);
            int minX = CellX(position.x - safeRadius);
            int maxX = CellX(position.x + safeRadius);
            int minZ = CellZ(position.z - safeRadius);
            int maxZ = CellZ(position.z + safeRadius);
            float radiusSq = safeRadius * safeRadius;
            for (int x = minX; x <= maxX; x++)
            {
                for (int z = minZ; z <= maxZ; z++)
                {
                    List<T> bucket;
                    if (!_buckets.TryGetValue(CellKey(x, z), out bucket))
                    {
                        continue;
                    }
                    for (int i = 0; i < bucket.Count; i++)
                    {
                        T node = bucket[i];
                        if (node == null)
                        {
                            continue;
                        }
                        Vector3 delta = node.transform.position - position;
                        delta.y = 0f;
                        if (delta.sqrMagnitude <= radiusSq)
                        {
                            result.Add(node);
                        }
                    }
                }
            }
        }

        public void Clear()
        {
            foreach (List<T> bucket in _buckets.Values)
            {
                bucket.Clear();
                _recycled.Push(bucket);
            }
            _buckets.Clear();
        }

        private int CellX(float x)
        {
            return Mathf.FloorToInt(x / _cellSize);
        }

        private int CellZ(float z)
        {
            return Mathf.FloorToInt(z / _cellSize);
        }

        private static long CellKey(int x, int z)
        {
            return ((long)x << 32) ^ (uint)z;
        }
    }
}
