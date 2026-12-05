// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using UnityEngine;

namespace LCHFramework.Components
{
    public class Particle : LCHMonoBehaviour
    {
        public Action onStopped;
        
        
        public ParticleSystem ParticleSystem => _particleSystem == null ? _particleSystem = GetComponentInChildren<ParticleSystem>() : _particleSystem;
        private ParticleSystem _particleSystem;
        
        
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            var main = ParticleSystem.main; 
            main.stopAction = ParticleSystemStopAction.Callback;
        }
#endif
        public virtual void OnParticleSystemStopped() => onStopped?.Invoke();
        
        
        
        public virtual void Show(RectTransform parent, Vector3 position)
        {
            SetPosition(position);
            SetParent(parent);
            Show();
        }
        
        public virtual void Show(RectTransform parent)
        {
            SetParent(parent);
            Show();
        }
        
        public virtual void Show(Vector3 position)
        {
            SetPosition(position);
            Show();
        }

        public virtual void Show()
        {
            gameObject.SetActive(true);
            ParticleSystem.Play();
        }
        
        public void SetPosition(Vector3 position) => transform.position = position;
        
        private void SetParent(RectTransform parent) => transform.SetParent(parent, true);
        
        public virtual void Hide() => gameObject.SetActive(false);
    }
}