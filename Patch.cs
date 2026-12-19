using System;
using HarmonyLib;
using UnityEngine.UI;

namespace DSPMultiplyStackSize
{
    [HarmonyPatch]
    internal class Patch
    {
        public static ItemProto selectedProto;

        internal static ItemProto[] GetPickerItems(UIItemPicker picker)
        {
            return Traverse.Create(picker).Field("protoArray").GetValue<ItemProto[]>();
        }

        [HarmonyPrefix, HarmonyPatch(typeof(UIItemPicker), "OnBoxMouseDown")]
        public static bool UIItemPicker_OnBoxMouseDown_Prefix(UIItemPicker __instance)
        {
            if (!UI.EditorReady || !Main.stackSizeChangerMode)
                return true;

            var items = GetPickerItems(__instance);
            int index = Traverse.Create(__instance).Field("hoveredIndex").GetValue<int>();
            selectedProto = items != null && index >= 0 && index < items.Length ? items[index] : null;
            if (selectedProto == null)
            {
                UI.ClearSelection();
                return true;
            }

            UI.selectedItemName.GetComponent<Text>().text = selectedProto.name;
            var icon = UI.selectedItemIcon.transform.Find("icon 1");
            if (icon != null)
            {
                icon.gameObject.SetActive(true);
                icon.GetComponent<Image>().sprite = selectedProto.iconSprite;
            }
            UI.selectedItemStackSizeInput.GetComponent<InputField>().text = selectedProto.StackSize.ToString();
            return false;
        }

        [HarmonyPostfix, HarmonyPatch(typeof(UIItemPicker), "OnTypeButtonClick")]
        public static void UIItemPicker_OnTypeButtonClick_Postfix()
        {
            if (UI.EditorReady && Main.stackSizeChangerMode)
            {
                UI.ClearSelection();
                UI.refreshNumTexts();
            }
        }

        [HarmonyPostfix, HarmonyPatch(typeof(UIItemPicker), "_OnOpen")]
        public static void UIItemPicker_OnOpen_Postfix()
        {
            if (!UI.EditorReady) return;
            bool editing = Main.stackSizeChangerMode;
            UI.numTextsBase.SetActive(editing);
            UI.resetButton.SetActive(editing);
            UI.selectedItem.SetActive(editing);
            if (editing)
            {
                UI.ClearSelection();
                UI.refreshNumTexts();
            }
        }

        [HarmonyPostfix, HarmonyPatch(typeof(UIItemPicker), "_OnClose")]
        public static void UIItemPicker_OnClose_Postfix()
        {
            Main.stackSizeChangerMode = false;
            selectedProto = null;
        }

        internal static void SetStackSize(ItemProto item, int stackSize)
        {
            item.StackSize = stackSize;
            var cache = StorageComponent.itemStackCount;
            if (cache != null && item.ID >= 0 && item.ID < cache.Length)
                cache[item.ID] = stackSize;
        }

        [HarmonyPostfix, HarmonyPatch(typeof(VFPreload), "InvokeOnLoadWorkEnded")]
        [HarmonyPriority(Priority.Last)]
        public static void VFPreload_PreloadThread_Patch()
        {
            if (Main.StackSizeUpdated || LDB.items?.dataArray == null) return;
            LogManager.Logger.LogInfo("Apply Multiply Stack Size.");
            int count = 0;
            foreach (var item in LDB.items.dataArray)
            {
                if (item == null) continue;
                if (!Main.stackSizeDictionaryOrigin.TryGetValue(item.ID, out int defaultStack))
                {
                    defaultStack = StackSizeMath.MultiplyStackSize(item.StackSize, Main.configMultiplyStackSize.Value);
                    Main.stackSizeDictionaryOrigin[item.ID] = defaultStack;
                }
                int stackSize = Main.stackSizeDictionary.TryGetValue(item.ID, out int customStack) ? customStack : defaultStack;
                SetStackSize(item, stackSize);
                count++;
            }
            Main.StackSizeUpdated = true;
            LogManager.Logger.LogInfo($"Stack sizes updated successfully: {count} items, multiplier {Main.configMultiplyStackSize.Value}.");
        }

        // Apply capacity during game initialization, independently of the mecha UI.
        [HarmonyPostfix, HarmonyPatch(typeof(Mecha), "Init")]
        public static void Mecha_Init_Postfix(Mecha __instance)
        {
            UpdateWarperStorage(__instance.warpStorage);
        }

        [HarmonyPostfix, HarmonyPatch(typeof(Mecha), "SetForNewGame")]
        public static void Mecha_SetForNewGame_Postfix(Mecha __instance)
        {
            UpdateWarperStorage(__instance.warpStorage);
        }

        // Refresh capacity when opening the UI, including after a per-item override.
        [HarmonyPostfix, HarmonyPatch(typeof(UIMechaWindow), "_OnOpen")]
        public static void UIMechaWindow_OnOpen_Postfix(UIMechaWindow __instance)
        {
            if (!Main.editWarperSlotStackSize.Value || __instance.warpGrid == null) return;
            UpdateWarperStorage(Traverse.Create(__instance.warpGrid).Field("storage").GetValue<StorageComponent>());
        }

        private static void UpdateWarperStorage(StorageComponent storage)
        {
            if (!Main.editWarperSlotStackSize.Value) return;
            const int warperId = 1210;
            var item = LDB.items?.Select(warperId);
            if (storage?.grids == null || storage.grids.Length == 0 || item == null) return;
            storage.grids[0].filter = warperId;
            if (storage.grids[0].itemId == 0) storage.grids[0].itemId = warperId;
            if (storage.grids[0].itemId == warperId) storage.grids[0].stackSize = item.StackSize;
        }
    }
}
