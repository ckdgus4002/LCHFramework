// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace LCHFramework.Managers
{
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    internal partial class SpriteAtlasBindingManager
    {
        private static readonly Dictionary<string, SpriteAtlas> SpriteAtlases = new();
        
        
        
        [RuntimeInitializeOnLoadMethod]
        private static void InitializeOnLoadMethod()
        {
            SpriteAtlasManager.atlasRequested -= AtlasRequested;
            SpriteAtlasManager.atlasRequested += AtlasRequested;
        }
        
        private static void AtlasRequested(string tag, Action<SpriteAtlas> action)
        {
            if (SpriteAtlases.TryGetValue(tag, out var value)) action.Invoke(value);
        }
        
        public static void AddSpriteAtlas(SpriteAtlas spriteAtlas) => SpriteAtlases.Add(spriteAtlas.name, spriteAtlas);
        
        public static void RemoveSpriteAtlas(SpriteAtlas spriteAtlas)
        {
            if (spriteAtlas != null) SpriteAtlases.Remove(spriteAtlas.name);
        }
    }
}