using System;
using IdleTower.Data.Definitions;
using UnityEditor;
using UnityEngine;

namespace IdleTower.Editor
{
    /// <summary>
    /// Какая entry Map Editor сейчас показывает в Inspector.
    /// Ключ — instanceId, не индекс массива: Paint/Erase сдвигают индексы.
    /// Выбор клетки снимается только когда в Project выбран сам MapConfig.
    /// </summary>
    [InitializeOnLoad]
    internal static class MapEditorSelection
    {
        public static MapEditorWindow Window { get; private set; }
        public static MapConfig Config { get; private set; }
        public static string InstanceId { get; private set; } = string.Empty;

        public static event Action Changed;

        private static EditorWindow _lastFocused;

        static MapEditorSelection()
        {
            EditorApplication.update += TrackProjectFocus;
        }

        public static void Set(MapEditorWindow window, MapConfig config, string instanceId)
        {
            instanceId ??= string.Empty;
            if (ReferenceEquals(Window, window)
                && ReferenceEquals(Config, config)
                && InstanceId == instanceId)
                return;

            Window = window;
            Config = config;
            InstanceId = instanceId;
            Changed?.Invoke();
        }

        public static void ClearCell()
        {
            if (string.IsNullOrEmpty(InstanceId))
                return;

            InstanceId = string.Empty;
            Changed?.Invoke();
        }

        public static void Clear()
        {
            if (Window == null && Config == null && string.IsNullOrEmpty(InstanceId))
                return;

            Window = null;
            Config = null;
            InstanceId = string.Empty;
            Changed?.Invoke();
        }

        private static void TrackProjectFocus()
        {
            var focused = EditorWindow.focusedWindow;
            if (focused == _lastFocused)
                return;

            _lastFocused = focused;
            if (focused == null)
                return;

            if (!focused.GetType().Name.Contains("ProjectBrowser"))
                return;

            if (Selection.activeObject != null
                && ReferenceEquals(Selection.activeObject, Config))
            {
                ClearCell();
            }
        }
    }
}
