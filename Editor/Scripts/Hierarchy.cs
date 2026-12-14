// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
#if UNITY_6000_6_OR_NEWER
using System.Reflection;
#endif
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace LCHFramework.Editor
{
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public partial class Hierarchy
    {
        private const string MenuItemRootPath = LCHFramework.MenuItemRootPath + "/" + nameof(Hierarchy);
        private const string EnabledMenuItemPath = MenuItemRootPath + "/" + nameof(Enabled);
        private const string ShowActiveToggleMenuItemPath = MenuItemRootPath + "/" + "Show Active Toggle";
        private const string SqueezeWhenOverflowMenuItemPath = MenuItemRootPath + "/" + "Squeeze When Overflow";
        
        private static readonly string EnabledPrefsKey = $"{nameof(Hierarchy)}{nameof(Enabled)}";
        private static readonly string ShowActiveTogglePrefsKey = $"{nameof(Hierarchy)}{nameof(ShowActiveToggle)}";
        private static readonly string SqueezeWhenOverflowPrefsKey = $"{nameof(Hierarchy)}{nameof(SqueezeWhenOverflow)}";
        
        
        private static bool Enabled
        {
            get => EditorPrefs.GetBool(EnabledPrefsKey, false);
            set
            {
                EditorPrefs.SetBool(EnabledPrefsKey, value);
#if UNITY_6000_6_OR_NEWER
                var useLegacyHierarchyProperty = typeof(EditorSettings).GetProperty("useLegacyHierarchy", BindingFlags.Static | BindingFlags.NonPublic);
                if (value && useLegacyHierarchyProperty != null) useLegacyHierarchyProperty.SetValue(null, value);
#endif
            }
        }
        
        private static bool ShowActiveToggle { get => EditorPrefs.GetBool(ShowActiveTogglePrefsKey, true); set => EditorPrefs.SetBool(ShowActiveTogglePrefsKey, value); }
        
        private static bool SqueezeWhenOverflow { get => EditorPrefs.GetBool(SqueezeWhenOverflowPrefsKey); set => EditorPrefs.SetBool(SqueezeWhenOverflowPrefsKey, value); }
        
        
        
        [MenuItem(EnabledMenuItemPath, true)] private static bool ValidateEnabledMenuItem() { Menu.SetChecked(EnabledMenuItemPath, Enabled); return true; }
        
        [MenuItem(EnabledMenuItemPath)] private static void EnabledMenuItem() { Enabled = !Enabled; EditorApplication.RepaintHierarchyWindow(); }
        
        [MenuItem(ShowActiveToggleMenuItemPath, true)] private static bool ValidateShowActiveToggleMenuItem() { Menu.SetChecked(ShowActiveToggleMenuItemPath, ShowActiveToggle); return true; }
        
        [MenuItem(ShowActiveToggleMenuItemPath)] private static void ShowActiveToggleMenuItem() { ShowActiveToggle = !ShowActiveToggle; EditorApplication.RepaintHierarchyWindow(); }
        
        [MenuItem(SqueezeWhenOverflowMenuItemPath, true)] private static bool ValidateSqueezeWhenOverflowMenuItem() { Menu.SetChecked(SqueezeWhenOverflowMenuItemPath, SqueezeWhenOverflow); return true; }
        
        [MenuItem(SqueezeWhenOverflowMenuItemPath)] private static void SqueezeWhenOverflowMenuItem() { SqueezeWhenOverflow = !SqueezeWhenOverflow; EditorApplication.RepaintHierarchyWindow(); }
        
        [InitializeOnLoadMethod]
        public static void InitializeOnLoad()
        {
#if UNITY_6000_6_OR_NEWER
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI -= HierarchyWindowItemByEntityIdOnGUI;
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += HierarchyWindowItemByEntityIdOnGUI;
#else
            EditorApplication.hierarchyWindowItemOnGUI -= HierarchyWindowItemOnGUI;
            EditorApplication.hierarchyWindowItemOnGUI += HierarchyWindowItemOnGUI;
#endif
        }
        
#if UNITY_6000_6_OR_NEWER
        private static void HierarchyWindowItemByEntityIdOnGUI(EntityId entityId, Rect selectionRect)
            => _HierarchyWindowItemOnGUI(EditorUtility.EntityIdToObject(entityId) as GameObject, selectionRect);
#elif UNITY_6000_3_OR_NEWER
        private static void HierarchyWindowItemOnGUI(int instanceID, Rect selectionRect)
            => _HierarchyWindowItemOnGUI(EditorUtility.EntityIdToObject(instanceID) as GameObject, selectionRect);
#else
        private static void HierarchyWindowItemOnGUI(int instanceID, Rect selectionRect)
            => _HierarchyWindowItemOnGUI(EditorUtility.InstanceIDToObject(instanceID) as GameObject, selectionRect);
#endif
        
        private static Transform _offsetTransform;
        private static int _offset;
        private static void _HierarchyWindowItemOnGUI(GameObject gameObjectOrNull, Rect selectionRect)
        {
            // Check.
            if (!Enabled) return;
            if (gameObjectOrNull == null) return;
            
            // Fix Rectangle.
            selectionRect.width += selectionRect.x;
            selectionRect.x = 0;

            // Get Components.
            var hiddenComponentTypes = new Type[] {};
            var components = gameObjectOrNull.GetComponents<Component>().Where(component => !hiddenComponentTypes.Any(hiddenComponentType =>
            {
                var componentType = component.GetType();
                return componentType == hiddenComponentType || hiddenComponentType.IsSubclassOf(componentType);
            })).ToArray();

            const int defaultMaxIconNumber = 7;
            var maxIconNumber = defaultMaxIconNumber;
            const int iconSize = 16;
            var offset = gameObjectOrNull.transform == _offsetTransform ? _offset : 0;
            var globalOffsetX = /*PrefabUtility.GetPrefabInstanceStatus(gameObjectOrNull) == PrefabInstanceStatus.NotAPrefab ? 0 : -16*/ 0;

            // Active Toggle.
            if (ShowActiveToggle)
            {
                globalOffsetX -= iconSize + 1;
                maxIconNumber--;
            }
            
            // Has "..." Button
            var hasMoreButton = !SqueezeWhenOverflow && maxIconNumber < components.Length;
            if (hasMoreButton) maxIconNumber--;
                
            // Main
            var prevColor = GUI.color;
            var deltaX = /*SqueezeWhenOverflow ? Math.Min(iconSize * ((float)maxIconNumber / Math.Max(components.Length, 1)), iconSize) : iconSize*/ iconSize;
            const int y = (18 - iconSize) / 2;
            for (var i = 0; i + offset < components.Length && (SqueezeWhenOverflow || i < maxIconNumber); i++)
            {
                var component = components[i + offset];
                var rect = new Rect(selectionRect.width - deltaX * i + globalOffsetX, selectionRect.y + y, iconSize, iconSize);
                var texture2d = AssetPreview.GetMiniThumbnail(component);
                if (component == null || texture2d != null)
                {
                    GUI.color = gameObjectOrNull.activeInHierarchy && (component is not Behaviour behaviour || behaviour.enabled) ? Color.white : new Color(1, 1, 1, 0.4f);
                    GUI.DrawTexture(rect, component == null ? EditorGUIUtility.FindTexture("console.erroricon.sml") : texture2d);    
                }
            }
            GUI.color = prevColor;

            // "..." Button.
            if (hasMoreButton)
            {
                var moreButtonRect = new Rect(selectionRect.width - iconSize * (offset + maxIconNumber <= components.Length ? maxIconNumber : components.Length % maxIconNumber) + globalOffsetX - 1, selectionRect.y + y, iconSize, iconSize);
                var moreButtonStyle = new GUIStyle(GUI.skin.label) { fontSize = 9, alignment = TextAnchor.MiddleCenter };
                if (GUI.Button(moreButtonRect, "•••", moreButtonStyle))
                {
                    _offset = _offsetTransform != gameObjectOrNull.transform || components.Length - maxIconNumber <= _offset ? 0 : _offset + maxIconNumber;
                    _offsetTransform = gameObjectOrNull.transform;    
                }
            }
            
            // Active Toggle.
            if (ShowActiveToggle)
            {
                selectionRect.x = selectionRect.width;
                selectionRect.width = selectionRect.height;
                var active = GUI.Toggle(selectionRect, gameObjectOrNull.activeSelf, GUIContent.none);
                if (active != gameObjectOrNull.activeSelf)
                {
                    gameObjectOrNull.SetActive(active);
                    EditorUtility.SetDirty(gameObjectOrNull);    
                }
            }
        }
    }
}