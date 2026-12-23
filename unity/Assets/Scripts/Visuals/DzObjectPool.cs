using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Minimal generic component pool (projectiles, XP orbs, damage marks, short FX).
    /// Idle objects stay parented under an inactive container; Get/Release never instantiate
    /// while the free list is non-empty and never destroy below the configured cap.
    /// </summary>
    public sealed class DzObjectPool<T> where T : Component
    {
        private readonly Stack<T> _idle = new Stack<T>();
        private readonly Func<T> _factory;
        private readonly Transform _root;
        private readonly int _maxSize;
        private int _created;
        private int _active;

        public int CountInactive { get { return _idle.Count; } }
        public int CountActive { get { return _active; } }
        public int CreatedCount { get { return _created; } }
        public Transform Root { get { return _root; } }

        public DzObjectPool(Func<T> factory, Transform parent = null, int prewarm = 0, int maxSize = 0)
        {
            if (factory == null)
            {
                throw new ArgumentNullException("factory");
            }
            _factory = factory;
            _maxSize = Mathf.Max(0, maxSize);

            GameObject container = new GameObject("DzPool_" + typeof(T).Name);
            if (parent != null)
            {
                container.transform.SetParent(parent, false);
            }
            _root = container.transform;

            if (prewarm > 0)
            {
                Prewarm(prewarm);
            }
        }

        public void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (_maxSize > 0 && _created >= _maxSize)
                {
                    break;
                }
                T item = Create();
                Deactivate(item);
                _idle.Push(item);
            }
        }

        public T Get()
        {
            T item;
            if (_idle.Count > 0)
            {
                item = _idle.Pop();
            }
            else
            {
                item = Create();
            }
            _active++;
            if (item != null)
            {
                item.gameObject.SetActive(true);
            }
            return item;
        }

        public T Get(Vector3 position, Quaternion rotation)
        {
            T item = Get();
            if (item != null)
            {
                item.transform.SetPositionAndRotation(position, rotation);
            }
            return item;
        }

        public void Release(T item)
        {
            if (item == null)
            {
                return;
            }
            if (_active > 0)
            {
                _active--;
            }
            if (_maxSize > 0 && _created > _maxSize)
            {
                UnityEngine.Object.Destroy(item.gameObject);
                _created--;
                return;
            }
            Deactivate(item);
            _idle.Push(item);
        }

        public void Clear()
        {
            int removed = 0;
            while (_idle.Count > 0)
            {
                T item = _idle.Pop();
                removed++;
                if (item != null)
                {
                    UnityEngine.Object.Destroy(item.gameObject);
                }
            }
            _created = Mathf.Max(0, _created - removed);
            _active = 0;
        }

        private T Create()
        {
            T item = _factory();
            _created++;
            if (item != null)
            {
                item.transform.SetParent(_root, false);
                item.gameObject.SetActive(false);
            }
            return item;
        }

        private void Deactivate(T item)
        {
            if (item == null)
            {
                return;
            }
            item.gameObject.SetActive(false);
            item.transform.SetParent(_root, false);
        }
    }
}
