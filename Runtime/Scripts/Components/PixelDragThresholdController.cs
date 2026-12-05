// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LCHFramework.Components
{
    [RequireComponent(typeof(EventSystem))]
    public class PixelDragThresholdController : MonoBehaviour
    {
        // https://developer.android.com/training/multiscreen/screendensities?hl=ko#TaskUseDP
        [SerializeField] private int mediumDensityScreenDpi = 160;
        
        
        private int _defaultPixelDragThreshold;
        
        
        private EventSystem EventSystem => _eventSystem == null ? _eventSystem = GetComponent<EventSystem>() : _eventSystem;
        private EventSystem _eventSystem;
        
        
        
        private void Start()
        {
            _defaultPixelDragThreshold = EventSystem.pixelDragThreshold;
            
            SetPixelDragThresholdInch(_defaultPixelDragThreshold);
        }
        
        protected virtual void SetPixelDragThresholdInch(int defaultPixelDragThreshold)
            => EventSystem.pixelDragThreshold = Math.Max(defaultPixelDragThreshold, Mathf.RoundToInt(defaultPixelDragThreshold * UnityEngine.Screen.dpi / mediumDensityScreenDpi));
    }
}
