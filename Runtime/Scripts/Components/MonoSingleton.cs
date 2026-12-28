// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections.Generic;
using System.Linq;
using LCHFramework.Extensions;
using LCHFramework.Managers;
using LCHFramework.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;
using LoadSceneMode = UnityEngine.SceneManagement.LoadSceneMode;
using SceneManager = UnityEngine.SceneManagement.SceneManager;
#if UNITY_EDITOR
using UnityEditor;
#endif
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace LCHFramework.Components
{
    [DefaultExecutionOrder(EventSystemExecutionOrder - 1)]
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public sealed partial class MonoSingleton : AbstractMonoSingleton
    {
        public const bool IsDestroyNotMonoSingletonByType = true;
        private const int EventSystemExecutionOrder = -1000;
        private static readonly Dictionary<Type, MonoSingleton> instances = new();
        
        
        
        [SerializeField] private Component singletonType;
        [SerializeField] private bool isDontDestroyOnLoad;
        [Tooltip("False면 기존것을 유지하고, True면 기존것을 파괴합니다.")]
        [SerializeField] private bool isDestroyPrevInstance = true;
        
        
        
        protected override bool IsDontDestroyOnLoad => isDontDestroyOnLoad;
        
        public override bool IsDestroyPrevInstance => isDestroyPrevInstance;
        
        public Type SingletonType => _singletonType ??= singletonType.GetType();
        private Type _singletonType;
        
        
        
#if UNITY_EDITOR
        private void OnValidate() => isDontDestroyOnLoad = isDontDestroyOnLoad && transform.parent == null;
#endif
        
        protected override void Awake()
        {
            base.Awake();

            if (!UnityEngine.Application.isPlaying) return;
            
            Singleton.EnsureInstance(this, instances.GetValueOrDefault(SingletonType), t => instances[SingletonType] = t, t => ObjectUtility.Destroy(t.DestroyTarget));
            
            var instance = instances.GetValueOrDefault(SingletonType);
            if (instance == this && IsDestroyNotMonoSingletonByType)
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
            }
            
            if (instance == this && IsDontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        
        private void OnDestroy()
        {
            if (!UnityEngine.Application.isPlaying) return;
            
            var instance = instances.GetValueOrDefault(SingletonType);
            if (instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                instances.Remove(SingletonType);
            }
        }
        
        
        
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => DestroyNotMonoSingletonByType();

        public void DestroyNotMonoSingletonByType()
#if UNITY_6000_6_OR_NEWER
            => FindObjectsByType(SingletonType, FindObjectsInactive.Include)
#else
            => FindObjectsByType(SingletonType, FindObjectsInactive.Include, FindObjectsSortMode.InstanceID)
#endif
                .Cast<Component>()
                .Where(t => t.GetComponent<MonoSingleton>() == null)
                .ForEach(t =>
                {
                    Debug.Log($"Destroy Not Mono Singleton Type: {t.transform.GetPath()}");
                    ObjectUtility.Destroy(t.gameObject);
                });
    }
    
#if UNITY_EDITOR
    [CustomEditor(typeof(MonoSingleton), true)]
    public class MonoSingletonEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.Toggle("Is Destroy Not Mono Singleton By Type", MonoSingleton.IsDestroyNotMonoSingletonByType);
            
            base.OnInspectorGUI();
        }
    }
#endif
}