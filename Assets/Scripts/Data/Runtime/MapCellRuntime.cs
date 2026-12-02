using IdleTower.Data.Definitions;
using IdleTower.Map;
using UnityEngine;

namespace IdleTower.Data.Runtime
{
    public sealed class MapCellRuntime
    {
        /// <summary>Стабильный id экземпляра с MapConfigEntry (сейв / move).</summary>
        public string InstanceId { get; }

        public Sprite Sprite { get; }
        public MapCellBehaviorBase Behavior { get; }
        public string DisplayName { get; }
        public MapPresence Presence { get; set; }
        public MapCellRuntimeState BehaviorState { get; set; }

        /// <summary>Per-entry конфиг с MapConfig (Raid и др.).</summary>
        public MapCellSiteConfig Site { get; }

        /// <summary>Картинки поверх клетки, в порядке списка. На функционал не влияют.</summary>
        public Sprite[] Decals { get; }

        public RaidSiteConfig RaidSite => Site?.Raid;

        public MapCellRuntime(
            string instanceId,
            Sprite sprite,
            MapCellBehaviorBase behavior,
            string displayName,
            MapCellRuntimeState behaviorState,
            MapCellSiteConfig site = null,
            Sprite[] decals = null)
        {
            InstanceId = instanceId ?? string.Empty;
            Sprite = sprite;
            Behavior = behavior;
            DisplayName = displayName ?? string.Empty;
            BehaviorState = behaviorState ?? MapCellRuntimeState.Empty;
            Site = site;
            Decals = decals;
            Presence = MapPresence.Fog;
        }
    }
}
