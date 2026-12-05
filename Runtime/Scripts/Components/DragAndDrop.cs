// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Linq;
using LCHFramework.Data;
using LCHFramework.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LCHFramework.Components
{
    [Serializable]
    public class InteractionAreas
    {
        public int overlapsPriority;
        public Transform[] areas = Array.Empty<Transform>();
        
        public Vector3 Center => areas.Aggregate(Vector3.zero, (aggregate, area) => aggregate + area.position) / areas.Length;
    }
    
    public class DragAndDrop : LCHMonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public static bool OverlapsAtWorld(Transform transform, Transform other) => OverlapsAtWorld(GetWorldRect(transform), GetWorldRect(other));
        
        public static bool OverlapsAtWorld(Rect worldRect, Rect other) => worldRect.Overlaps(other);
        
        private static Rect GetWorldRect(Transform target)
        {
            var result = new Vector3[4];
            if (target is RectTransform targetRt)
                targetRt.GetWorldCorners(result);
            else
            {
                var bounds = target.TryGetComponent<Collider2D>(out var result0) ? result0.bounds
                    : target.TryGetComponent<Renderer>(out var result1) ? result1.bounds
                    : throw new OutOfRangeException("bounds");
                var position = target.position;
                result[0] = position + bounds.min;
                result[1] = position + new Vector3(bounds.min.x, bounds.max.y, 0);
                result[2] = position + bounds.max;
                result[3] = position + new Vector3(bounds.max.x, bounds.min.y, 0);
            }
            return GetWorldRect(result);
        }
        
        private static Rect GetWorldRect(Vector3[] corners) => new(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y);
        
        
        
        public Canvas canvasOrNull;
        public Renderer rendererOrNull;
        public InteractionAreas[] interactionAreas = Array.Empty<InteractionAreas>();
        
        
        private int beginDragSortingOrder;
        
        
        public event Action<PointerEventData> onBeginDrag;
        public event Action<PointerEventData, int> onDrag; // 몇 번째 Rect.
        public event Action<PointerEventData, int> onEndDrag; // 몇 번째 Rect.
        
        
        public Vector3 BeginPosition { get; private set; }
        public Vector3 BeginMousePosition { get; private set; }
        public bool IsDragging { get; set; }
        
        
        public virtual int SortingOrder
        {
            get => canvasOrNull != null ? canvasOrNull.sortingOrder
                : rendererOrNull != null ? rendererOrNull.sortingOrder
                : RootCanvasOrNull != null ? RootCanvasOrNull.sortingOrder
                : -1;
            set
            {
                if (canvasOrNull != null) canvasOrNull.sortingOrder = value;
                else if (rendererOrNull != null) rendererOrNull.sortingOrder = value;
            }
        }
        
        
        
        protected virtual void Reset()
        {
            canvasOrNull = GetComponent<Canvas>();
            rendererOrNull = GetComponent<Renderer>();
        }
        
        
        
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
            IsDragging = true;
            BeginPosition = transform.position;
            BeginMousePosition = GetMousePosition(eventData);
            beginDragSortingOrder = SortingOrder;
            onBeginDrag?.Invoke(eventData);
        }
        
        public virtual void OnDrag(PointerEventData eventData)
        {
            SortingOrder = GetDragSortingOrder();
            transform.position = GetDragPosition(eventData);
            OnDrag(eventData, GetOverlapsInteractionAreaIndex());
        }
        
        public virtual void OnDrag(PointerEventData eventData, int interactionAreaIndex)
        {
            onDrag?.Invoke(eventData, interactionAreaIndex);
        }
        
        public virtual int GetDragSortingOrder() => beginDragSortingOrder + 1;
        
        public virtual Vector3 GetDragPosition(PointerEventData eventData) => GetMousePosition(eventData) + (BeginPosition - BeginMousePosition);
        
        public virtual void OnEndDrag(PointerEventData eventData)
        {
            IsDragging = false;
            SortingOrder = GetEndDragSortingOrder();
            OnEndDrag(eventData, GetOverlapsInteractionAreaIndex());
        }
        
        public virtual void OnEndDrag(PointerEventData eventData, int interactionAreaIndex)
        {
            onEndDrag?.Invoke(eventData, interactionAreaIndex);
        }
        
        public virtual int GetEndDragSortingOrder() => beginDragSortingOrder;
        
        public virtual Vector3 GetMousePosition(PointerEventData eventData)
            => RootCanvasOrNull == null || RootCanvasOrNull.renderMode == RenderMode.ScreenSpaceOverlay ? Input.mousePosition
            : RootCanvasOrNull.worldCamera.ScreenToWorldPoint(eventData.position);
        
        private int GetOverlapsInteractionAreaIndex()
        {
            var targetRect = GetWorldRect(GetOverlapsTarget());
            foreach (var ia in interactionAreas.OrderByDescending(item => item.overlapsPriority))
                if (ia.areas.Any(iaa => iaa.gameObject.activeSelf && OverlapsAtWorld(targetRect, GetWorldRect(iaa))))
                    return interactionAreas.IndexOf(ia);
            
            return -1;
        }
        
        protected virtual Transform GetOverlapsTarget() => transform;
    }
}