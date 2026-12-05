// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System.Collections.Generic;
using System.Threading;

namespace LCHFramework.Utilities
{
    public static class CancellationTokenSourceUtility
    {
        public static void RestartTokenSource(ref CancellationTokenSource cancellationTokenSource)
        {
            ClearTokenSource(ref cancellationTokenSource);
            cancellationTokenSource = new CancellationTokenSource();
        }
        
        public static void ClearTokenSources(List<CancellationTokenSource> cancellationTokenSources)
        {
            while (cancellationTokenSources is { Count: > 0 })
            {
                var index = cancellationTokenSources.Count - 1;
                var cts = cancellationTokenSources[index];
                ClearTokenSource(ref cts);
                cancellationTokenSources.RemoveAt(index);
            }
        }
        
        public static void ClearTokenSource(ref CancellationTokenSource cancellationTokenSource)
        {
            if (cancellationTokenSource == null) return;
            
            if (cancellationTokenSource.Token.CanBeCanceled) cancellationTokenSource.Cancel();
            IDisposableUtility.DisposeAndSetDefault(ref cancellationTokenSource);
        }
    }
}
