using IdleTower.Map;
using IdleTower.Map.Behaviors;
using UnityEditor;
using UnityEngine;

namespace IdleTower.Editor
{
    /// <summary>
    /// Поведение по умолчанию для кисти Paint: DecorativeRevealsMapCell.
    /// </summary>
    internal static class MapDefaultPaintBehavior
    {
        public const string AssetName = "DecorativeRevealsMapCell";

        public static MapCellBehaviorBase FindOrWarn()
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(DecorativeMapCellBehavior)}");
            for (var i = 0; i < guids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var behavior = AssetDatabase.LoadAssetAtPath<MapCellBehaviorBase>(path);
                if (behavior != null && behavior.name == AssetName)
                    return behavior;
            }

            Debug.LogWarning(
                $"[MapEditor] Не найден behavior «{AssetName}». " +
                "Новые клетки кисти будут без Behavior.");
            return null;
        }
    }
}
