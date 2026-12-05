// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using LCHFramework.Attributes;
using UnityEditor;
using UnityEngine;

namespace LCHFramework.Editor.Attributes
{
    [CustomPropertyDrawer(typeof(EnableInInspectorAttribute))]
    public class EnableInInspectorDrawer : InInspectorDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var result = GetInInspectorAttributeResult((IInInspectorAttribute)attribute, property);
            var prevEnabled = GUI.enabled;
            GUI.enabled = result;
            EditorGUI.PropertyField(position, property, label, property.isExpanded);
            GUI.enabled = prevEnabled;
        }
    }
}