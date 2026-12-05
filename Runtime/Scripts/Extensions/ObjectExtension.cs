// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;

namespace LCHFramework.Extensions
{
    public static class ObjectExtension
    {
        public static bool TryIsPresent<T>(this T @object, out T result) where T : Object
            => (result = @object) != null;
    }
}