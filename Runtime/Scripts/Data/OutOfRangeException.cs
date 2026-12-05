// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;

namespace LCHFramework.Data
{
    public class OutOfRangeException : Exception
    {
        public OutOfRangeException()
        {
        }
        
        public OutOfRangeException(string message) : base(message)
        {
        }
    }
}