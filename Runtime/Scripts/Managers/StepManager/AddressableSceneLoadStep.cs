// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System.Threading;
using LCHFramework.Components;
using UnityEngine;

namespace LCHFramework.Managers.StepManager
{
    [RequireComponent(typeof(AddressableSceneLoader))]
    public class AddressableSceneLoadStep : EndStep
    {
        private AddressableSceneLoader AddressableSceneLoader => _addressableSceneLoader == null ? _addressableSceneLoader = GetComponent<AddressableSceneLoader>() : _addressableSceneLoader;
        private AddressableSceneLoader _addressableSceneLoader;
        
        
        
#if UNITY_EDITOR
        private void OnValidate() => AddressableSceneLoader.loadOnStart = false;
#endif
        
        
        
        protected override async Awaitable StartShowAsync(CancellationToken cancellationToken)
        {
            await base.StartShowAsync(cancellationToken);
            
            await AddressableSceneLoader.LoadAsync();
        }
    }
}