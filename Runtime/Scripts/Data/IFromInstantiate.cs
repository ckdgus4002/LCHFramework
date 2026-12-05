// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;

namespace LCHFramework.Data
{
    public interface IFromInstantiate
    {
        public (Transform, Vector3) FromInstantiate { get; set; }
    }
}