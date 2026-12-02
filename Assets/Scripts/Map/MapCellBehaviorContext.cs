using IdleTower.Core;
using IdleTower.Data.Runtime;
using UnityEngine;

namespace IdleTower.Map
{
    public readonly struct MapCellBehaviorContext
    {
        public Vector2Int Coord { get; }
        public MapCellRuntime Runtime { get; }
        public GameServices Services { get; }

        public MapCellBehaviorContext(
            Vector2Int coord,
            MapCellRuntime runtime,
            GameServices services)
        {
            Coord = coord;
            Runtime = runtime;
            Services = services;
        }
    }
}
