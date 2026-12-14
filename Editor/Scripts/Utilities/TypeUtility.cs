// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace LCHFramework.Editor.Utilities
{
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public partial class TypeUtility<T> where T : Attribute
    {
        // ReSharper disable once StaticMemberInGenericType
        private static readonly Dictionary<Type, List<MethodInfo>> _methodInfos = new();
        public static List<MethodInfo> GetMethodInfos(Type type)
        {
            if (!_methodInfos.ContainsKey(type))
                _methodInfos[type] = TypeCache.GetMethodsWithAttribute<T>()
                    .Where(r => r.DeclaringType!.IsAssignableFrom(type)
                                || (type.BaseType!.IsGenericType && type.BaseType.GetGenericTypeDefinition() == r.DeclaringType))
                    .OrderBy(r => r.MetadataToken)
                    .ToList();
            
            return _methodInfos[type];
        }
    }
}