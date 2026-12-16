using System.Collections.Generic;
using SlotMachine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SlotMachine.Editor
{
    public static class SlotMachineUISetup
    {
        private const string PrefabsDir = "Assets/Prefabs";
        private const string ScenePath = "Assets/Scenes/SampleScene.unity";

        [MenuItem("Slot Machine/Build Step 2 UI")]
        public static void BuildStep2UI()
        {
            if (!AssetDatabase.IsValidFolder(PrefabsDir))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }

            GameObject symbolSlotPrefab = CreateSymbolSlotPrefab();
            GameObject reelPrefab = CreateReelPrefab(symbolSlotPrefab);
            GameObject buttonPrefab = CreateUIButtonPrefab();
            GameObject panelPrefab = CreateSlotMachinePanelPrefab(reelPrefab, buttonPrefab);

            SetupSampleScene(panelPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SlotMachineUISetup] Step 2 UI prefabs and SampleScene setup completed successfully.");
        }

        private static GameObject CreateSymbolSlotPrefab()
        {
            GameObject root = new GameObject("SymbolSlot", typeof(RectTransform), typeof(Image), typeof(SymbolSlotView));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(200f, 160f);

            Image bg = root.GetComponent<Image>();
            bg.color = new Color(0.14f, 0.16f, 0.22f, 1f);

            // Inner symbol image
            GameObject iconObj = new GameObject("SymbolImage", typeof(RectTransform), typeof(Image));
            iconObj.transform.SetParent(root.transform, false);
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.12f, 0.12f);
            iconRect.anchorMax = new Vector2(0.88f, 0.88f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;

            Image iconImage = iconObj.GetComponent<Image>();
            iconImage.color = new Color(0.95f, 0.75f, 0.25f, 1f);
            iconImage.preserveAspect = true;

            // Fallback label
            GameObject labelObj = new GameObject("FallbackLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObj.transform.SetParent(root.transform, false);
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(8f, 8f);
            labelRect.offsetMax = new Vector2(-8f, -8f);

            TextMeshProUGUI tmp = labelObj.GetComponent<TextMeshProUGUI>();
            tmp.text = "7";
            tmp.fontSize = 42;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            SymbolSlotView view = root.GetComponent<SymbolSlotView>();
            SerializedObject so = new SerializedObject(view);
            so.FindProperty("symbolImage").objectReferenceValue = iconImage;
            so.FindProperty("fallbackLabel").objectReferenceValue = tmp;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"{PrefabsDir}/SymbolSlot.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateReelPrefab(GameObject symbolSlotPrefab)
        {
            GameObject root = new GameObject("Reel", typeof(RectTransform), typeof(Image), typeof(ReelView));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(220f, 520f);

            Image frameBg = root.GetComponent<Image>();
            frameBg.color = new Color(0.08f, 0.09f, 0.13f, 1f);

            // Viewport with RectMask2D
            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(root.transform, false);
            RectTransform vpRect = viewport.GetComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.offsetMin = new Vector2(10f, 10f);
            vpRect.offsetMax = new Vector2(-10f, -10f);

            // Container for 3 visible slots
            GameObject slotsContainer = new GameObject("SlotsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            slotsContainer.transform.SetParent(viewport.transform, false);
            RectTransform containerRect = slotsContainer.GetComponent<RectTransform>();
            containerRect.anchorMin = Vector2.zero;
            containerRect.anchorMax = Vector2.one;
            containerRect.offsetMin = Vector2.zero;
            containerRect.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = slotsContainer.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = true;

            Color[] placeholderColors =
            {
                new Color(0.85f, 0.25f, 0.30f, 1f),
                new Color(0.95f, 0.75f, 0.20f, 1f),
                new Color(0.25f, 0.70f, 0.90f, 1f)
            };
            string[] placeholderLabels = { "CHERRY", "777", "DIAMOND" };

            List<SymbolSlotView> slotViews = new List<SymbolSlotView>();
            for (int i = 0; i < 3; i++)
            {
                GameObject slotInstance = (GameObject)PrefabUtility.InstantiatePrefab(symbolSlotPrefab, slotsContainer.transform);
                slotInstance.name = $"SymbolSlot_{i + 1}";
                SymbolSlotView slotView = slotInstance.GetComponent<SymbolSlotView>();
                slotView.SetVisual(null, placeholderColors[i], placeholderLabels[i]);
                slotViews.Add(slotView);
            }

            ReelView reelView = root.GetComponent<ReelView>();
            reelView.SetSlots(slotViews);

            string path = $"{PrefabsDir}/Reel.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateUIButtonPrefab()
        {
            GameObject root = new GameObject("UIButton", typeof(RectTransform), typeof(Image), typeof(Button));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 70f);

            Image img = root.GetComponent<Image>();
            img.color = new Color(0.20f, 0.55f, 0.90f, 1f);

            Button btn = root.GetComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.20f, 0.55f, 0.90f, 1f);
            colors.highlightedColor = new Color(0.28f, 0.65f, 0.98f, 1f);
            colors.pressedColor = new Color(0.14f, 0.42f, 0.72f, 1f);
            colors.disabledColor = new Color(0.35f, 0.35f, 0.38f, 0.7f);
            btn.colors = colors;

            GameObject labelObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObj.transform.SetParent(root.transform, false);
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(10f, 5f);
            labelRect.offsetMax = new Vector2(-10f, -5f);

            TextMeshProUGUI tmp = labelObj.GetComponent<TextMeshProUGUI>();
            tmp.text = "BUTTON";
            tmp.fontSize = 28;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            string path = $"{PrefabsDir}/UIButton.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateSlotMachinePanelPrefab(GameObject reelPrefab, GameObject buttonPrefab)
        {
            GameObject root = new GameObject("SlotMachinePanel", typeof(RectTransform), typeof(Image), typeof(SlotMachineUI));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0.5f, 0.5f);
            rootRect.anchorMax = new Vector2(0.5f, 0.5f);
            rootRect.pivot = new Vector2(0.5f, 0.5f);
            rootRect.sizeDelta = new Vector2(960f, 820f);

            Image panelBg = root.GetComponent<Image>();
            panelBg.color = new Color(0.11f, 0.13f, 0.18f, 0.98f);

            // Title Header
            TextMeshProUGUI titleText = CreateTMPText("TitleText", root.transform, "LUCKY SLOTS", 44, FontStyles.Bold, new Color(0.98f, 0.80f, 0.25f, 1f));
            RectTransform titleRect = titleText.rectTransform;
            titleRect.anchorMin = new Vector2(0.1f, 0.88f);
            titleRect.anchorMax = new Vector2(0.9f, 0.97f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            // HUD Bar (Credits, Bet, Last Win)
            GameObject hudBar = new GameObject("HUDBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            hudBar.transform.SetParent(root.transform, false);
            RectTransform hudRect = hudBar.GetComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0.06f, 0.78f);
            hudRect.anchorMax = new Vector2(0.94f, 0.86f);
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            HorizontalLayoutGroup hudLayout = hudBar.GetComponent<HorizontalLayoutGroup>();
            hudLayout.spacing = 20f;
            hudLayout.childAlignment = TextAnchor.MiddleCenter;
            hudLayout.childControlWidth = true;
            hudLayout.childControlHeight = true;
            hudLayout.childForceExpandWidth = true;
            hudLayout.childForceExpandHeight = true;

            TextMeshProUGUI creditsText = CreateTMPText("CreditsText", hudBar.transform, "CREDITS: 1000", 28, FontStyles.Bold, Color.white);
            TextMeshProUGUI currentBetText = CreateTMPText("CurrentBetText", hudBar.transform, "BET: 10", 28, FontStyles.Bold, new Color(0.65f, 0.90f, 1f, 1f));
            TextMeshProUGUI lastWinText = CreateTMPText("LastWinText", hudBar.transform, "LAST WIN: 0", 28, FontStyles.Bold, new Color(0.45f, 0.95f, 0.55f, 1f));

            // Reels Container
            GameObject reelsContainer = new GameObject("ReelsContainer", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            reelsContainer.transform.SetParent(root.transform, false);
            RectTransform reelsRect = reelsContainer.GetComponent<RectTransform>();
            reelsRect.anchorMin = new Vector2(0.08f, 0.18f);
            reelsRect.anchorMax = new Vector2(0.92f, 0.76f);
            reelsRect.offsetMin = Vector2.zero;
            reelsRect.offsetMax = Vector2.zero;

            reelsContainer.GetComponent<Image>().color = new Color(0.06f, 0.07f, 0.10f, 1f);

            HorizontalLayoutGroup reelsLayout = reelsContainer.GetComponent<HorizontalLayoutGroup>();
            reelsLayout.padding = new RectOffset(20, 20, 16, 16);
            reelsLayout.spacing = 24f;
            reelsLayout.childAlignment = TextAnchor.MiddleCenter;
            reelsLayout.childControlWidth = true;
            reelsLayout.childControlHeight = true;
            reelsLayout.childForceExpandWidth = true;
            reelsLayout.childForceExpandHeight = true;

            List<ReelView> reelViews = new List<ReelView>();
            for (int i = 0; i < 3; i++)
            {
                GameObject reelInstance = (GameObject)PrefabUtility.InstantiatePrefab(reelPrefab, reelsContainer.transform);
                reelInstance.name = $"Reel_{i + 1}";
                reelViews.Add(reelInstance.GetComponent<ReelView>());
            }

            // Controls Bar
            GameObject controlsBar = new GameObject("ControlsBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            controlsBar.transform.SetParent(root.transform, false);
            RectTransform controlsRect = controlsBar.GetComponent<RectTransform>();
            controlsRect.anchorMin = new Vector2(0.10f, 0.04f);
            controlsRect.anchorMax = new Vector2(0.90f, 0.15f);
            controlsRect.offsetMin = Vector2.zero;
            controlsRect.offsetMax = Vector2.zero;

            HorizontalLayoutGroup controlsLayout = controlsBar.GetComponent<HorizontalLayoutGroup>();
            controlsLayout.spacing = 24f;
            controlsLayout.childAlignment = TextAnchor.MiddleCenter;
            controlsLayout.childControlWidth = true;
            controlsLayout.childControlHeight = true;
            controlsLayout.childForceExpandWidth = true;
            controlsLayout.childForceExpandHeight = true;

            Button betDecBtn = InstantiateButton(buttonPrefab, controlsBar.transform, "BetDecreaseButton", "BET -", new Color(0.28f, 0.32f, 0.42f, 1f));
            Button spinBtn = InstantiateButton(buttonPrefab, controlsBar.transform, "SpinButton", "SPIN", new Color(0.18f, 0.72f, 0.38f, 1f));
            Button betIncBtn = InstantiateButton(buttonPrefab, controlsBar.transform, "BetIncreaseButton", "BET +", new Color(0.28f, 0.32f, 0.42f, 1f));

            // Wire SlotMachineUI
            SlotMachineUI ui = root.GetComponent<SlotMachineUI>();
            SerializedObject so = new SerializedObject(ui);

            SerializedProperty reelsProp = so.FindProperty("reels");
            reelsProp.arraySize = reelViews.Count;
            for (int i = 0; i < reelViews.Count; i++)
            {
                reelsProp.GetArrayElementAtIndex(i).objectReferenceValue = reelViews[i];
            }

            so.FindProperty("spinButton").objectReferenceValue = spinBtn;
            so.FindProperty("betIncreaseButton").objectReferenceValue = betIncBtn;
            so.FindProperty("betDecreaseButton").objectReferenceValue = betDecBtn;
            so.FindProperty("creditsText").objectReferenceValue = creditsText;
            so.FindProperty("currentBetText").objectReferenceValue = currentBetText;
            so.FindProperty("lastWinText").objectReferenceValue = lastWinText;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"{PrefabsDir}/SlotMachinePanel.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Button InstantiateButton(GameObject buttonPrefab, Transform parent, string name, string label, Color color)
        {
            GameObject btnObj = (GameObject)PrefabUtility.InstantiatePrefab(buttonPrefab, parent);
            btnObj.name = name;
            btnObj.GetComponent<Image>().color = color;

            Button btn = btnObj.GetComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = color;
            cb.highlightedColor = color * 1.15f;
            cb.pressedColor = color * 0.8f;
            btn.colors = cb;

            TextMeshProUGUI tmp = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.text = label;
            }

            return btn;
        }

        private static TextMeshProUGUI CreateTMPText(string name, Transform parent, string text, float fontSize, FontStyles style, Color color)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            return tmp;
        }

        private static void SetupSampleScene(GameObject panelPrefab)
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // Remove existing Canvas or EventSystem if re-running
            Canvas existingCanvas = Object.FindFirstObjectByType<Canvas>();
            if (existingCanvas != null)
            {
                Object.DestroyImmediate(existingCanvas.gameObject);
            }

            // Create Canvas
            GameObject canvasObj = new GameObject("SlotMachineCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // Background
            GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgObj.transform.SetParent(canvasObj.transform, false);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            bgObj.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.09f, 1f);

            // Instantiate SlotMachinePanel
            PrefabUtility.InstantiatePrefab(panelPrefab, canvasObj.transform);

            // Ensure EventSystem
            EventSystem eventSystem = Object.FindFirstObjectByType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject esObj = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                esObj.GetComponent<EventSystem>().sendNavigationEvents = true;
            }

            EditorSceneManager.SaveScene(scene);
        }
    }
}
