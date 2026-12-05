// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEditor;
using UnityEngine;

namespace LCHFramework.Attributes
{
    [CustomPropertyDrawer(typeof(ShowInInspectorAttribute))]
    public class ShowInInspectorDrawer : InInspectorDrawer
    {
        private bool invalidHeight = true;
        private float cachedHeight;
        
        
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var result = GetInInspectorAttributeResult((IInInspectorAttribute)attribute, property);
            if (!result) return;
            
            EditorGUI.BeginChangeCheck();
            EditorGUI.PropertyField(position, property, label, property.isExpanded);
            invalidHeight = EditorGUI.EndChangeCheck() || invalidHeight;
        }
        
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var result = GetInInspectorAttributeResult((IInInspectorAttribute)attribute, property);
            if (!result) return -EditorGUIUtility.standardVerticalSpacing;

            if (!invalidHeight) return cachedHeight;
            
            invalidHeight = false;
            return cachedHeight = EditorGUI.GetPropertyHeight(property, label, property.isExpanded);
        }
    }
}