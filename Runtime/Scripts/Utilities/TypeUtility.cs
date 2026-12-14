// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace LCHFramework.Utilities
{
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public partial class TypeUtility
    {
        public const BindingFlags MaxBindingFlags = (BindingFlags)62;
        
        private static readonly Dictionary<Type, Dictionary<int, MethodInfo>> _methodInfos = new();
        public static MethodInfo GetMethodInfo(Type type, string methodName, params Type[] argumentTypes)
        {
            var methodHash = methodName.GetHashCode() ^ argumentTypes.Aggregate(0, (hash, r) => hash ^ r.GetHashCode());
            if (_methodInfos.TryGetValue(type, out var methodInfosByHashes))
                if (methodInfosByHashes.TryGetValue(methodHash, out var methodInfo))
                    return methodInfo;
            
            if (!_methodInfos.ContainsKey(type))
                _methodInfos[type] = new Dictionary<int, MethodInfo>();
            
            for (var curType = type; curType != null; curType = curType.BaseType)
                if (curType.GetMethod(methodName, MaxBindingFlags, null, argumentTypes, null) is { } methodInfo)
                    return _methodInfos[type][methodHash] = methodInfo;

            foreach (var interfaceType in type.GetInterfaces())
                if (interfaceType.GetMethod(methodName, MaxBindingFlags, null, argumentTypes, null) is { } methodInfo)
                    return _methodInfos[type][methodHash] = methodInfo;

            return _methodInfos[type][methodHash] = null;
        }
    }
}