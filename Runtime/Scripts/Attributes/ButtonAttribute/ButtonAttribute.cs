// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Reflection;
using UnityEngine;

namespace LCHFramework.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : PropertyAttribute
    {
        public ButtonAttribute()
        {
            labelName = string.Empty;
        }
        
        public ButtonAttribute(string labelName)
        {
            this.labelName = labelName;
        }
        
        
        
        public string labelName;
        public MethodInfo methodInfo;
    }   
}