// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections.Generic;

namespace LCHFramework.Utilities
{
    public static class PoolingUtility
    {
        public static void Pooling<T>(int itemCount, ref List<T> list, Func<T> createFunc, Action<T, int> actionOnAddOrNull = null, Action<T> actionOnRemoveOrNull = null)
        {
            for (var i = 0; i < Math.Max(itemCount, list.Count);)
            {
                if (i < itemCount)
                {
                    var item = list.Count <= i ? createFunc.Invoke() : list[i];
                    if (!list.Contains(item)) list.Add(item);
                    actionOnAddOrNull?.Invoke(item, i);
                    ++i;
                }
                else
                {
                    var item = list[i];
                    list.Remove(item);
                    actionOnRemoveOrNull?.Invoke(item);
                }
            }
        }
    }
}