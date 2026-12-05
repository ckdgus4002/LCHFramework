// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Threading;
using UnityEngine;

namespace LCHFramework.Utilities
{
    public static class AwaitableUtility
    {
        public static Awaitable CompletedTask
        {
            get
            {
                var completionSource = new AwaitableCompletionSource();
                completionSource.SetResult();
                return completionSource.Awaitable;
            }
        }
        
        
        
        public static Awaitable WaitUntil(Func<bool> predicate, CancellationToken cancellationToken = default) => WaitWhile(() => !predicate.Invoke(), cancellationToken);
        
        public static async Awaitable WaitWhile(Func<bool> predicate, CancellationToken cancellationToken = default) { while (predicate.Invoke()) await Awaitable.NextFrameAsync(cancellationToken); }
        
        public static Awaitable<T> FromResult<T>(T result)
        {
            var completionSource = new AwaitableCompletionSource<T>();
            completionSource.SetResult(result);
            return completionSource.Awaitable;
        }
    }
}