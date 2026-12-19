using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace DSPMultiplyStackSize
{
    public class UI : MonoBehaviour
    {
        public static UIMessageBox messageBox;
        
        public static GameObject selectedItem;

        public static GameObject stackSizeButton;
        public static GameObject ItemPicker;
        public static GameObject selectedItemStackSizeInput;
        public static GameObject selectedItemName;
        public static GameObject stackSizeLabel;
        public static GameObject applyButton;
        public static GameObject resetButton;
        public static GameObject numTextsBase;
        public static Text prefabNumText;
        public static Text[] numTexts;
        public static bool EditorReady { get; private set; }
        public static GameObject selectedItemIcon;


        public static Color normalColor = new Color(0.4f, 0.8f, 1.0f, 0.8f);
        public static Color editedColor = new Color(1.0f, 0.6f, 0.0f, 0.9f);


        private static T GetOrAddComponent<T>(GameObject target) where T : Component
        {
            var component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static void DestroyChildIfPresent(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null) Destroy(child.gameObject);
        }

        private static int ReadPickerDimension(UIItemPicker picker, string name)
        {
            var field = AccessTools.Field(typeof(UIItemPicker), name);
            if (field == null) throw new MissingFieldException(typeof(UIItemPicker).FullName, name);
            int value = Convert.ToInt32(field.IsLiteral ? field.GetRawConstantValue() : field.GetValue(field.IsStatic ? null : picker));
            if (value <= 0) throw new InvalidOperationException("Invalid item picker dimension: " + name);
            return value;
        }

        public static void TryCreate()
        {
            if (EditorReady) return;
            try
            {
                Create();
                EditorReady = true;
                LogManager.Logger.LogInfo("Stack size editor initialized.");
            }
            catch (Exception e)
            {
                Main.stackSizeChangerMode = false;
                foreach (var obj in new[] { stackSizeButton, resetButton, selectedItem, numTextsBase, prefabNumText != null ? prefabNumText.gameObject : null })
                    if (obj != null) Destroy(obj);
                EditorReady = false;
                LogManager.Logger.LogWarning("Stack size editor unavailable; global multiplier still active. " + e);
            }
        }

        private static void Create()
        {
            var game = UIRoot.instance.uiGame;
            var picker = game.itemPicker;
            ItemPicker = picker.gameObject;
            int columns = ReadPickerDimension(picker, "colCount");
            int rows = ReadPickerDimension(picker, "rowCount");
            int gridSize = ReadPickerDimension(picker, "kGridSize");
            Main.maxIndex = checked(columns * rows);
            numTexts = new Text[Main.maxIndex];
            var content = ItemPicker.transform.Find("content");
            prefabNumText = Instantiate(game.inventoryWindow.inventory.prefabNumText, content);
            prefabNumText.fontSize = 14;
            var outline = GetOrAddComponent<Outline>(prefabNumText.gameObject);
            outline.effectDistance = new Vector2(2, 2);
            outline.enabled = true;
            var shadow = GetOrAddComponent<Shadow>(prefabNumText.gameObject);
            shadow.effectDistance = new Vector2(2, 2);
            shadow.enabled = true;
            prefabNumText.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(gridSize, 24);


            //選択アイテム用ベースオブジェクト
            numTextsBase = new GameObject();
            numTextsBase.transform.SetParent(content, false);
            numTextsBase.name = "numTextsBase";
            numTextsBase.transform.localPosition = new Vector3(-273, 5, 0);
            numTextsBase.SetActive(false);


            //スタックサイズ表示用のTextを作成
            for (int i = 0; i < Main.maxIndex; i++)
            {
                numTexts[i] = Instantiate(prefabNumText, numTextsBase.gameObject.transform);
                numTexts[i].name = "numTexts" + i;
                int row = i % columns;
                int col = i / columns;
                numTexts[i].rectTransform.anchoredPosition = new Vector2(row * gridSize - 5 - gridSize, col * -gridSize - 29);

            }

            //選択アイテム用ベースオブジェクト
            selectedItem = new GameObject();
            selectedItem.transform.SetParent(ItemPicker.transform, false);
            selectedItem.name = "selectedItem";
            selectedItem.transform.localPosition = new Vector3(-55, -5, 0);
            selectedItem.SetActive(false);


            //スタックサイズ入力用フィールド
            selectedItemStackSizeInput = Instantiate(game.blueprintBrowser.inspector.shortTextInput.gameObject, selectedItem.transform);
            selectedItemStackSizeInput.name = "inputText"; ;
            selectedItemStackSizeInput.GetComponent<InputField>().contentType = InputField.ContentType.IntegerNumber;
            selectedItemStackSizeInput.GetComponent<InputField>().characterLimit = 6;
            selectedItemStackSizeInput.transform.localPosition = new Vector3(440, -75, 0);
            selectedItemStackSizeInput.GetComponent<RectTransform>().sizeDelta = new Vector2(60, 24);
            selectedItemStackSizeInput.SetActive(true);
            Destroy(selectedItemStackSizeInput.GetComponent<UIButton>());


            //選択アイテム画像
            selectedItemIcon = Instantiate(game.replicator.treeMainIcon0.transform.parent.gameObject);
            selectedItemIcon.transform.SetParent(selectedItem.transform, false);
            selectedItemIcon.transform.localPosition = new Vector3(300, -75, 0);
            selectedItemIcon.transform.Find("place-text").GetComponentInChildren<Text>().text = "Selected Item".Translate();
            DestroyChildIfPresent(selectedItemIcon.transform, "vline-m");
            DestroyChildIfPresent(selectedItemIcon.transform, "hline-0");
            DestroyChildIfPresent(selectedItemIcon.transform, "hline-1");
            DestroyChildIfPresent(selectedItemIcon.transform, "icon 2");
            DestroyChildIfPresent(selectedItemIcon.transform, "text 1");
            DestroyChildIfPresent(selectedItemIcon.transform, "text 2");
            DestroyChildIfPresent(selectedItemIcon.transform, "time-text");
            selectedItemIcon.SetActive(true);


            //選択アイテム名用テキスト
            selectedItemName = Instantiate(selectedItemIcon.transform.Find("place-text").gameObject, selectedItem.transform);
            selectedItemName.transform.localPosition = new Vector3(445, -60, 0);
            var nameText = selectedItemName.GetComponent<Text>();
            nameText.fontSize = 16;
            nameText.text = "";
            nameText.alignment = TextAnchor.MiddleLeft;
            selectedItemName.SetActive(true);



            //「stacksize」ラベル
            stackSizeLabel = Instantiate(selectedItemIcon.transform.Find("place-text").gameObject, selectedItem.transform) as GameObject;
            stackSizeLabel.transform.localPosition = new Vector3(385, -87, 0);
            stackSizeLabel.GetComponent<Text>().text = "Stack Size".Translate();
            stackSizeLabel.SetActive(true);

            //「適応」ボタン
            applyButton = Instantiate(game.stationWindow.storageUIPrefab.localSdButton.gameObject, selectedItem.transform);
            applyButton.transform.localPosition = new Vector3(565, -87, 0);
            applyButton.name = "applyButton";
            applyButton.GetComponentInChildren<Text>().text = "Apply".Translate();
            applyButton.GetComponent<RectTransform>().sizeDelta = new Vector2(60, 26);
            applyButton.GetComponent<Image>().color = new Color(0.240f, 0.55f, 0.65f, 0.7f);
            applyButton.SetActive(true);

            //「リセット」ボタン
            resetButton = Instantiate(applyButton, ItemPicker.transform) as GameObject;
            resetButton.transform.localPosition = new Vector3(580, -105, 0);
            resetButton.name = "resetButton";
            resetButton.GetComponent<RectTransform>().sizeDelta = new Vector2(40, 20);
            resetButton.GetComponentInChildren<Text>().text = "Reset".Translate();
            resetButton.GetComponent<Image>().color = new Color(1.0f, 0.68f, 0.45f, 0.7f);
            resetButton.SetActive(false);


            //スタックサイズエディタボタンの作成
            GameObject titleText = GameObject.Find("UI Root/Overlay Canvas/In Game/Windows/Player Inventory/panel-bg/title-text");
            stackSizeButton = Instantiate(GameObject.Find("UI Root/Overlay Canvas/In Game/Game Menu/detail-func-group/dfunc-1"), titleText.transform) as GameObject;
            stackSizeButton.name = "stackSizeButton";
            stackSizeButton.transform.localPosition = new Vector3(114, -3, 0);
            stackSizeButton.transform.localScale = new Vector3(0.6f, 0.6f, 1);
            stackSizeButton.GetComponent<UIButton>().tips.tipTitle = "Stack size editor".Translate();
            stackSizeButton.GetComponent<UIButton>().tips.tipText = "Click to enter Stack Size edit mode.".Translate();
            stackSizeButton.GetComponent<UIButton>().tips.corner = 4;
            stackSizeButton.GetComponent<UIButton>().tips.offset = new Vector2(0, 20);
            stackSizeButton.GetComponent<RectTransform>().sizeDelta = new Vector2(27, 27);
            stackSizeButton.transform.Find("icon").GetComponent<RectTransform>().sizeDelta = new Vector2(15, 15);

            stackSizeButton.transform.Find("icon").GetComponent<Image>().sprite = Main.stackIcon;
            stackSizeButton.GetComponent<UIButton>().highlighted = true;
            stackSizeButton.SetActive(true);


            //イベントの追加
            stackSizeButton.GetComponent<Button>().onClick.AddListener(OnClickStackSizeButton);
            applyButton.GetComponent<Button>().onClick.AddListener(OnClickApplyButton);
            resetButton.GetComponent<Button>().onClick.AddListener(OnClickResetButton);

        }

        public static void ClearSelection()
        {
            Patch.selectedProto = null;
            selectedItemName.GetComponent<Text>().text = "";
            var icon = selectedItemIcon.transform.Find("icon 1");
            if (icon != null) icon.gameObject.SetActive(false);
            selectedItemStackSizeInput.GetComponent<InputField>().text = "";
        }

        public static void OnClickStackSizeButton()
        {
            if (!EditorReady) return;
            if (UIItemPicker.isOpened)
            {
                Main.stackSizeChangerMode = false;
                UIItemPicker.Close();
                return;
            }
            Main.stackSizeChangerMode = true;
            UIRoot.instance.uiGame.itemPicker._Open();
        }

        public static void OnClickApplyButton()
        {
            if (!EditorReady || Patch.selectedProto == null) return;
            var item = LDB.items.Select(Patch.selectedProto.ID);
            if (item == null || !int.TryParse(selectedItemStackSizeInput.GetComponent<InputField>().text, out int stackSize) || stackSize <= 0) return;
            if (item.StackSize == stackSize) return;

            Patch.SetStackSize(item, stackSize);
            Main.stackSizeDictionary[item.ID] = stackSize;
            SaveOverrides();
            ClearSelection();
            refreshNumTexts();
        }

        public static void OnClickResetButton()
        {
            if (!EditorReady) return;
            messageBox = UIMessageBox.Show("DSPMultiplyStackSize".Translate(), "Reset all stack sizes?".Translate(), "Cancel".Translate(), "Reset".Translate(), 0, null, Reset);
        }

        public static void OnClickCloseButton()
        {
            if (!EditorReady) return;
            selectedItem.SetActive(false);
            resetButton.SetActive(false);
            numTextsBase.SetActive(false);
            Main.stackSizeChangerMode = false;
            UIItemPicker.Close();
        }

        public static void refreshNumTexts()
        {
            if (!EditorReady) return;
            var items = Patch.GetPickerItems(UIRoot.instance.uiGame.itemPicker);
            for (int i = 0; i < numTexts.Length; i++)
            {
                var item = items != null && i < items.Length ? items[i] : null;
                numTexts[i].gameObject.SetActive(item != null);
                if (item == null) continue;
                numTexts[i].text = item.StackSize.ToString();
                numTexts[i].color = Main.stackSizeDictionary.ContainsKey(item.ID) ? editedColor : normalColor;
            }
        }

        public static void Reset()
        {
            if (!EditorReady) return;
            Main.stackSizeDictionary.Clear();
            foreach (var item in LDB.items.dataArray)
                if (item != null && Main.stackSizeDictionaryOrigin.TryGetValue(item.ID, out int stackSize))
                    Patch.SetStackSize(item, stackSize);
            SaveOverrides();
            ClearSelection();
            refreshNumTexts();
        }

        private static void SaveOverrides()
        {
            try { StackSizeSettings.Save(Main.jsonFilePath, Main.stackSizeDictionary); }
            catch (Exception e) { LogManager.Logger.LogWarning("Could not save stack-size overrides. " + e); }
        }
    }
}
