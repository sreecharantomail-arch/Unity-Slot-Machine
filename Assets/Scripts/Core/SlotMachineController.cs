using System.Collections;
using System.Collections.Generic;
using SlotMachine.Audio;
using SlotMachine.Data;
using SlotMachine.Reels;
using SlotMachine.UI;
using TMPro;
using UnityEngine;

namespace SlotMachine.Core
{
    /// <summary>
    /// Coordinates slot machine state, betting, credits, reel spins, and payline evaluation.
    /// </summary>
    public class SlotMachineController : MonoBehaviour
    {
        [Header("Configuration & Data")]
        [SerializeField] private SlotMachineConfig config;
        [SerializeField] private List<SymbolData> symbols = new List<SymbolData>();

        [Header("Scene References")]
        [SerializeField] private SlotMachineUI ui;
        [SerializeField] private List<ReelController> reels = new List<ReelController>();
        [SerializeField] private TMP_Text winMessageText;
        [SerializeField] private SlotMachineAudioManager audioManager;

        [Header("Starting State")]
        [SerializeField] private int startingCredits = 1000;
        [SerializeField] private float reelStopDelay = 0.35f;
        [SerializeField] private float spinTickInterval = 0.06f;

        private int _credits;
        private int _currentBetIndex;
        private bool _isSpinning;

        private int CurrentBet
        {
            get
            {
                if (config != null && config.AvailableBets != null && config.AvailableBets.Count > 0)
                {
                    return config.AvailableBets[Mathf.Clamp(_currentBetIndex, 0, config.AvailableBets.Count - 1)];
                }
                return 10;
            }
        }

        private void Start()
        {
            _credits = Mathf.Max(0, startingCredits);
            _currentBetIndex = 0;

            if (ui != null)
            {
                ui.SpinClicked += HandleSpinClicked;
                ui.BetIncreaseClicked += HandleBetIncrease;
                ui.BetDecreaseClicked += HandleBetDecrease;
                ui.SoundToggled += HandleSoundToggled;

                ui.SetCredits(_credits);
                ui.SetCurrentBet(CurrentBet);
                ui.SetLastWin(0);
                ui.SetSpinResult(string.Empty, "GOOD LUCK!", false);
            }

            SetWinMessage(string.Empty);

            for (int i = 0; i < reels.Count; i++)
            {
                if (reels[i] != null)
                {
                    reels[i].InitializeRandom(symbols);
                }
            }
        }

        private void OnDestroy()
        {
            if (ui != null)
            {
                ui.SpinClicked -= HandleSpinClicked;
                ui.BetIncreaseClicked -= HandleBetIncrease;
                ui.BetDecreaseClicked -= HandleBetDecrease;
                ui.SoundToggled -= HandleSoundToggled;
            }
        }

        private void HandleSoundToggled(bool soundEnabled)
        {
            audioManager?.SetMuted(!soundEnabled);
        }

        private void HandleBetIncrease()
        {
            if (_isSpinning || config == null || config.AvailableBets == null) return;

            int nextIndex = _currentBetIndex + 1;
            if (nextIndex < config.AvailableBets.Count && config.AvailableBets[nextIndex] <= _credits)
            {
                _currentBetIndex = nextIndex;
                ui?.SetCurrentBet(CurrentBet);
            }
        }

        private void HandleBetDecrease()
        {
            if (_isSpinning) return;

            if (_currentBetIndex > 0)
            {
                _currentBetIndex--;
                ui?.SetCurrentBet(CurrentBet);
            }
        }

        private void HandleSpinClicked()
        {
            if (_isSpinning) return;
            if (symbols == null || symbols.Count == 0 || reels == null || reels.Count < 3)
            {
                Debug.LogWarning("[SlotMachineController] Missing symbols or reels.");
                return;
            }

            int bet = CurrentBet;
            if (_credits < bet)
            {
                SetWinMessage("INSUFFICIENT CREDITS!");
                ui?.SetSpinResult(string.Empty, "INSUFFICIENT CREDITS!", true);
                return;
            }

            _credits -= bet;
            ui?.SetCredits(_credits);
            ui?.SetLastWin(0);
            ui?.SetSpinResult(string.Empty, "REELS SPINNING...", false);
            SetWinMessage(string.Empty);

            StartCoroutine(SpinAllReelsRoutine(bet));
        }

        private IEnumerator SpinAllReelsRoutine(int bet)
        {
            _isSpinning = true;
            ui?.SetControlsInteractable(false);
            audioManager?.PlaySpinSound();

            float baseDuration = config != null ? config.SpinDuration : 1.5f;
            int completedReels = 0;

            for (int i = 0; i < reels.Count; i++)
            {
                if (reels[i] == null)
                {
                    completedReels++;
                    continue;
                }

                float duration = baseDuration + (i * reelStopDelay);
                StartCoroutine(reels[i].SpinRoutine(symbols, duration, spinTickInterval, () =>
                {
                    completedReels++;
                    audioManager?.PlayReelStopSound();
                }));
            }

            while (completedReels < reels.Count)
            {
                yield return null;
            }

            audioManager?.StopSpinSound();
            EvaluateMiddlePayline(bet);

            // Clamp bet index if credits dropped below current bet
            while (_currentBetIndex > 0 && CurrentBet > _credits)
            {
                _currentBetIndex--;
                ui?.SetCurrentBet(CurrentBet);
            }

            _isSpinning = false;
            ui?.SetControlsInteractable(true);
        }

        private void EvaluateMiddlePayline(int bet)
        {
            SymbolData first = reels[0]?.MiddleSymbol;
            if (first == null) return;

            bool allMatch = true;
            for (int i = 1; i < reels.Count; i++)
            {
                SymbolData current = reels[i]?.MiddleSymbol;
                if (current == null || current.SymbolId != first.SymbolId)
                {
                    allMatch = false;
                    break;
                }
            }

            if (allMatch)
            {
                int winAmount = bet * first.PayoutMultiplier;
                int previousCredits = _credits;
                _credits += winAmount;
                ui?.AnimateCredits(previousCredits, _credits);
                ui?.SetLastWin(winAmount);
                ui?.PulseMiddlePayline();
                audioManager?.PlayWinSound();
                SetWinMessage($"YOU WIN {winAmount}!");
                ui?.SetSpinResult(BuildMiddleSymbolsSummary(), $"YOU WON {winAmount}!", true);
            }
            else
            {
                SetWinMessage(string.Empty);
                ui?.SetSpinResult(BuildMiddleSymbolsSummary(), "NO WIN — TRY AGAIN!", true);
            }
        }

        private string BuildMiddleSymbolsSummary()
        {
            string s0 = reels.Count > 0 && reels[0]?.MiddleSymbol != null ? reels[0].MiddleSymbol.DisplayName : "-";
            string s1 = reels.Count > 1 && reels[1]?.MiddleSymbol != null ? reels[1].MiddleSymbol.DisplayName : "-";
            string s2 = reels.Count > 2 && reels[2]?.MiddleSymbol != null ? reels[2].MiddleSymbol.DisplayName : "-";
            return $"{s0}  |  {s1}  |  {s2}";
        }

        private void SetWinMessage(string message)
        {
            if (winMessageText != null)
            {
                winMessageText.text = message;
            }
        }
    }
}

