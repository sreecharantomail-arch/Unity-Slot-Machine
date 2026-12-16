using System.IO;
using SlotMachine.Data;
using SlotMachine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SlotMachine.Editor
{
    public static class SlotMachineAssetIntegrator
    {
        private const string SpritesDir = "Assets/Sprites/SlotMachine";
        private const string ScriptableObjectsDir = "Assets/ScriptableObjects";
        private const string ScenePath = "Assets/Scenes/SampleScene.unity";

        [MenuItem("Slot Machine/Integrate Supplied Assets (Step 2.5)")]
        public static void IntegrateAssets()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Integrate Supplied Assets (Step 2.5)'.");
                return;
            }
            ConfigureSpriteImporters();
            SymbolData[] symbols = CreateSymbolDataAssets();
            UpdatePrefabsAndScene(symbols);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SlotMachineAssetIntegrator] Step 2.5 asset integration completed successfully.");
        }

        private static void ConfigureSpriteImporters()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesDir });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    changed = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    changed = true;
                }
                if (importer.mipmapEnabled)
                {
                    importer.mipmapEnabled = false;
                    changed = true;
                }
                if (importer.textureCompression != TextureImporterCompression.Compressed)
                {
                    importer.textureCompression = TextureImporterCompression.Compressed;
                    changed = true;
                }

                if (changed)
                {
                    importer.SaveAndReimport();
                }
            }
        }

        private static SymbolData[] CreateSymbolDataAssets()
        {
            if (!AssetDatabase.IsValidFolder(ScriptableObjectsDir))
            {
                AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
            }

            SymbolData[] symbols = new SymbolData[4];
            int[] weights = { 30, 25, 20, 10 };
            int[] multipliers = { 2, 5, 10, 25 };

            for (int i = 0; i < 4; i++)
            {
                string assetPath = $"{ScriptableObjectsDir}/Symbol_{i + 1}.asset";
                SymbolData data = AssetDatabase.LoadAssetAtPath<SymbolData>(assetPath);
                if (data == null)
                {
                    data = ScriptableObject.CreateInstance<SymbolData>();
                    AssetDatabase.CreateAsset(data, assetPath);
                }

                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/slot-symbol{i + 1}.png");
                SerializedObject so = new SerializedObject(data);
                so.FindProperty("symbolId").stringValue = $"symbol_{i + 1}";
                so.FindProperty("displayName").stringValue = $"Symbol {i + 1}";
                so.FindProperty("sprite").objectReferenceValue = sprite;
                so.FindProperty("selectionWeight").intValue = weights[i];
                so.FindProperty("payoutMultiplier").intValue = multipliers[i];
                so.ApplyModifiedPropertiesWithoutUndo();

                EditorUtility.SetDirty(data);
                symbols[i] = data;
            }

            return symbols;
        }

        private static void UpdatePrefabsAndScene(SymbolData[] symbols)
        {
            Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/bg_gradient.png");
            Sprite machineFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/slot-machine1.png");
            Sprite reelBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/slot-machine2.png");
            Sprite middleBoxSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/slot_machine_Middle_box.png");
            Sprite btnSpinSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/slot_machine_buttons-02.png");
            Sprite btnIncSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/slot_machine_buttons-03.png");
            Sprite btnDecSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/slot_machine_buttons-04.png");

            // Update Reel.prefab placeholder slots with supplied symbol sprites
            string reelPrefabPath = "Assets/Prefabs/Reel.prefab";
            GameObject reelRoot = PrefabUtility.LoadPrefabContents(reelPrefabPath);
            if (reelRoot != null)
            {
                ReelView reelView = reelRoot.GetComponent<ReelView>();
                if (reelView != null)
                {
                    for (int i = 0; i < reelView.SymbolSlots.Count; i++)
                    {
                        SymbolData sym = symbols[i % symbols.Length];
                        reelView.SymbolSlots[i].SetVisual(sym.Sprite, Color.white, string.Empty);
                    }
                }
                PrefabUtility.SaveAsPrefabAsset(reelRoot, reelPrefabPath);
                PrefabUtility.UnloadPrefabContents(reelRoot);
            }

            // Update SlotMachinePanel.prefab
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot != null)
            {
                Image panelImg = panelRoot.GetComponent<Image>();
                if (panelImg != null && machineFrameSprite != null)
                {
                    panelImg.sprite = machineFrameSprite;
                    panelImg.color = Color.white;
                    panelImg.preserveAspect = true;
                }

                Transform reelsContainer = panelRoot.transform.Find("ReelsContainer");
                if (reelsContainer != null && reelBgSprite != null)
                {
                    Image rcImg = reelsContainer.GetComponent<Image>();
                    if (rcImg != null)
                    {
                        rcImg.sprite = reelBgSprite;
                        rcImg.color = Color.white;
                    }
                }

                // Add or update MiddlePayline graphic
                Transform middlePayline = panelRoot.transform.Find("MiddlePayline");
                if (middlePayline == null && middleBoxSprite != null)
                {
                    GameObject mpObj = new GameObject("MiddlePayline", typeof(RectTransform), typeof(Image));
                    mpObj.transform.SetParent(panelRoot.transform, false);
                    RectTransform mpRect = mpObj.GetComponent<RectTransform>();
                    mpRect.anchorMin = new Vector2(0.08f, 0.38f);
                    mpRect.anchorMax = new Vector2(0.92f, 0.56f);
                    mpRect.offsetMin = Vector2.zero;
                    mpRect.offsetMax = Vector2.zero;

                    Image mpImg = mpObj.GetComponent<Image>();
                    mpImg.sprite = middleBoxSprite;
                    mpImg.color = Color.white;
                    mpImg.raycastTarget = false;
                }

                // Update buttons
                AssignButtonSprite(panelRoot.transform.Find("ControlsBar/SpinButton"), btnSpinSprite);
                AssignButtonSprite(panelRoot.transform.Find("ControlsBar/BetIncreaseButton"), btnIncSprite);
                AssignButtonSprite(panelRoot.transform.Find("ControlsBar/BetDecreaseButton"), btnDecSprite);

                PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
                PrefabUtility.UnloadPrefabContents(panelRoot);
            }

            // Update SampleScene.unity Background
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject bgObj = GameObject.Find("SlotMachineCanvas/Background");
            if (bgObj != null && bgSprite != null)
            {
                Image bgImg = bgObj.GetComponent<Image>();
                if (bgImg != null)
                {
                    bgImg.sprite = bgSprite;
                    bgImg.color = Color.white;
                }
            }
            EditorSceneManager.SaveScene(scene);
        }

        private static void AssignButtonSprite(Transform btnTransform, Sprite sprite)
        {
            if (btnTransform == null || sprite == null) return;
            Image img = btnTransform.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = sprite;
                img.color = Color.white;
                img.preserveAspect = true;
            }
        }

        [MenuItem("Slot Machine/Refine Visual Layout (Step 2.6)")]
        public static void RefineVisualLayout()
        {
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot == null)
            {
                Debug.LogError("[SlotMachineAssetIntegrator] Could not load SlotMachinePanel.prefab");
                return;
            }

            // 1. Remove duplicate TitleText ("LUCKY SLOTS")
            Transform titleTransform = panelRoot.transform.Find("TitleText");
            if (titleTransform != null)
            {
                Object.DestroyImmediate(titleTransform.gameObject);
            }

            // 2. Refine ReelsContainer alignment and spacing
            Transform reelsContainer = panelRoot.transform.Find("ReelsContainer");
            if (reelsContainer != null)
            {
                RectTransform rcRect = reelsContainer.GetComponent<RectTransform>();
                rcRect.anchorMin = new Vector2(0.12f, 0.24f);
                rcRect.anchorMax = new Vector2(0.88f, 0.72f);
                rcRect.offsetMin = Vector2.zero;
                rcRect.offsetMax = Vector2.zero;

                HorizontalLayoutGroup hlg = reelsContainer.GetComponent<HorizontalLayoutGroup>();
                if (hlg != null)
                {
                    hlg.padding = new RectOffset(24, 24, 16, 16);
                    hlg.spacing = 28f;
                    hlg.childAlignment = TextAnchor.MiddleCenter;
                }
            }

            // 3. Center MiddlePayline without obscuring symbols
            Transform middlePayline = panelRoot.transform.Find("MiddlePayline");
            if (middlePayline != null)
            {
                RectTransform mpRect = middlePayline.GetComponent<RectTransform>();
                mpRect.anchorMin = new Vector2(0.10f, 0.42f);
                mpRect.anchorMax = new Vector2(0.90f, 0.54f);
                mpRect.offsetMin = Vector2.zero;
                mpRect.offsetMax = Vector2.zero;

                Image mpImg = middlePayline.GetComponent<Image>();
                if (mpImg != null)
                {
                    mpImg.preserveAspect = true;
                    mpImg.raycastTarget = false;
                }
            }

            // 4. Refine ControlsBar and button scaling/labels
            Transform controlsBar = panelRoot.transform.Find("ControlsBar");
            if (controlsBar != null)
            {
                RectTransform cbRect = controlsBar.GetComponent<RectTransform>();
                cbRect.anchorMin = new Vector2(0.12f, 0.05f);
                cbRect.anchorMax = new Vector2(0.88f, 0.16f);
                cbRect.offsetMin = Vector2.zero;
                cbRect.offsetMax = Vector2.zero;

                HorizontalLayoutGroup hlg = controlsBar.GetComponent<HorizontalLayoutGroup>();
                if (hlg != null)
                {
                    hlg.spacing = 32f;
                }

                foreach (Transform child in controlsBar)
                {
                    Image btnImg = child.GetComponent<Image>();
                    if (btnImg != null)
                    {
                        btnImg.preserveAspect = true;
                    }

                    TMPro.TextMeshProUGUI label = child.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                    if (label != null)
                    {
                        label.alignment = TMPro.TextAlignmentOptions.Center;
                        label.enableAutoSizing = true;
                        label.fontSizeMin = 16;
                        label.fontSizeMax = 28;
                    }
                }
            }

            PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
            PrefabUtility.UnloadPrefabContents(panelRoot);
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotMachineAssetIntegrator] Visual refinement pass completed.");
        }

        [MenuItem("Slot Machine/Final UI Polish (Step 5)")]
        public static void FinalUIPolish()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Final UI Polish (Step 5)'.");
                return;
            }
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot == null)
            {
                Debug.LogError("[SlotMachineAssetIntegrator] Could not load SlotMachinePanel.prefab");
                return;
            }

            // Center and scale SlotMachinePanel cleanly within 1920x1080
            RectTransform panelRect = panelRoot.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(1020f, 780f);
            panelRect.anchoredPosition = new Vector2(0f, -15f);

            // 1. Move HUDBar above the JACKPOT heading so it never overlaps
            Transform hudBar = panelRoot.transform.Find("HUDBar");
            if (hudBar != null)
            {
                RectTransform hudRect = hudBar.GetComponent<RectTransform>();
                hudRect.anchorMin = new Vector2(0.02f, 1.02f);
                hudRect.anchorMax = new Vector2(0.98f, 1.13f);
                hudRect.offsetMin = Vector2.zero;
                hudRect.offsetMax = Vector2.zero;
            }

            // 2. Move MiddlePayline behind ReelsContainer and make it a subtle highlight
            Transform reelsContainer = panelRoot.transform.Find("ReelsContainer");
            Transform middlePayline = panelRoot.transform.Find("MiddlePayline");
            if (middlePayline != null)
            {
                if (reelsContainer != null)
                {
                    middlePayline.SetSiblingIndex(reelsContainer.GetSiblingIndex());
                }

                RectTransform mpRect = middlePayline.GetComponent<RectTransform>();
                mpRect.anchorMin = new Vector2(0.10f, 0.41f);
                mpRect.anchorMax = new Vector2(0.90f, 0.55f);
                mpRect.offsetMin = Vector2.zero;
                mpRect.offsetMax = Vector2.zero;

                Image mpImg = middlePayline.GetComponent<Image>();
                if (mpImg != null)
                {
                    mpImg.color = new Color(1f, 1f, 1f, 0.35f);
                    mpImg.preserveAspect = true;
                    mpImg.raycastTarget = false;
                }
            }

            // 3. Reposition ControlsBar cleanly below the machine panel with centered labels
            Transform controlsBar = panelRoot.transform.Find("ControlsBar");
            if (controlsBar != null)
            {
                RectTransform cbRect = controlsBar.GetComponent<RectTransform>();
                cbRect.anchorMin = new Vector2(0.10f, -0.14f);
                cbRect.anchorMax = new Vector2(0.90f, -0.02f);
                cbRect.offsetMin = Vector2.zero;
                cbRect.offsetMax = Vector2.zero;

                HorizontalLayoutGroup hlg = controlsBar.GetComponent<HorizontalLayoutGroup>();
                if (hlg != null)
                {
                    hlg.spacing = 36f;
                    hlg.childAlignment = TextAnchor.MiddleCenter;
                }

                foreach (Transform child in controlsBar)
                {
                    Image btnImg = child.GetComponent<Image>();
                    if (btnImg != null)
                    {
                        btnImg.preserveAspect = true;
                    }

                    TMPro.TextMeshProUGUI label = child.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                    if (label != null)
                    {
                        label.alignment = TMPro.TextAlignmentOptions.Center;
                        label.enableAutoSizing = true;
                        label.fontSizeMin = 18;
                        label.fontSizeMax = 30;
                    }
                }
            }

            PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
            PrefabUtility.UnloadPrefabContents(panelRoot);
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotMachineAssetIntegrator] Final UI Polish (Step 5) completed.");
        }

        [MenuItem("Slot Machine/Style Colored Buttons (Step 5.1)")]
        public static void StyleColoredButtons()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Style Colored Buttons (Step 5.1)'.");
                return;
            }

            Sprite roundedSprite = CreateOrLoadRoundedButtonSprite();
            Color royalBlue = new Color(0.141f, 0.341f, 0.651f, 1f);   // #2457A6
            Color casinoGreen = new Color(0.098f, 0.659f, 0.353f, 1f); // #19A85A

            // 1. Update SlotMachinePanel.prefab
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot != null)
            {
                ApplyButtonStyle(panelRoot.transform.Find("ControlsBar/BetDecreaseButton"), roundedSprite, royalBlue, "BET -");
                ApplyButtonStyle(panelRoot.transform.Find("ControlsBar/SpinButton"), roundedSprite, casinoGreen, "SPIN");
                ApplyButtonStyle(panelRoot.transform.Find("ControlsBar/BetIncreaseButton"), roundedSprite, royalBlue, "BET +");

                PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
                PrefabUtility.UnloadPrefabContents(panelRoot);
            }

            // 2. Update actual SampleScene.unity objects directly (handles any prefab overrides)
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera mainCam = Camera.main;
            if (mainCam != null && mainCam.GetComponent<AudioListener>() == null)
            {
                mainCam.gameObject.AddComponent<AudioListener>();
            }

            GameObject scenePanel = GameObject.Find("SlotMachineCanvas/SlotMachinePanel");
            if (scenePanel != null)
            {
                Transform betDec = scenePanel.transform.Find("ControlsBar/BetDecreaseButton");
                Transform spin = scenePanel.transform.Find("ControlsBar/SpinButton");
                Transform betInc = scenePanel.transform.Find("ControlsBar/BetIncreaseButton");

                ApplyButtonStyle(betDec, roundedSprite, royalBlue, "BET -");
                ApplyButtonStyle(spin, roundedSprite, casinoGreen, "SPIN");
                ApplyButtonStyle(betInc, roundedSprite, royalBlue, "BET +");

                EditorUtility.SetDirty(scenePanel);
            }
            else
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Could not find SlotMachineCanvas/SlotMachinePanel in SampleScene.");
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log($"[SlotMachineAssetIntegrator] Button styling applied: BET - = #{ColorUtility.ToHtmlStringRGB(royalBlue)}, SPIN = #{ColorUtility.ToHtmlStringRGB(casinoGreen)}, BET + = #{ColorUtility.ToHtmlStringRGB(royalBlue)}");
        }

        private static void ApplyButtonStyle(Transform btnTransform, Sprite roundedSprite, Color baseColor, string labelText)
        {
            if (btnTransform == null)
            {
                Debug.LogWarning($"[SlotMachineAssetIntegrator] Missing button transform for '{labelText}'.");
                return;
            }

            Image img = btnTransform.GetComponent<Image>();
            if (img != null)
            {
                img.enabled = true;
                img.sprite = roundedSprite;
                img.type = Image.Type.Sliced;
                img.preserveAspect = false;
                img.color = baseColor;
                EditorUtility.SetDirty(img);
            }

            Button btn = btnTransform.GetComponent<Button>();
            if (btn != null)
            {
                btn.targetGraphic = img;
                ColorBlock cb = btn.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
                cb.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
                cb.selectedColor = Color.white;
                cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.75f);
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
                EditorUtility.SetDirty(btn);
            }

            TMPro.TextMeshProUGUI label = btnTransform.GetComponentInChildren<TMPro.TextMeshProUGUI>(true);
            if (label != null)
            {
                label.transform.SetAsLastSibling();
                label.text = labelText;
                label.color = Color.white;
                label.fontStyle = TMPro.FontStyles.Bold;
                label.alignment = TMPro.TextAlignmentOptions.Center;
                label.enableAutoSizing = true;
                label.fontSizeMin = 20;
                label.fontSizeMax = 32;
                EditorUtility.SetDirty(label);
            }
        }

        private static Sprite CreateOrLoadRoundedButtonSprite()
        {
            string path = $"{SpritesDir}/RoundedButton.png";
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;

            int size = 64;
            int radius = 14;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int dx = Mathf.Max(0, Mathf.Max(radius - x, x - (size - 1 - radius)));
                    int dy = Mathf.Max(0, Mathf.Max(radius - y, y - (size - 1 - radius)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist <= radius - 1.5f)
                    {
                        tex.SetPixel(x, y, Color.white);
                    }
                    else if (dist <= radius)
                    {
                        // Subtle darker border
                        tex.SetPixel(x, y, new Color(0.75f, 0.75f, 0.75f, 1f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.spriteBorder = new Vector4(radius, radius, radius, radius);
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        [MenuItem("Slot Machine/Upgrade HUD & Spin Result Panel (Step 6)")]
        public static void UpgradeHUDAndResultPanel()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Upgrade HUD & Spin Result Panel (Step 6)'.");
                return;
            }

            Sprite roundedSprite = CreateOrLoadRoundedButtonSprite();
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot == null)
            {
                Debug.LogError("[SlotMachineAssetIntegrator] Could not load SlotMachinePanel.prefab");
                return;
            }

            ApplyStep6ToPanel(panelRoot, roundedSprite);
            PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
            PrefabUtility.UnloadPrefabContents(panelRoot);

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera mainCam = Camera.main;
            if (mainCam != null && mainCam.GetComponent<AudioListener>() == null)
            {
                mainCam.gameObject.AddComponent<AudioListener>();
            }

            GameObject scenePanel = GameObject.Find("SlotMachineCanvas/SlotMachinePanel");
            if (scenePanel != null)
            {
                ApplyStep6ToPanel(scenePanel, roundedSprite);
                EditorUtility.SetDirty(scenePanel);
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotMachineAssetIntegrator] Step 6 HUD Cards & Spin Result Panel applied successfully.");
        }

        private static void ApplyStep6ToPanel(GameObject panelRoot, Sprite roundedSprite)
        {
            RectTransform panelRect = panelRoot.GetComponent<RectTransform>();
            panelRect.sizeDelta = new Vector2(1020f, 700f);
            panelRect.anchoredPosition = new Vector2(0f, 30f);

            // A. HUD Background Cards
            Transform hudBar = panelRoot.transform.Find("HUDBar");
            if (hudBar != null)
            {
                RectTransform hudRect = hudBar.GetComponent<RectTransform>();
                hudRect.anchorMin = new Vector2(0.02f, 1.03f);
                hudRect.anchorMax = new Vector2(0.98f, 1.15f);
                hudRect.offsetMin = Vector2.zero;
                hudRect.offsetMax = Vector2.zero;

                HorizontalLayoutGroup hlg = hudBar.GetComponent<HorizontalLayoutGroup>();
                if (hlg != null) hlg.spacing = 20f;

                WrapHudTextInCard(hudBar, "CreditsText", "CreditsCard", roundedSprite, new Color(0.141f, 0.341f, 0.651f, 1f));    // #2457A6
                WrapHudTextInCard(hudBar, "CurrentBetText", "BetCard", roundedSprite, new Color(0.204f, 0.255f, 0.373f, 1f));     // #34415F
                WrapHudTextInCard(hudBar, "LastWinText", "LastWinCard", roundedSprite, new Color(0.090f, 0.420f, 0.314f, 1f));    // #176B50
            }

            // B. Spin Result Panel (below reels, above ControlsBar)
            Transform oldResult = panelRoot.transform.Find("SpinResultPanel");
            if (oldResult != null) Object.DestroyImmediate(oldResult.gameObject);

            GameObject resultPanel = new GameObject("SpinResultPanel", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(CanvasGroup));
            resultPanel.transform.SetParent(panelRoot.transform, false);
            RectTransform rpRect = resultPanel.GetComponent<RectTransform>();
            rpRect.anchorMin = new Vector2(0.10f, -0.15f);
            rpRect.anchorMax = new Vector2(0.90f, -0.01f);
            rpRect.offsetMin = Vector2.zero;
            rpRect.offsetMax = Vector2.zero;

            Image rpImg = resultPanel.GetComponent<Image>();
            rpImg.sprite = roundedSprite;
            rpImg.type = Image.Type.Sliced;
            rpImg.color = new Color(0.090f, 0.114f, 0.224f, 0.98f); // #171D39

            Outline rpOutline = resultPanel.GetComponent<Outline>();
            rpOutline.effectColor = new Color(0.839f, 0.714f, 0.365f, 1f); // #D6B65D
            rpOutline.effectDistance = new Vector2(2f, -2f);

            TMPro.TextMeshProUGUI heading = CreateResultTMP("HeadingText", resultPanel.transform, "SPIN RESULT", 18, TMPro.FontStyles.Bold, new Color(0.839f, 0.714f, 0.365f, 1f), new Vector2(0.05f, 0.66f), new Vector2(0.95f, 0.95f));
            TMPro.TextMeshProUGUI symbolsText = CreateResultTMP("SymbolsText", resultPanel.transform, "-  |  -  |  -", 22, TMPro.FontStyles.Bold, Color.white, new Vector2(0.05f, 0.34f), new Vector2(0.95f, 0.66f));
            TMPro.TextMeshProUGUI messageText = CreateResultTMP("MessageText", resultPanel.transform, "PRESS SPIN TO PLAY", 20, TMPro.FontStyles.Bold, new Color(0.75f, 0.90f, 1f, 1f), new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.34f));

            // Reposition ControlsBar below SpinResultPanel
            Transform controlsBar = panelRoot.transform.Find("ControlsBar");
            if (controlsBar != null)
            {
                RectTransform cbRect = controlsBar.GetComponent<RectTransform>();
                cbRect.anchorMin = new Vector2(0.10f, -0.30f);
                cbRect.anchorMax = new Vector2(0.90f, -0.18f);
                cbRect.offsetMin = Vector2.zero;
                cbRect.offsetMax = Vector2.zero;
            }

            // Wire SlotMachineUI Spin Result references
            SlotMachineUI ui = panelRoot.GetComponent<SlotMachineUI>();
            if (ui != null)
            {
                SerializedObject so = new SerializedObject(ui);
                so.FindProperty("spinResultSymbolsText").objectReferenceValue = symbolsText;
                so.FindProperty("spinResultMessageText").objectReferenceValue = messageText;
                so.FindProperty("spinResultCanvasGroup").objectReferenceValue = resultPanel.GetComponent<CanvasGroup>();
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void WrapHudTextInCard(Transform hudBar, string textName, string cardName, Sprite roundedSprite, Color cardColor)
        {
            Transform existingCard = hudBar.Find(cardName);
            Transform textTransform = existingCard != null ? existingCard.Find(textName) : hudBar.Find(textName);
            if (textTransform == null) return;

            GameObject cardObj;
            if (existingCard == null)
            {
                cardObj = new GameObject(cardName, typeof(RectTransform), typeof(Image), typeof(Outline));
                cardObj.transform.SetParent(hudBar, false);
                cardObj.transform.SetSiblingIndex(textTransform.GetSiblingIndex());
                textTransform.SetParent(cardObj.transform, false);
            }
            else
            {
                cardObj = existingCard.gameObject;
            }

            Image cardImg = cardObj.GetComponent<Image>();
            cardImg.sprite = roundedSprite;
            cardImg.type = Image.Type.Sliced;
            cardImg.color = cardColor;

            Outline outline = cardObj.GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = new Color(0f, 0f, 0f, 0.35f);
                outline.effectDistance = new Vector2(2f, -2f);
            }

            RectTransform tRect = textTransform.GetComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = new Vector2(10f, 4f);
            tRect.offsetMax = new Vector2(-10f, -4f);

            TMPro.TextMeshProUGUI tmp = textTransform.GetComponent<TMPro.TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.color = Color.white;
                tmp.fontStyle = TMPro.FontStyles.Bold;
                tmp.alignment = TMPro.TextAlignmentOptions.Center;
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 18;
                tmp.fontSizeMax = 28;
            }
        }

        private static TMPro.TextMeshProUGUI CreateResultTMP(string name, Transform parent, string text, float fontSize, TMPro.FontStyles style, Color color, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            TMPro.TextMeshProUGUI tmp = obj.GetComponent<TMPro.TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TMPro.TextAlignmentOptions.Center;
            return tmp;
        }

        [MenuItem("Slot Machine/Casino Visual Redesign (Step 7)")]
        public static void CasinoVisualRedesign()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Casino Visual Redesign (Step 7)'.");
                return;
            }

            Sprite roundedSprite = CreateOrLoadRoundedButtonSprite();
            Color goldBorder = new Color(0.839f, 0.714f, 0.365f, 1f); // #D6B65D

            // 1. Update SymbolSlot.prefab with dark individual background + subtle gold border
            string slotPrefabPath = "Assets/Prefabs/SymbolSlot.prefab";
            GameObject slotRoot = PrefabUtility.LoadPrefabContents(slotPrefabPath);
            if (slotRoot != null)
            {
                Image slotBg = slotRoot.GetComponent<Image>();
                if (slotBg != null)
                {
                    slotBg.sprite = roundedSprite;
                    slotBg.type = Image.Type.Sliced;
                    slotBg.color = new Color(0.067f, 0.082f, 0.141f, 0.95f); // #111524
                }

                Outline slotOutline = slotRoot.GetComponent<Outline>() ?? slotRoot.AddComponent<Outline>();
                slotOutline.effectColor = new Color(0.549f, 0.427f, 0.180f, 0.7f);
                slotOutline.effectDistance = new Vector2(1.5f, -1.5f);

                PrefabUtility.SaveAsPrefabAsset(slotRoot, slotPrefabPath);
                PrefabUtility.UnloadPrefabContents(slotRoot);
            }

            // 2. Update SlotMachinePanel.prefab
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot != null)
            {
                ApplyCasinoRedesignToPanel(panelRoot, roundedSprite, goldBorder);
                PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
                PrefabUtility.UnloadPrefabContents(panelRoot);
            }

            // 3. Update SampleScene.unity
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject bgObj = GameObject.Find("SlotMachineCanvas/Background");
            if (bgObj != null)
            {
                Image bgImg = bgObj.GetComponent<Image>();
                if (bgImg != null)
                {
                    bgImg.color = new Color(0.55f, 0.35f, 0.75f, 1f); // Rich dark casino purple tint
                }
            }

            GameObject scenePanel = GameObject.Find("SlotMachineCanvas/SlotMachinePanel");
            if (scenePanel != null)
            {
                ApplyCasinoRedesignToPanel(scenePanel, roundedSprite, goldBorder);
                EditorUtility.SetDirty(scenePanel);
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotMachineAssetIntegrator] Casino Visual Redesign (Step 7) applied successfully.");
        }

        private static void ApplyCasinoRedesignToPanel(GameObject panelRoot, Sprite roundedSprite, Color goldBorder)
        {
            ApplyStep6ToPanel(panelRoot, roundedSprite);

            // Gold-bordered HUD cards
            UpdateCardStyle(panelRoot.transform.Find("HUDBar/CreditsCard"), new Color(0.086f, 0.235f, 0.502f, 1f), goldBorder);
            UpdateCardStyle(panelRoot.transform.Find("HUDBar/BetCard"), new Color(0.231f, 0.098f, 0.369f, 1f), goldBorder);
            UpdateCardStyle(panelRoot.transform.Find("HUDBar/LastWinCard"), new Color(0.055f, 0.353f, 0.212f, 1f), goldBorder);

            // Subtle warm gold glow on MiddlePayline behind reels
            Transform mp = panelRoot.transform.Find("MiddlePayline");
            if (mp != null)
            {
                Image mpImg = mp.GetComponent<Image>();
                if (mpImg != null)
                {
                    mpImg.color = new Color(1f, 0.85f, 0.35f, 0.28f);
                }
            }

            // Gold-bordered buttons with SPIN slightly wider
            StyleCasinoButton(panelRoot.transform.Find("ControlsBar/BetDecreaseButton"), new Color(0.141f, 0.341f, 0.651f, 1f), goldBorder, 200f);
            StyleCasinoButton(panelRoot.transform.Find("ControlsBar/SpinButton"), new Color(0.098f, 0.659f, 0.353f, 1f), new Color(0.910f, 0.773f, 0.353f, 1f), 280f);
            StyleCasinoButton(panelRoot.transform.Find("ControlsBar/BetIncreaseButton"), new Color(0.141f, 0.341f, 0.651f, 1f), goldBorder, 200f);
        }

        private static void UpdateCardStyle(Transform card, Color bgColor, Color borderColor)
        {
            if (card == null) return;
            Image img = card.GetComponent<Image>();
            if (img != null) img.color = bgColor;

            Outline outline = card.GetComponent<Outline>() ?? card.gameObject.AddComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(2f, -2f);
        }

        private static void StyleCasinoButton(Transform btnTransform, Color bgColor, Color borderColor, float preferredWidth)
        {
            if (btnTransform == null) return;
            Image img = btnTransform.GetComponent<Image>();
            if (img != null) img.color = bgColor;

            Outline outline = btnTransform.GetComponent<Outline>() ?? btnTransform.gameObject.AddComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(2f, -2f);

            LayoutElement le = btnTransform.GetComponent<LayoutElement>() ?? btnTransform.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = preferredWidth;
        }

        [MenuItem("Slot Machine/Fit Reel Matrix Inside Cabinet (Step 7.1)")]
        public static void FitReelMatrixInsideCabinet()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Fit Reel Matrix Inside Cabinet (Step 7.1)'.");
                return;
            }

            // 1. Compact SymbolSlot.prefab
            string slotPrefabPath = "Assets/Prefabs/SymbolSlot.prefab";
            GameObject slotRoot = PrefabUtility.LoadPrefabContents(slotPrefabPath);
            if (slotRoot != null)
            {
                RectTransform slotRect = slotRoot.GetComponent<RectTransform>();
                slotRect.sizeDelta = new Vector2(150f, 72f);
                PrefabUtility.SaveAsPrefabAsset(slotRoot, slotPrefabPath);
                PrefabUtility.UnloadPrefabContents(slotRoot);
            }

            // 2. Compact Reel.prefab
            string reelPrefabPath = "Assets/Prefabs/Reel.prefab";
            GameObject reelRoot = PrefabUtility.LoadPrefabContents(reelPrefabPath);
            if (reelRoot != null)
            {
                RectTransform reelRect = reelRoot.GetComponent<RectTransform>();
                reelRect.sizeDelta = new Vector2(165f, 240f);

                Transform viewport = reelRoot.transform.Find("Viewport");
                if (viewport != null)
                {
                    RectTransform vpRect = viewport.GetComponent<RectTransform>();
                    vpRect.offsetMin = new Vector2(4f, 4f);
                    vpRect.offsetMax = new Vector2(-4f, -4f);

                    Transform slotsContainer = viewport.Find("SlotsContainer");
                    if (slotsContainer != null)
                    {
                        VerticalLayoutGroup vlg = slotsContainer.GetComponent<VerticalLayoutGroup>();
                        if (vlg != null) vlg.spacing = 6f;
                    }
                }

                PrefabUtility.SaveAsPrefabAsset(reelRoot, reelPrefabPath);
                PrefabUtility.UnloadPrefabContents(reelRoot);
            }

            // 3. Fit ReelsContainer & MiddlePayline in SlotMachinePanel.prefab
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot != null)
            {
                FitReelsInPanel(panelRoot);
                PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
                PrefabUtility.UnloadPrefabContents(panelRoot);
            }

            // 4. Fit ReelsContainer & MiddlePayline in SampleScene.unity
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera mainCam = Camera.main;
            if (mainCam != null && mainCam.GetComponent<AudioListener>() == null)
            {
                mainCam.gameObject.AddComponent<AudioListener>();
            }

            GameObject scenePanel = GameObject.Find("SlotMachineCanvas/SlotMachinePanel");
            if (scenePanel != null)
            {
                FitReelsInPanel(scenePanel);
                EditorUtility.SetDirty(scenePanel);
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotMachineAssetIntegrator] Step 7.1 Reel Matrix fitted inside cabinet window.");
        }

        private static void FitReelsInPanel(GameObject panelRoot)
        {
            Transform reelsContainer = panelRoot.transform.Find("ReelsContainer");
            if (reelsContainer != null)
            {
                RectTransform rcRect = reelsContainer.GetComponent<RectTransform>();
                rcRect.anchorMin = new Vector2(0.20f, 0.30f);
                rcRect.anchorMax = new Vector2(0.80f, 0.67f);
                rcRect.offsetMin = Vector2.zero;
                rcRect.offsetMax = Vector2.zero;

                HorizontalLayoutGroup hlg = reelsContainer.GetComponent<HorizontalLayoutGroup>();
                if (hlg != null)
                {
                    hlg.padding = new RectOffset(12, 12, 10, 10);
                    hlg.spacing = 14f;
                    hlg.childAlignment = TextAnchor.MiddleCenter;
                }
            }

            Transform middlePayline = panelRoot.transform.Find("MiddlePayline");
            if (middlePayline != null)
            {
                RectTransform mpRect = middlePayline.GetComponent<RectTransform>();
                mpRect.anchorMin = new Vector2(0.19f, 0.425f);
                mpRect.anchorMax = new Vector2(0.81f, 0.545f);
                mpRect.offsetMin = Vector2.zero;
                mpRect.offsetMax = Vector2.zero;
            }
        }

        [MenuItem("Slot Machine/Premium Casino Polish (Step 8)")]
        public static void PremiumCasinoPolish()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Premium Casino Polish (Step 8)'.");
                return;
            }

            Sprite roundedSprite = CreateOrLoadRoundedButtonSprite();
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot != null)
            {
                ApplyStep8ToPanel(panelRoot, roundedSprite);
                PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
                PrefabUtility.UnloadPrefabContents(panelRoot);
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera mainCam = Camera.main;
            if (mainCam != null && mainCam.GetComponent<AudioListener>() == null)
            {
                mainCam.gameObject.AddComponent<AudioListener>();
            }

            GameObject scenePanel = GameObject.Find("SlotMachineCanvas/SlotMachinePanel");
            if (scenePanel != null)
            {
                ApplyStep8ToPanel(scenePanel, roundedSprite);
                EditorUtility.SetDirty(scenePanel);
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotMachineAssetIntegrator] Premium Casino Polish (Step 8) applied successfully.");
        }

        private static void ApplyStep8ToPanel(GameObject panelRoot, Sprite roundedSprite)
        {
            Color goldBorder = new Color(0.839f, 0.714f, 0.365f, 1f);

            // 1. MiddlePayline thin gold border + subtle glow
            Transform mp = panelRoot.transform.Find("MiddlePayline");
            Image mpImg = mp != null ? mp.GetComponent<Image>() : null;
            if (mpImg != null)
            {
                mpImg.color = new Color(1f, 0.85f, 0.35f, 0.32f);
                Outline mpOutline = mp.GetComponent<Outline>() ?? mp.gameObject.AddComponent<Outline>();
                mpOutline.effectColor = goldBorder;
                mpOutline.effectDistance = new Vector2(2f, -2f);
            }

            // 2. Compact casino-style SpinResultPanel
            Transform rp = panelRoot.transform.Find("SpinResultPanel");
            if (rp != null)
            {
                RectTransform rpRect = rp.GetComponent<RectTransform>();
                rpRect.anchorMin = new Vector2(0.16f, -0.105f);
                rpRect.anchorMax = new Vector2(0.84f, -0.01f);
                rpRect.offsetMin = Vector2.zero;
                rpRect.offsetMax = Vector2.zero;

                Transform msg = rp.Find("MessageText");
                if (msg != null)
                {
                    TMPro.TextMeshProUGUI tmp = msg.GetComponent<TMPro.TextMeshProUGUI>();
                    if (tmp != null) tmp.text = "GOOD LUCK!";
                }
            }

            // 3. Sound ON/OFF Toggle Button in top-right
            Transform existingSound = panelRoot.transform.Find("SoundToggleButton");
            if (existingSound != null) Object.DestroyImmediate(existingSound.gameObject);

            GameObject soundObj = new GameObject("SoundToggleButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            soundObj.transform.SetParent(panelRoot.transform, false);
            RectTransform sRect = soundObj.GetComponent<RectTransform>();
            sRect.anchorMin = new Vector2(0.84f, 1.17f);
            sRect.anchorMax = new Vector2(0.98f, 1.24f);
            sRect.offsetMin = Vector2.zero;
            sRect.offsetMax = Vector2.zero;

            Image sImg = soundObj.GetComponent<Image>();
            sImg.sprite = roundedSprite;
            sImg.type = Image.Type.Sliced;
            sImg.color = new Color(0.14f, 0.17f, 0.28f, 0.95f);

            Outline sOutline = soundObj.GetComponent<Outline>();
            sOutline.effectColor = goldBorder;
            sOutline.effectDistance = new Vector2(1.5f, -1.5f);

            TMPro.TextMeshProUGUI sLabel = CreateResultTMP("Label", soundObj.transform, "SOUND: ON", 16, TMPro.FontStyles.Bold, Color.white, Vector2.zero, Vector2.one);

            // Wire SlotMachineUI references
            SlotMachineUI ui = panelRoot.GetComponent<SlotMachineUI>();
            if (ui != null)
            {
                SerializedObject so = new SerializedObject(ui);
                so.FindProperty("middlePaylineImage").objectReferenceValue = mpImg;
                so.FindProperty("soundToggleButton").objectReferenceValue = soundObj.GetComponent<Button>();
                so.FindProperty("soundToggleLabel").objectReferenceValue = sLabel;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        [MenuItem("Slot Machine/Wire Audio Manager (Step 9)")]
        public static void WireAudioManager()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] Exit Play Mode before running 'Slot Machine/Wire Audio Manager (Step 9)'.");
                return;
            }

            AudioClip spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Reel_Spin_Stop.wav");
            if (spinClip == null)
            {
                spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Reel_Spin_Stop.wav.mp3");
            }
            if (spinClip == null)
            {
                string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" });
                if (guids.Length > 0)
                {
                    spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guids[0]));
                }
            }

            if (spinClip == null)
            {
                Debug.LogWarning("[SlotMachineAssetIntegrator] No AudioClip found in Assets/Audio/.");
            }

            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot != null)
            {
                AttachAndWireAudio(panelRoot, spinClip);
                PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
                PrefabUtility.UnloadPrefabContents(panelRoot);
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera mainCam = Camera.main;
            if (mainCam != null && mainCam.GetComponent<AudioListener>() == null)
            {
                mainCam.gameObject.AddComponent<AudioListener>();
            }

            GameObject scenePanel = GameObject.Find("SlotMachineCanvas/SlotMachinePanel");
            if (scenePanel != null)
            {
                AttachAndWireAudio(scenePanel, spinClip);
                EditorUtility.SetDirty(scenePanel);
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotMachineAssetIntegrator] Step 9 Audio Manager wired successfully.");
        }

        private static void AttachAndWireAudio(GameObject panelRoot, AudioClip spinClip)
        {
            SlotMachine.Audio.SlotMachineAudioManager audioMgr = panelRoot.GetComponent<SlotMachine.Audio.SlotMachineAudioManager>();
            if (audioMgr == null)
            {
                audioMgr = panelRoot.AddComponent<SlotMachine.Audio.SlotMachineAudioManager>();
            }

            if (spinClip != null)
            {
                SerializedObject audioSo = new SerializedObject(audioMgr);
                audioSo.FindProperty("spinLoopClip").objectReferenceValue = spinClip;
                audioSo.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log($"[SlotMachineAssetIntegrator] Assigned spinLoopClip: {spinClip.name}");
            }

            SlotMachine.Core.SlotMachineController controller = panelRoot.GetComponent<SlotMachine.Core.SlotMachineController>();
            if (controller != null)
            {
                SerializedObject ctrlSo = new SerializedObject(controller);
                ctrlSo.FindProperty("audioManager").objectReferenceValue = audioMgr;
                ctrlSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}

