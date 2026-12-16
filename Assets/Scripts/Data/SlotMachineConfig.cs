using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine.Data
{
    /// <summary>
    /// Defines a single payline by specifying which visible row index
    /// is checked on each reel (from left to right).
    /// </summary>
    [Serializable]
    public class PaylineConfig
    {
        [Tooltip("Optional label for this payline (e.g., 'Middle Row', 'Top Row', 'Diagonal').")]
        [SerializeField] private string paylineName = "Payline";

        [Tooltip("Row index (0 = top, 1 = middle, etc.) for each reel from left to right.")]
        [SerializeField] private int[] rowIndices = new int[] { 1, 1, 1 };

        public string PaylineName => paylineName;
        public IReadOnlyList<int> RowIndices => rowIndices;

        public void Validate(int reelCount, int visibleRows)
        {
            if (rowIndices == null || rowIndices.Length != reelCount)
            {
                int[] resized = new int[reelCount];
                int defaultRow = Mathf.Clamp(visibleRows / 2, 0, Mathf.Max(0, visibleRows - 1));

                for (int i = 0; i < reelCount; i++)
                {
                    resized[i] = (rowIndices != null && i < rowIndices.Length) ? rowIndices[i] : defaultRow;
                }

                rowIndices = resized;
            }

            int maxRowIndex = Mathf.Max(0, visibleRows - 1);
            for (int i = 0; i < rowIndices.Length; i++)
            {
                rowIndices[i] = Mathf.Clamp(rowIndices[i], 0, maxRowIndex);
            }
        }
    }

    /// <summary>
    /// Central configuration asset for the slot machine's layout,
    /// spin timing, betting options, and paylines.
    /// </summary>
    [CreateAssetMenu(fileName = "SlotMachineConfig", menuName = "Slot Machine/Slot Machine Config", order = 2)]
    public class SlotMachineConfig : ScriptableObject
    {
        [Header("Reel Layout")]
        [Tooltip("Total number of vertical reels in the slot machine (minimum 3).")]
        [Min(3)]
        [SerializeField] private int reelCount = 3;

        [Tooltip("Number of symbol rows visible per reel at once.")]
        [Min(1)]
        [SerializeField] private int visibleRows = 3;

        [Header("Spin Settings")]
        [Tooltip("Base duration (in seconds) for a reel spin before stopping.")]
        [Min(0.1f)]
        [SerializeField] private float spinDuration = 1.5f;

        [Header("Betting")]
        [Tooltip("Available bet amounts the player can cycle through.")]
        [SerializeField] private int[] availableBets = new int[] { 10, 25, 50, 100 };

        [Header("Paylines")]
        [Tooltip("List of paylines evaluated after all reels stop spinning.")]
        [SerializeField] private List<PaylineConfig> paylines = new List<PaylineConfig>
        {
            new PaylineConfig()
        };

        public int ReelCount => reelCount;
        public int VisibleRows => visibleRows;
        public float SpinDuration => spinDuration;
        public IReadOnlyList<int> AvailableBets => availableBets;
        public IReadOnlyList<PaylineConfig> Paylines => paylines;

        private void OnValidate()
        {
            if (reelCount < 3)
            {
                reelCount = 3;
            }

            if (visibleRows < 1)
            {
                visibleRows = 1;
            }

            if (spinDuration < 0.1f)
            {
                spinDuration = 0.1f;
            }

            if (availableBets == null || availableBets.Length == 0)
            {
                availableBets = new int[] { 10 };
            }
            else
            {
                for (int i = 0; i < availableBets.Length; i++)
                {
                    if (availableBets[i] < 1)
                    {
                        availableBets[i] = 1;
                    }
                }
            }

            if (paylines != null)
            {
                for (int i = 0; i < paylines.Count; i++)
                {
                    if (paylines[i] != null)
                    {
                        paylines[i].Validate(reelCount, visibleRows);
                    }
                }
            }
        }
    }
}

