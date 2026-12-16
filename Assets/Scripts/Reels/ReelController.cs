using System;
using System.Collections;
using System.Collections.Generic;
using SlotMachine.Data;
using SlotMachine.UI;
using UnityEngine;

namespace SlotMachine.Reels
{
    /// <summary>
    /// Controls a single reel's weighted random symbol selection and coroutine-based spin animation.
    /// </summary>
    public class ReelController : MonoBehaviour
    {
        [SerializeField] private ReelView reelView;

        private readonly SymbolData[] _visibleSymbols = new SymbolData[3];

        public SymbolData MiddleSymbol => _visibleSymbols.Length > 1 ? _visibleSymbols[1] : null;

        private void Awake()
        {
            if (reelView == null)
            {
                reelView = GetComponent<ReelView>();
            }
        }

        public void InitializeRandom(IReadOnlyList<SymbolData> symbolPool)
        {
            if (symbolPool == null || symbolPool.Count == 0 || reelView == null) return;

            for (int i = 0; i < _visibleSymbols.Length; i++)
            {
                _visibleSymbols[i] = PickWeightedSymbol(symbolPool);
            }

            RefreshVisuals();
        }

        public IEnumerator SpinRoutine(IReadOnlyList<SymbolData> symbolPool, float duration, float tickInterval, Action onComplete = null)
        {
            if (symbolPool == null || symbolPool.Count == 0 || reelView == null)
            {
                onComplete?.Invoke();
                yield break;
            }

            float elapsed = 0f;
            WaitForSeconds wait = new WaitForSeconds(Mathf.Max(0.03f, tickInterval));

            while (elapsed < duration)
            {
                // Shift symbols downward (0 -> 1 -> 2) and insert new weighted symbol at top (0)
                _visibleSymbols[2] = _visibleSymbols[1];
                _visibleSymbols[1] = _visibleSymbols[0];
                _visibleSymbols[0] = PickWeightedSymbol(symbolPool);

                RefreshVisuals();

                yield return wait;
                elapsed += tickInterval;
            }

            // Final landing symbols
            for (int i = 0; i < _visibleSymbols.Length; i++)
            {
                _visibleSymbols[i] = PickWeightedSymbol(symbolPool);
            }
            RefreshVisuals();

            onComplete?.Invoke();
        }

        private void RefreshVisuals()
        {
            if (reelView == null || reelView.SymbolSlots == null) return;

            int count = Mathf.Min(_visibleSymbols.Length, reelView.SymbolSlots.Count);
            for (int i = 0; i < count; i++)
            {
                SymbolData sym = _visibleSymbols[i];
                if (sym != null)
                {
                    reelView.SymbolSlots[i].SetVisual(sym.Sprite, Color.white, sym.DisplayName);
                }
            }
        }

        public static SymbolData PickWeightedSymbol(IReadOnlyList<SymbolData> pool)
        {
            if (pool == null || pool.Count == 0) return null;

            int totalWeight = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] != null)
                {
                    totalWeight += Mathf.Max(1, pool[i].SelectionWeight);
                }
            }

            if (totalWeight <= 0) return pool[0];

            int roll = UnityEngine.Random.Range(0, totalWeight);
            int cumulative = 0;

            for (int i = 0; i < pool.Count; i++)
            {
                SymbolData sym = pool[i];
                if (sym == null) continue;

                cumulative += Mathf.Max(1, sym.SelectionWeight);
                if (roll < cumulative)
                {
                    return sym;
                }
            }

            return pool[pool.Count - 1];
        }
    }
}

