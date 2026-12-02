using System.Collections.Generic;
using IdleTower.Data.Definitions;
using UnityEngine;

namespace IdleTower.Data.Runtime
{
    public sealed class MapState
    {
        private readonly Dictionary<Vector2Int, MapCellRuntime> _cells = new();

        public Vector2Int HomeCoord { get; private set; }

        public IReadOnlyDictionary<Vector2Int, MapCellRuntime> Cells => _cells;

        public void LoadFromConfig(MapConfig config)
        {
            _cells.Clear();
            HomeCoord = config != null ? config.HomeCoord : Vector2Int.zero;

            if (config?.Entries == null)
                return;

            for (var i = 0; i < config.Entries.Length; i++)
            {
                var entry = config.Entries[i];
                if (entry.Sprite == null)
                    continue;

                if (_cells.ContainsKey(entry.Coord))
                    continue;

                var behavior = entry.Behavior;
                var state = behavior != null
                    ? behavior.CreateDefaultState()
                    : MapCellRuntimeState.Empty;

                if (string.IsNullOrWhiteSpace(entry.InstanceId))
                {
                    Debug.LogWarning(
                        $"[MapState] Entries[{i}] Coord={entry.Coord}: пустой InstanceId — " +
                        "прогресс сейва к клетке не привяжется. Проставь id (IdleTower/Fix MapConfig Instance Ids).");
                }

                _cells[entry.Coord] = new MapCellRuntime(
                    entry.InstanceId,
                    entry.Sprite,
                    behavior,
                    entry.DisplayName,
                    state,
                    entry.Site,
                    entry.Decals);
            }
        }

        public bool TryGet(Vector2Int coord, out MapCellRuntime runtime)
            => _cells.TryGetValue(coord, out runtime);

        public void Clear()
        {
            _cells.Clear();
            HomeCoord = Vector2Int.zero;
        }
    }
}
