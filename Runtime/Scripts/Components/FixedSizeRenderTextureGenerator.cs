// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;

namespace LCHFramework.Components
{
    public class FixedSizeRenderTextureGenerator : RenderTextureGenerator
    {
        [SerializeField] private int width;
        [SerializeField] private int height;
        
        protected override int GetRenderTextureWidth() => width;

        protected override int GetRenderTextureHeight() => height;
    }
}