// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using LCHFramework.Components;
using LCHFramework.Utilities;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace LCHFramework.Managers
{
    public interface ISingleton
    {
        /// False면 기존것을 유지하고, True면 기존것을 파괴합니다.
        public bool IsDestroyPrevInstance { get; }
        
        public bool IsDestroyed { get; }
    }
    
    public static class Singleton
    {
        public static void EnsureInstance<T>(T value, T prevInstanceOrNull, Action<T> setInstance, Action<T> disposeInstance) where T: class, ISingleton
        {
            var valueIsNull = value is null;
            setInstance.Invoke(prevInstanceOrNull is not null && !valueIsNull && !value.IsDestroyPrevInstance
                ? prevInstanceOrNull
                : value);
            if (prevInstanceOrNull is not null && prevInstanceOrNull != value)
            {
                var instance = valueIsNull || value.IsDestroyPrevInstance ? prevInstanceOrNull : value;
                if (!instance.IsDestroyed) disposeInstance.Invoke(instance);
            }
        }
    }
    
    public abstract class AbstractMonoSingleton : LCHMonoBehaviour, ISingleton
    {
        public virtual Object DestroyTarget => gameObject;
        
        protected virtual bool IsDontDestroyOnLoad => false;
        
        public virtual bool IsDestroyPrevInstance => true;
    }
    
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public partial class MonoSingleton<T> : AbstractMonoSingleton where T : MonoSingleton<T>
    {
        public static bool InstanceIsNull => Instance is null;
        
        public static T Instance
        {
            get => _instance == null ? Instance = FindAnyObjectByType<T>() : _instance;
            private set => Singleton.EnsureInstance(value, _instance, t => _instance = t, t => ObjectUtility.Destroy(t.DestroyTarget));
        }
        private static T _instance;
        
        
        
        protected static void InstantiateIfInstanceIsNull() => InstantiateIfInstanceIsNull(() => Resources.Load<T>(typeof(T).Name));
        
        protected static void InstantiateIfInstanceIsNull(Func<T> originalFunc) { if (InstanceIsNull) Instantiate(originalFunc.Invoke()); }
        
        protected static void CreateGameObjectIfInstanceIsNull() { if (InstanceIsNull) new GameObject(typeof(T).Name).AddComponent<T>(); }
        
        
        
        protected override void Awake()
        {
            base.Awake();

            if (!UnityEngine.Application.isPlaying) return;
            
            Instance = (object)this as T;
            
            if (Instance == this && IsDontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        
        protected virtual void OnDestroy()
        {
            if (!UnityEngine.Application.isPlaying) return;
            
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}