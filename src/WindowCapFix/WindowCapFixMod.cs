using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WindowCapFix
{
    /// <summary>
    /// Raises the game's floating-window cap (WindowsHandler._maxVisibleFloatingWindows).
    /// Native behaviour: 25; the oldest movable window is closed whenever the count exceeds it.
    /// This mod only changes the cap value; the game's counting/closing logic stays intact.
    /// </summary>
    public sealed class WindowCapFixMod : IMod
    {
        internal const int DefaultMax = 60;
        internal const int MinAllowed = 1;
        internal const int MaxAllowed = 1000;
        internal const int NativeMax = 25;
        internal const string ConfigKey = "max_windows";

        internal static ConfigEntry<int> LimitEntry;

        public void Init(ModManifest manifest)
        {
            try
            {
                ModConfig config = ModConfig.For(manifest.ID);
                LimitEntry = config.Define(
                    ConfigKey,
                    DefaultMax,
                    "General",
                    () => "同时打开的浮动窗口上限 / Max visible floating windows",
                    tooltip: () => "输入 1–1000 之间的整数，点击应用生效。超过 1000 按 1000 处理；0、负数或无法解析时回到默认 60。原版为 25。 / Enter an integer from 1 to 1000 and click Apply. Values above 1000 are treated as 1000; 0, negative or unparseable values fall back to the default 60. The native limit is 25.");
                LimitEntry.OnChanged += OnLimitChanged;
            }
            catch (Exception ex)
            {
                Debug.LogError("[WindowCapFix] could not define config entries: " + ex);
            }
        }

        public void OnEnable()
        {
            WindowCapFixRunner.Ensure();
            WindowCapFixRunner.ApplyNow();
            Debug.Log("[WindowCapFix] enabled; desired max visible windows = " + DesiredMax);
        }

        private static void OnLimitChanged(int value)
        {
            Debug.Log("[WindowCapFix] config applied: max visible windows = " + DesiredMax);
            WindowCapFixRunner.ApplyNow();
        }

        public void OnDisable()
        {
            WindowCapFixRunner.Stop();
            WindowsHandler handler = WindowsHandler.current;
            if (handler != null)
            {
                handler._maxVisibleFloatingWindows = NativeMax;
            }
            Debug.Log("[WindowCapFix] disabled; restored native limit " + NativeMax);
        }

        /// <summary>
        /// Reads the configured value and normalises it:
        /// positive values are valid (clamped into 1..1000);
        /// zero, negative or unparseable values fall back to the default 60.
        /// </summary>
        internal static int DesiredMax
        {
            get
            {
                int raw = DefaultMax;
                try
                {
                    if (LimitEntry != null)
                    {
                        raw = LimitEntry.Value;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[WindowCapFix] could not read config value: " + ex.Message);
                    return DefaultMax;
                }

                if (raw <= 0)
                {
                    return DefaultMax;
                }
                if (raw > MaxAllowed)
                {
                    return MaxAllowed;
                }
                return raw;
            }
        }
    }

    internal sealed class WindowCapFixRunner : MonoBehaviour
    {
        private const float PollInterval = 0.5f;

        private static WindowCapFixRunner instance;
        private float nextPoll;
        private int lastApplied = int.MinValue;

        internal static void Ensure()
        {
            if (instance != null)
            {
                return;
            }
            GameObject go = new GameObject("WindowCapFixRunner");
            UnityEngine.Object.DontDestroyOnLoad(go);
            instance = go.AddComponent<WindowCapFixRunner>();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        internal static void Stop()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (instance != null)
            {
                UnityEngine.Object.Destroy(instance.gameObject);
                instance = null;
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyNow();
        }

        internal static void ApplyNow()
        {
            WindowsHandler handler = WindowsHandler.current;
            if (handler == null)
            {
                return;
            }

            int desired = WindowCapFixMod.DesiredMax;
            if (handler._maxVisibleFloatingWindows == desired)
            {
                return;
            }

            int previous = handler._maxVisibleFloatingWindows;
            handler._maxVisibleFloatingWindows = desired;
            if (instance != null && instance.lastApplied != desired)
            {
                instance.lastApplied = desired;
                Debug.Log("[WindowCapFix] max visible floating windows: " + previous + " -> " + desired);
            }
        }

        private void Update()
        {
            if (Time.unscaledTime < nextPoll)
            {
                return;
            }
            nextPoll = Time.unscaledTime + PollInterval;
            ApplyNow();
        }
    }
}
