// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor.Events;
#endif

namespace LCHFramework.Utilities
{
    public static class UnityEventUtility
    {
        public static void RemoveListener(UnityEvent unityEvent, UnityAction call)
        {
#if UNITY_EDITOR
            UnityEventTools.RemovePersistentListener(unityEvent, call);
#else
            unityEvent.RemoveListener(call);
#endif    
        }
        
        
        
        public static void AddListener(UnityEvent unityEvent, UnityAction call)
        {
#if UNITY_EDITOR
            UnityEventTools.AddPersistentListener(unityEvent, call);
#else
            unityEvent.AddListener(call);
#endif    
        }
        
        public static void AddBoolListener(UnityEvent unityEvent, UnityAction<bool> call, bool argument)
        {
#if UNITY_EDITOR
            UnityEventTools.AddBoolPersistentListener(unityEvent, call, argument);
#else
            unityEvent.AddListener(() => call.Invoke(argument));
#endif    
        }
        
        public static void AddFloatListener(UnityEvent unityEvent, UnityAction<float> call, float argument)
        {
#if UNITY_EDITOR
            UnityEventTools.AddFloatPersistentListener(unityEvent, call, argument);
#else
            unityEvent.AddListener(() => call.Invoke(argument));
#endif    
        }
        
        public static void AddIntListener(UnityEvent unityEvent, UnityAction<int> call, int argument)
        {
#if UNITY_EDITOR
            UnityEventTools.AddIntPersistentListener(unityEvent, call, argument);
#else
            unityEvent.AddListener(() => call.Invoke(argument));
#endif    
        }
        
        public static void AddObjectListener<T>(UnityEvent unityEvent, UnityAction<T> call, T argument) where T : Object
        {
#if UNITY_EDITOR
            UnityEventTools.AddObjectPersistentListener(unityEvent, call, argument);
#else
            unityEvent.AddListener(() => call.Invoke(argument));
#endif    
        }
        
        public static void AddStringListener(UnityEvent unityEvent, UnityAction<string> call, string argument)
        {
#if UNITY_EDITOR
            UnityEventTools.AddStringPersistentListener(unityEvent, call, argument);
#else
            unityEvent.AddListener(() => call.Invoke(argument));
#endif    
        }
    }
}