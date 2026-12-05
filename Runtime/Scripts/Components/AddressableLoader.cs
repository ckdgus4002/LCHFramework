// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;
using UnityEngine.AddressableAssets;

namespace LCHFramework.Components
{
    public abstract class AddressableLoader<T> : MonoBehaviour, ILoader where T : Object 
    {
        public bool loadOnStart;
        [SerializeField] protected AssetReferenceT<T> asset;
        
        
        
        public abstract void OnClick();
    }
}