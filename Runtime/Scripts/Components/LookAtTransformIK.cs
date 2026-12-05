// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;

namespace LCHFramework.Components
{
    [RequireComponent(typeof(Animator))]
    public class LookAtTransformIK : MonoBehaviour
    {
        [SerializeField] private Transform target;
        
        
        private Animator Animator => _animator == null ? _animator = GetComponent<Animator>() : _animator;
        private Animator _animator;
        
        
        
        private void OnAnimatorIK(int layerIndex)
        {
            Animator.SetLookAtPosition(target.position);
            Animator.SetLookAtWeight(1);
        }
    }
}