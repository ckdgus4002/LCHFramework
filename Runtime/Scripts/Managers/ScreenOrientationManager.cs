// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LCHFramework.Managers
{
    public class ScreenOrientationManager : ScreenOrientationManager<ScreenOrientationManager>
    {
    }
    
    [ExecuteAlways]
    public class ScreenOrientationManager<T> : MonoSingleton<T> where T : ScreenOrientationManager<T>
    {
        public ReactiveProperty<ScreenOrientation> Value { get; } = new();
        
        
        protected override bool IsDontDestroyOnLoad => transform.parent == null;
        
        public override bool IsDestroyPrevInstance => false;
        
        protected virtual bool? IsPreferredLandscapeOrientation => LCHFramework.InstanceIsNull ? null : LCHFramework.Instance.isPreferredLandscapeOrientation;
        
        private bool DeviceOrientationSensorCurrentIsNull => DeviceOrientationSensor.current == null;
        
        
        
        protected override void OnEnable()
        {
            base.OnEnable();
            
            if (!DeviceOrientationSensorCurrentIsNull) InputSystem.EnableDevice(DeviceOrientationSensor.current);
        }
        
        protected virtual void Update()
        {
            if (!UnityEngine.Application.isEditor && UnityEngine.Screen.orientation != UnityEngine.ScreenOrientation.AutoRotation)
            {
                var orientationIndex = (int)UnityEngine.Screen.orientation;
                SetScreenOrientation((int)ScreenOrientation.LandscapeRight < orientationIndex ? Value.Value : (ScreenOrientation)orientationIndex);
            }
            else if (!UnityEngine.Application.isEditor && !DeviceOrientationSensorCurrentIsNull)
            {
                var orientationIndex = (int)DeviceOrientationSensor.current.orientation.ReadValue();
                SetScreenOrientation((int)ScreenOrientation.LandscapeRight < orientationIndex ? Value.Value : (ScreenOrientation)orientationIndex);
            }
            else
            {
                var screenAspectRatio = Screen.AspectRatio;
                var isScreenAspectRatioOne = Mathf.Approximately(screenAspectRatio, 1);
                var isPreferredLandscapeOrientation = IsPreferredLandscapeOrientation;
                SetScreenOrientation(screenAspectRatio < 1 || (isScreenAspectRatioOne && isPreferredLandscapeOrientation != null && !(bool)isPreferredLandscapeOrientation) ? ScreenOrientation.Portrait
                    : isScreenAspectRatioOne && isPreferredLandscapeOrientation == null ? ScreenOrientation.Unknown
                    : ScreenOrientation.LandscapeLeft);
            }
        }
        
        protected override void OnDisable()
        {
            base.OnDisable();
            
            if (!DeviceOrientationSensorCurrentIsNull) InputSystem.DisableDevice(DeviceOrientationSensor.current);
        }
        
        
        
        protected virtual void SetScreenOrientation(ScreenOrientation value) => Value.Value = value;
    }
}