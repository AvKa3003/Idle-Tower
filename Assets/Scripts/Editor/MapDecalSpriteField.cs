using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace IdleTower.Editor
{
    /// <summary>
    /// Список декалей клетки. Порядок списка — порядок рисования, первый снизу.
    /// Выбор спрайта только из Assets/Textures/Export/MapCellsDecal.
    /// </summary>
    internal static class MapDecalSpriteField
    {
        private const string Folder = "Assets/Textures/Export/MapCellsDecal";
        private const string PickerFilter = "glob:\"Assets/Textures/Export/MapCellsDecal/**\"";

        private static readonly Dictionary<string, ReorderableList> Lists = new();

        private static int _pickerId;
        private static string _pickerPath = string.Empty;

        public static void Layout(SerializedProperty property)
        {
            var list = GetList(property);
            if (list == null)
                return;

            list.DoLayoutList();
        }

        public static float GetHeight(SerializedProperty property)
        {
            var list = GetList(property);
            return list != null ? list.GetHeight() : EditorGUIUtility.singleLineHeight;
        }

        public static void Draw(Rect position, SerializedProperty property)
        {
            var list = GetList(property);
            if (list == null)
                return;

            list.DoList(position);
        }

        private static ReorderableList GetList(SerializedProperty property)
        {
            if (property == null || !property.isArray)
                return null;

            var target = property.serializedObject.targetObject;
            var key = (target != null ? target.GetEntityId().ToString() : "0") + ":" + property.propertyPath;
            if (Lists.TryGetValue(key, out var cached)
                && cached.serializedProperty != null
                && cached.serializedProperty.serializedObject == property.serializedObject)
                return cached;

            var so = property.serializedObject;
            var path = property.propertyPath;
            var list = new ReorderableList(so, property, true, true, true, true)
            {
                drawHeaderCallback = rect =>
                {
                    var array = so.FindProperty(path);
                    var tooltip = array != null ? array.tooltip : string.Empty;
                    EditorGUI.LabelField(rect, new GUIContent("Decals", tooltip));
                },
                drawElementCallback = (rect, index, active, focused) =>
                {
                    var array = so.FindProperty(path);
                    if (array == null || index < 0 || index >= array.arraySize)
                        return;

                    rect.height = EditorGUIUtility.singleLineHeight;
                    rect.y += 1f;
                    DrawSpriteReference(rect, array.GetArrayElementAtIndex(index));
                },
                elementHeight = EditorGUIUtility.singleLineHeight + 4f,
                onAddCallback = targetList =>
                {
                    var array = targetList.serializedProperty;
                    var index = array.arraySize;
                    array.arraySize = index + 1;
                    array.GetArrayElementAtIndex(index).objectReferenceValue = null;
                }
            };
            Lists[key] = list;
            return list;
        }

        private static void DrawSpriteReference(Rect position, SerializedProperty property)
        {
            var evt = Event.current;
            if (evt.type == EventType.ExecuteCommand
                && evt.commandName == "ObjectSelectorUpdated"
                && EditorGUIUtility.GetObjectPickerControlID() == _pickerId
                && property.propertyPath == _pickerPath)
            {
                var picked = EditorGUIUtility.GetObjectPickerObject();
                var path = picked != null ? AssetDatabase.GetAssetPath(picked).Replace('\\', '/') : string.Empty;
                if (picked == null || path.StartsWith(Folder + "/"))
                {
                    property.objectReferenceValue = picked;
                    GUI.changed = true;
                }

                evt.Use();
            }

            if (GUI.Button(position, EditorGUIUtility.ObjectContent(property.objectReferenceValue, typeof(Sprite)), EditorStyles.objectField))
            {
                _pickerId = GUIUtility.GetControlID(FocusType.Passive);
                _pickerPath = property.propertyPath;
                EditorGUIUtility.ShowObjectPicker<Sprite>(property.objectReferenceValue, false, PickerFilter, _pickerId);
            }
        }
    }
}
