using IdleTower.Data.Definitions;
using IdleTower.Map;
using IdleTower.Map.Behaviors;
using UnityEditor;
using UnityEngine;

namespace IdleTower.Editor
{
    /// <summary>
    /// Sprite, Behavior и Decals всегда. DisplayName и Site.Raid только если Behavior = Raid.
    /// </summary>
    [CustomPropertyDrawer(typeof(MapConfigEntry))]
    public sealed class MapConfigEntryDrawer : PropertyDrawer
    {
        private const float Pad = 2f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded)
                return EditorGUIUtility.singleLineHeight;

            var h = EditorGUIUtility.singleLineHeight + Pad; // foldout
            h += Line(property.FindPropertyRelative("InstanceId"));
            h += Line(property.FindPropertyRelative("Coord"));
            h += EditorGUIUtility.singleLineHeight + Pad; // Sprite
            h += Line(property.FindPropertyRelative("Behavior"));
            h += MapDecalSpriteField.GetHeight(property.FindPropertyRelative("Decals")) + Pad;

            if (IsRaidEntry(property))
            {
                h += Line(property.FindPropertyRelative("DisplayName"));
                var site = property.FindPropertyRelative("Site");
                var raid = site?.FindPropertyRelative("Raid");
                if (raid != null)
                    h += EditorGUI.GetPropertyHeight(raid, true) + Pad;
            }

            return h;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var foldRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight);
            property.isExpanded = EditorGUI.Foldout(foldRect, property.isExpanded, label, true);

            if (!property.isExpanded)
            {
                EditorGUI.EndProperty();
                return;
            }

            EditorGUI.indentLevel++;
            var y = foldRect.yMax + Pad;

            y = DrawProp(position, y, property.FindPropertyRelative("InstanceId"));
            y = DrawProp(position, y, property.FindPropertyRelative("Coord"));
            y = DrawSprite(position, y, property.FindPropertyRelative("Sprite"));
            y = DrawProp(position, y, property.FindPropertyRelative("Behavior"));
            y = DrawDecals(position, y, property.FindPropertyRelative("Decals"));

            if (IsRaidEntry(property))
            {
                y = DrawProp(position, y, property.FindPropertyRelative("DisplayName"));
                var raid = property.FindPropertyRelative("Site")?.FindPropertyRelative("Raid");
                if (raid != null)
                    DrawProp(position, y, raid, includeChildren: true);
            }

            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }

        private static float DrawProp(
            Rect area,
            float y,
            SerializedProperty prop,
            bool includeChildren = true)
        {
            if (prop == null)
                return y;

            var h = EditorGUI.GetPropertyHeight(prop, includeChildren);
            var rect = new Rect(area.x, y, area.width, h);
            EditorGUI.PropertyField(rect, prop, includeChildren);
            return y + h + Pad;
        }

        private static float DrawSprite(Rect area, float y, SerializedProperty prop)
        {
            if (prop == null)
                return y;

            var h = EditorGUIUtility.singleLineHeight;
            var rect = EditorGUI.IndentedRect(new Rect(area.x, y, area.width, h));
            MapCellSpriteField.Draw(rect, prop);
            return y + h + Pad;
        }

        private static float DrawDecals(Rect area, float y, SerializedProperty prop)
        {
            if (prop == null)
                return y;

            var h = MapDecalSpriteField.GetHeight(prop);
            var rect = EditorGUI.IndentedRect(new Rect(area.x, y, area.width, h));
            MapDecalSpriteField.Draw(rect, prop);
            return y + h + Pad;
        }

        private static float Line(SerializedProperty prop)
        {
            if (prop == null)
                return 0f;
            return EditorGUI.GetPropertyHeight(prop, true) + Pad;
        }

        private static bool IsRaidEntry(SerializedProperty entry)
        {
            var behavior = entry.FindPropertyRelative("Behavior")?.objectReferenceValue as MapCellBehaviorBase;
            return behavior is RaidMapCellBehavior;
        }
    }
}
