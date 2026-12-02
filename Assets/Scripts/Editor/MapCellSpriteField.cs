using UnityEditor;
using UnityEngine;

namespace IdleTower.Editor
{
    /// <summary>
    /// Базовый спрайт клетки: Object Picker сразу фильтрует Assets/Textures/Export/MapCells.
    /// </summary>
    internal static class MapCellSpriteField
    {
        public const string Folder = "Assets/Textures/Export/MapCells";
        private const string PickerFilter = "glob:\"Assets/Textures/Export/MapCells/**\"";

        private static int _pickerId;
        private static string _pickerPath = string.Empty;
        private static bool _brushPickerOpen;

        public static void Layout(SerializedProperty property)
        {
            Draw(EditorGUILayout.GetControlRect(), property);
        }

        public static void Draw(Rect position, SerializedProperty property)
        {
            if (property == null)
                return;

            ApplyPicker(property);

            var label = EditorGUI.BeginProperty(
                position,
                new GUIContent(property.displayName, property.tooltip),
                property);
            position = EditorGUI.PrefixLabel(position, label);
            if (GUI.Button(
                    position,
                    EditorGUIUtility.ObjectContent(property.objectReferenceValue, typeof(Sprite)),
                    EditorStyles.objectField))
            {
                _pickerId = GUIUtility.GetControlID(FocusType.Passive);
                _pickerPath = property.propertyPath;
                _brushPickerOpen = false;
                EditorGUIUtility.ShowObjectPicker<Sprite>(
                    property.objectReferenceValue,
                    false,
                    PickerFilter,
                    _pickerId);
            }

            EditorGUI.EndProperty();
        }

        /// <summary>Brush в тулбаре Map Editor: тот же фильтр папки, без SerializedProperty.</summary>
        public static Sprite LayoutBrush(Sprite current)
        {
            var rect = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight, GUILayout.MinWidth(160f));
            ApplyBrushPicker(ref current);

            if (GUI.Button(
                    rect,
                    EditorGUIUtility.ObjectContent(current, typeof(Sprite)),
                    EditorStyles.objectField))
            {
                _pickerId = GUIUtility.GetControlID(FocusType.Passive);
                _pickerPath = string.Empty;
                _brushPickerOpen = true;
                EditorGUIUtility.ShowObjectPicker<Sprite>(current, false, PickerFilter, _pickerId);
            }

            return current;
        }

        public static bool IsInFolder(Sprite sprite)
        {
            return sprite != null && IsInFolderPath(AssetDatabase.GetAssetPath(sprite));
        }

        public static bool IsInFolderPath(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
                return false;

            assetPath = assetPath.Replace('\\', '/');
            return assetPath.StartsWith(Folder + "/");
        }

        private static void ApplyPicker(SerializedProperty property)
        {
            var evt = Event.current;
            if (evt.type != EventType.ExecuteCommand
                || EditorGUIUtility.GetObjectPickerControlID() != _pickerId
                || _brushPickerOpen
                || property.propertyPath != _pickerPath)
                return;

            if (evt.commandName == "ObjectSelectorClosed")
            {
                evt.Use();
                return;
            }

            if (evt.commandName != "ObjectSelectorUpdated")
                return;

            var picked = EditorGUIUtility.GetObjectPickerObject();
            if (picked == null || IsInFolder(picked as Sprite))
            {
                property.objectReferenceValue = picked;
                GUI.changed = true;
            }

            evt.Use();
        }

        private static void ApplyBrushPicker(ref Sprite current)
        {
            var evt = Event.current;
            if (evt.type != EventType.ExecuteCommand
                || EditorGUIUtility.GetObjectPickerControlID() != _pickerId
                || !_brushPickerOpen)
                return;

            if (evt.commandName == "ObjectSelectorClosed")
            {
                _brushPickerOpen = false;
                evt.Use();
                return;
            }

            if (evt.commandName != "ObjectSelectorUpdated")
                return;

            var picked = EditorGUIUtility.GetObjectPickerObject() as Sprite;
            if (picked == null || IsInFolder(picked))
            {
                current = picked;
                GUI.changed = true;
            }

            evt.Use();
        }
    }
}
