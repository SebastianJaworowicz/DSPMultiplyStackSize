using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace DSPMultiplyStackSize
{
    [BepInPlugin("Appun.DSP.plugin.MultiplyStackSize", "DSPMultiplyStackSize", "1.0.14")]
    public class Main : BaseUnityPlugin
    {
        public static bool StackSizeUpdated;
        public static Sprite stackIcon;
        public static ConfigEntry<int> configMultiplyStackSize;
        public static ConfigEntry<bool> editWarperSlotStackSize;
        public static bool stackSizeChangerMode;
        public static int maxIndex;
        public static readonly Dictionary<int, int> stackSizeDictionaryOrigin = new Dictionary<int, int>();
        public static Dictionary<int, int> stackSizeDictionary = new Dictionary<int, int>();
        public static string PluginPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public static string jsonFilePath;

        public void Start()
        {
            configMultiplyStackSize = Config.Bind("General", "StackSizeMultiplier", 5, "Multiplies the stack size of all items.");
            editWarperSlotStackSize = Config.Bind("General", "changeWarperSlotStackSize", true, "change Mecha Warper Slot Stack Size ");
            LogManager.Logger = Logger;

            jsonFilePath = Path.Combine(Paths.ConfigPath, "stackSizeDictionary.json");
            try
            {
                if (!File.Exists(jsonFilePath))
                {
                    // Older versions saved the dictionary in the plugin directory.
                    string legacyPath = Path.Combine(PluginPath, "stackSizeDictionary.json");
                    if (File.Exists(legacyPath))
                        stackSizeDictionary = StackSizeSettings.Load(legacyPath);
                    StackSizeSettings.Save(jsonFilePath, stackSizeDictionary);
                }
                else
                {
                    stackSizeDictionary = StackSizeSettings.Load(jsonFilePath);
                }
            }
            catch (Exception e)
            {
                LogManager.Logger.LogWarning("Could not read stack-size overrides; using global multiplier. " + e);
            }

            // Stack-size updates do not depend on constructing the optional editor.
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
            LoadIcon();
            UI.TryCreate();
        }

        public static void LoadIcon()
        {
            try
            {
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DSPMultiplyStackSize.multiplystacksize"))
                {
                    if (stream == null)
                    {
                        LogManager.Logger.LogWarning("Stack size icon resource missing.");
                        return;
                    }
                    var assetBundle = AssetBundle.LoadFromStream(stream);
                    if (assetBundle == null)
                    {
                        LogManager.Logger.LogWarning("Stack size icon bundle could not be loaded.");
                        return;
                    }
                    stackIcon = assetBundle.LoadAsset<Sprite>("StackSize");
                    assetBundle.Unload(false);
                }
            }
            catch (Exception e)
            {
                LogManager.Logger.LogWarning("Could not load stack size icon. " + e);
            }
        }
    }

    public static class LogManager
    {
        public static ManualLogSource Logger;
    }
}
