// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;
using UnityEngine.EventSystems;

namespace LCHFramework.Extensions
{
    public static class PointerEventDataExtension
    {
        public static Vector3 GetMousePosition(this PointerEventData eventData, Canvas canvasOrNull = null, Camera cameraOrNull = null)
            => canvasOrNull == null || cameraOrNull == null || canvasOrNull.renderMode == RenderMode.ScreenSpaceOverlay 
            ? eventData.position
            : cameraOrNull.ScreenToWorldPoint(eventData.position)
            ;
    }
}