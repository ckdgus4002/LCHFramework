// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;

namespace LCHFramework.Utilities
{
    public static class IDisposableUtility
    {
        public static void DisposeAndSetDefault<T>(ref T disposable) where T : IDisposable
        {
            disposable?.Dispose();
            disposable = default;
        }
    }
}