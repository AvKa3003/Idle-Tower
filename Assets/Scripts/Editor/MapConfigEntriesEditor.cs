using IdleTower.Data.Definitions;
using IdleTower.Map;
using UnityEditor;
using UnityEngine;

namespace IdleTower.Editor
{
    /// <summary>
    /// Правки массива MapConfig.entries через SerializedObject.
    /// Увеличение arraySize копирует предыдущий элемент — новая entry перезаписывается.
    /// Brush: новый InstanceId, Sprite кисти, Behavior по умолчанию, пустые Decals/Site.
    /// Sample: копия Sprite, Behavior, DisplayName, Decals и Site, новый InstanceId.
    /// </summary>
    internal static class MapConfigEntriesEditor
    {
        public static bool TryPaintCell(
            SerializedObject so,
            Vector2Int coord,
            Sprite sprite,
            MapCellBehaviorBase behavior,
            bool replace,
            out string instanceId)
        {
            instanceId = string.Empty;
            if (so == null || sprite == null)
                return false;

            so.Update();
            var entries = Entries(so);
            if (entries == null)
                return false;

            var occupiedIndex = FindIndexByCoord(entries, coord);
            if (occupiedIndex >= 0 && !replace)
                return false;

            instanceId = MapConfigInstanceIdUtility.CreateInstanceId();
            SerializedProperty destination;
            if (occupiedIndex >= 0)
            {
                destination = entries.GetArrayElementAtIndex(occupiedIndex);
            }
            else
            {
                var newIndex = entries.arraySize;
                entries.arraySize = newIndex + 1;
                destination = entries.GetArrayElementAtIndex(newIndex);
            }

            WriteNewEntry(destination, coord, sprite, behavior, instanceId);
            so.ApplyModifiedProperties();
            return true;
        }

        /// <summary>
        /// Удаляет entries без Sprite. Координата снова пустая: в карту они не входят.
        /// </summary>
        public static int RemoveEntriesWithoutSprite(SerializedObject so)
        {
            if (so == null)
                return 0;

            so.Update();
            var entries = Entries(so);
            if (entries == null)
                return 0;

            var removed = 0;
            for (var i = entries.arraySize - 1; i >= 0; i--)
            {
                var sprite = entries.GetArrayElementAtIndex(i).FindPropertyRelative("Sprite");
                if (sprite != null && sprite.objectReferenceValue != null)
                    continue;

                entries.DeleteArrayElementAtIndex(i);
                removed++;
            }

            if (removed > 0)
                so.ApplyModifiedPropertiesWithoutUndo();

            return removed;
        }

        /// <summary>
        /// Пустой coord получает копию шаблона: Sprite, Behavior, DisplayName, Decals и Site те же, InstanceId новый.
        /// </summary>
        public static bool TryPaintCopy(
            SerializedObject so,
            Vector2Int coord,
            string templateInstanceId,
            bool replace,
            out string instanceId,
            out string error)
        {
            instanceId = string.Empty;
            error = string.Empty;
            if (so == null || string.IsNullOrEmpty(templateInstanceId))
            {
                error = "Sample: шаблон не выбран.";
                return false;
            }

            so.Update();
            var entries = Entries(so);
            if (entries == null)
            {
                error = "Sample: нет entries.";
                return false;
            }

            var occupiedIndex = FindIndexByCoord(entries, coord);
            if (occupiedIndex >= 0 && !replace)
            {
                error = $"Paint: {coord} занята.";
                return false;
            }

            var sourceIndex = FindIndexByInstanceId(entries, templateInstanceId);
            if (sourceIndex < 0)
            {
                error = "Sample: клетка шаблона не найдена.";
                return false;
            }

            var source = entries.GetArrayElementAtIndex(sourceIndex);
            var template = source.boxedValue as MapConfigEntry;
            var copy = template == null
                ? new MapConfigEntry()
                : JsonUtility.FromJson<MapConfigEntry>(JsonUtility.ToJson(template));

            instanceId = MapConfigInstanceIdUtility.CreateInstanceId();
            copy.InstanceId = instanceId;
            copy.Coord = coord;

            SerializedProperty destination;
            if (occupiedIndex >= 0)
            {
                destination = entries.GetArrayElementAtIndex(occupiedIndex);
            }
            else
            {
                var newIndex = entries.arraySize;
                entries.arraySize = newIndex + 1;
                destination = entries.GetArrayElementAtIndex(newIndex);
            }

            destination.boxedValue = copy;
            so.ApplyModifiedProperties();
            return true;
        }

