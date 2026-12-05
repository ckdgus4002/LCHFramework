// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Linq;

namespace LCHFramework.Extensions
{
    public static class DelegateExtension
    {
        public static bool Contains(this Delegate @delegate, Delegate value) => @delegate != null && @delegate.GetInvocationList().Contains(value);
    }
}