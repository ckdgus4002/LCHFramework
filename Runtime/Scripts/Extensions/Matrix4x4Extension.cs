// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;

namespace LCHFramework.Extensions
{
    public static class Matrix4x4Extensions
    {
        public static Matrix4x4 NewPosition(this Matrix4x4 m, Vector3 position)
            => Matrix4x4.TRS(position, m.rotation, m.lossyScale);
    }
}