// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace LCHFramework.Components
{
    [Serializable]
    public class ParticleObjectPool
    {
        public Transform wrapper;
        public Particle prefab;
        
        
        public ObjectPool<Particle> ObjectPool => _objectPool ??= new ObjectPool<Particle>
        (
            () =>
            {
                var t = Object.Instantiate(prefab, wrapper);
                t.onStopped += () => ObjectPool.Release(t);
                return t;
            },
            t => t.Show(),
            t => t.Hide(),
            t => t.DestroyGameObject()
        );
        private ObjectPool<Particle> _objectPool;
    }
}