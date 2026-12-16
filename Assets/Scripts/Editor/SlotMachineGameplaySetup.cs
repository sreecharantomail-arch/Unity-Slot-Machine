using System.Collections.Generic;
using SlotMachine.Core;
using SlotMachine.Data;
using SlotMachine.Reels;
using SlotMachine.UI;
using UnityEditor;
using UnityEngine;

namespace SlotMachine.Editor
{
    public static class SlotMachineGameplaySetup
    {
        [MenuItem("Slot Machine/Wire Gameplay (Steps 3 & 4)")]
        public static void WireGameplay()
        {
            // 1. Create or load SlotMachineConfig.asset
            string configPath = "Assets/ScriptableObjects/SlotMachineConfig.asset";
            SlotMachineConfig config = AssetDatabase.LoadAssetAtPath<SlotMachineConfig>(configPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<SlotMachineConfig>();
                AssetDatabase.CreateAsset(config, configPath);
            }

            // 2. Load Symbol_1..4.asset
            List<SymbolData> symbols = new List<SymbolData>();
            for (int i = 1; i <= 4; i++)
            {
                SymbolData sym = AssetDatabase.LoadAssetAtPath<SymbolData>($"Assets/ScriptableObjects/Symbol_{i}.asset");
                if (sym != null) symbols.Add(sym);
            }

            // 3. Add ReelController to Reel.prefab
            string reelPrefabPath = "Assets/Prefabs/Reel.prefab";
            GameObject reelRoot = PrefabUtility.LoadPrefabContents(reelPrefabPath);
            if (reelRoot != null)
            {
                if (reelRoot.GetComponent<ReelController>() == null)
                {
                    reelRoot.AddComponent<ReelController>();
                }
                PrefabUtility.SaveAsPrefabAsset(reelRoot, reelPrefabPath);
                PrefabUtility.UnloadPrefabContents(reelRoot);
            }

            // 4. Add SlotMachineController to SlotMachinePanel.prefab and wire references
            string panelPrefabPath = "Assets/Prefabs/SlotMachinePanel.prefab";
            GameObject panelRoot = PrefabUtility.LoadPrefabContents(panelPrefabPath);
            if (panelRoot != null)
            {
                SlotMachineController controller = panelRoot.GetComponent<SlotMachineController>();
                if (controller == null)
                {
                    controller = panelRoot.AddComponent<SlotMachineController>();
                }

                SlotMachineUI ui = panelRoot.GetComponent<SlotMachineUI>();
                ReelController[] reelControllers = panelRoot.GetComponentsInChildren<ReelController>(true);

                SerializedObject so = new SerializedObject(controller);
                so.FindProperty("config").objectReferenceValue = config;
                so.FindProperty("ui").objectReferenceValue = ui;

                SerializedProperty symProp = so.FindProperty("symbols");
                symProp.arraySize = symbols.Count;
                for (int i = 0; i < symbols.Count; i++)
                {
                    symProp.GetArrayElementAtIndex(i).objectReferenceValue = symbols[i];
                }

                SerializedProperty reelsProp = so.FindProperty("reels");
                reelsProp.arraySize = reelControllers.Length;
                for (int i = 0; i < reelControllers.Length; i++)
                {
                    reelsProp.GetArrayElementAtIndex(i).objectReferenceValue = reelControllers[i];
                }

                so.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(panelRoot, panelPrefabPath);
                PrefabUtility.UnloadPrefabContents(panelRoot);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SlotMachineGameplaySetup] Steps 3 & 4 gameplay wired successfully.");
        }
    }
}