        public static bool TryEraseCell(
            SerializedObject so,
            Vector2Int coord,
            out string removedInstanceId)
        {
            removedInstanceId = string.Empty;
            if (so == null)
                return false;

            so.Update();
            var entries = Entries(so);
            if (entries == null)
                return false;

            var index = FindIndexByCoord(entries, coord);
            if (index < 0)
                return false;

            removedInstanceId = entries.GetArrayElementAtIndex(index)
                .FindPropertyRelative("InstanceId").stringValue ?? string.Empty;
            entries.DeleteArrayElementAtIndex(index);
            so.ApplyModifiedProperties();
            return true;
        }

        public static bool TryMoveCell(
            SerializedObject so,
            string instanceId,
            Vector2Int to,
            out string error)
        {
            error = string.Empty;
            if (so == null || string.IsNullOrEmpty(instanceId))
            {
                error = "Move: нет выбранной клетки.";
                return false;
            }

            so.Update();
            var entries = Entries(so);
            if (entries == null)
            {
                error = "Move: нет entries.";
                return false;
            }

            var fromIndex = FindIndexByInstanceId(entries, instanceId);
            if (fromIndex < 0)
            {
                error = "Move: выбранная клетка не найдена.";
                return false;
            }

            var fromEntry = entries.GetArrayElementAtIndex(fromIndex);
            var fromCoord = fromEntry.FindPropertyRelative("Coord").vector2IntValue;
            if (fromCoord == to)
                return false;

            var occupied = FindIndexByCoord(entries, to);
            if (occupied >= 0 && occupied != fromIndex)
            {
                error = $"Move: клетка {to} занята.";
                return false;
            }

            fromEntry.FindPropertyRelative("Coord").vector2IntValue = to;

            var home = so.FindProperty("homeCoord");
            if (home != null && home.vector2IntValue == fromCoord)
                home.vector2IntValue = to;

            so.ApplyModifiedProperties();
            return true;
        }

        public static bool TrySetHomeCoord(SerializedObject so, Vector2Int coord)
        {
            if (so == null)
                return false;

            so.Update();
            var home = so.FindProperty("homeCoord");
            if (home == null || home.vector2IntValue == coord)
                return false;

            home.vector2IntValue = coord;
            so.ApplyModifiedProperties();
            return true;
        }

        public static bool TryGetCoordByInstanceId(
            SerializedObject so,
            string instanceId,
            out Vector2Int coord)
        {
            coord = default;
            if (so == null || string.IsNullOrEmpty(instanceId))
                return false;

            so.Update();
            var entries = Entries(so);
            if (entries == null)
                return false;

            var index = FindIndexByInstanceId(entries, instanceId);
            if (index < 0)
                return false;

            coord = entries.GetArrayElementAtIndex(index)
                .FindPropertyRelative("Coord").vector2IntValue;
            return true;
        }

        private static SerializedProperty Entries(SerializedObject so)
        {
            var entries = so.FindProperty("entries");
            return entries != null && entries.isArray ? entries : null;
        }

        private static int FindIndexByCoord(SerializedProperty entries, Vector2Int coord)
        {
            var found = -1;
            for (var i = 0; i < entries.arraySize; i++)
            {
                var entry = entries.GetArrayElementAtIndex(i);
                var sprite = entry.FindPropertyRelative("Sprite");
                if (sprite == null || sprite.objectReferenceValue == null)
                    continue;

                var c = entry.FindPropertyRelative("Coord");
                if (c != null && c.vector2IntValue == coord)
                    found = i;
            }

            return found;
        }

        private static int FindIndexByInstanceId(SerializedProperty entries, string instanceId)
        {
            for (var i = 0; i < entries.arraySize; i++)
            {
                var id = entries.GetArrayElementAtIndex(i).FindPropertyRelative("InstanceId");
                if (id != null && id.stringValue == instanceId)
                    return i;
            }

            return -1;
        }

        private static void WriteNewEntry(
            SerializedProperty entry,
            Vector2Int coord,
            Sprite sprite,
            MapCellBehaviorBase behavior,
            string instanceId)
        {
            entry.FindPropertyRelative("InstanceId").stringValue = instanceId;
            entry.FindPropertyRelative("Coord").vector2IntValue = coord;
            entry.FindPropertyRelative("Sprite").objectReferenceValue = sprite;
            entry.FindPropertyRelative("Behavior").objectReferenceValue = behavior;
            var displayName = entry.FindPropertyRelative("DisplayName");
            if (displayName != null)
                displayName.stringValue = string.Empty;
            var decals = entry.FindPropertyRelative("Decals");
            if (decals != null && decals.isArray)
                decals.arraySize = 0;
            ResetSite(entry.FindPropertyRelative("Site"));
        }

        private static void ResetSite(SerializedProperty site)
        {
            if (site == null)
                return;

            site.boxedValue = new MapCellSiteConfig { Raid = new RaidSiteConfig() };
        }
    }
}
