using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine.UI
{
    /// <summary>
    /// Manages references and display updates for the Slot Machine HUD and reels.
    /// Keeps UI presentation decoupled from gameplay logic.
    /// </summary>
    public class SlotMachineUI : MonoBehaviour
    {
        [Header("Reels")]
        [Tooltip("Ordered list of reel views from left to right.")]
        [SerializeField] private List<ReelView> reels = new List<ReelView>();

        [Header("Controls")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button betIncreaseButton;
        [SerializeField] private Button betDecreaseButton;
        [SerializeField] private Button soundToggleButton;
        [SerializeField] private TMP_Text soundToggleLabel;

        [Header("Payline")]
        [SerializeField] private Image middlePaylineImage;

        [Header("HUD Displays")]
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private TMP_Text currentBetText;
        [SerializeField] private TMP_Text lastWinText;

        [Header("Spin Result Panel")]
        [SerializeField] private TMP_Text spinResultSymbolsText;
        [SerializeField] private TMP_Text spinResultMessageText;
        [SerializeField] private CanvasGroup spinResultCanvasGroup;

        private Coroutine _resultAnimCoroutine;
        private Coroutine _creditsAnimCoroutine;
        private Coroutine _paylinePulseCoroutine;
        private Coroutine _spinPulseCoroutine;
        private bool _soundEnabled = true;

        public IReadOnlyList<ReelView> Reels => reels;

        public event Action SpinClicked;
        public event Action BetIncreaseClicked;
        public event Action BetDecreaseClicked;
        public event Action<bool> SoundToggled;

        private void Awake()
        {
            if (spinButton != null)
            {
                spinButton.onClick.AddListener(() => SpinClicked?.Invoke());
            }

            if (betIncreaseButton != null)
            {
                betIncreaseButton.onClick.AddListener(() => BetIncreaseClicked?.Invoke());
            }

            if (betDecreaseButton != null)
            {
                betDecreaseButton.onClick.AddListener(() => BetDecreaseClicked?.Invoke());
            }

            if (soundToggleButton != null)
            {
                soundToggleButton.onClick.AddListener(ToggleSound);
                UpdateSoundLabel();
            }
        }

        private void OnEnable()
        {
            StartSpinIdlePulse();
        }

        private void OnDisable()
        {
            if (_spinPulseCoroutine != null)
            {
                StopCoroutine(_spinPulseCoroutine);
                _spinPulseCoroutine = null;
            }
        }

        private void OnDestroy()
        {
            if (spinButton != null)
            {
                spinButton.onClick.RemoveAllListeners();
            }

            if (betIncreaseButton != null)
            {
                betIncreaseButton.onClick.RemoveAllListeners();
            }

            if (betDecreaseButton != null)
            {
                betDecreaseButton.onClick.RemoveAllListeners();
            }

            if (soundToggleButton != null)
            {
                soundToggleButton.onClick.RemoveAllListeners();
            }
        }

        public void SetCredits(int credits)
        {
            if (creditsText != null)
            {
                creditsText.text = $"CREDITS: {credits}";
            }
        }

        public void AnimateCredits(int fromCredits, int toCredits)
        {
            if (creditsText == null) return;
            if (!gameObject.activeInHierarchy)
            {
                SetCredits(toCredits);
                return;
            }

            if (_creditsAnimCoroutine != null)
            {
                StopCoroutine(_creditsAnimCoroutine);
            }
            _creditsAnimCoroutine = StartCoroutine(AnimateCreditsRoutine(fromCredits, toCredits));
        }

        private System.Collections.IEnumerator AnimateCreditsRoutine(int fromCredits, int toCredits)
        {
            float duration = 0.45f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                int value = Mathf.RoundToInt(Mathf.Lerp(fromCredits, toCredits, t));
                creditsText.text = $"CREDITS: {value}";
                yield return null;
            }
            creditsText.text = $"CREDITS: {toCredits}";
            _creditsAnimCoroutine = null;
        }

        public void PulseMiddlePayline()
        {
            if (middlePaylineImage == null || !gameObject.activeInHierarchy) return;
            if (_paylinePulseCoroutine != null)
            {
                StopCoroutine(_paylinePulseCoroutine);
            }
            _paylinePulseCoroutine = StartCoroutine(PulsePaylineRoutine());
        }

        private System.Collections.IEnumerator PulsePaylineRoutine()
        {
            Color baseColor = new Color(1f, 0.85f, 0.35f, 0.32f);
            Color glowColor = new Color(1f, 0.92f, 0.45f, 0.75f);
            float duration = 0.7f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float pulse = Mathf.PingPong(elapsed * 4f, 1f);
                middlePaylineImage.color = Color.Lerp(baseColor, glowColor, pulse);
                yield return null;
            }

            middlePaylineImage.color = baseColor;
            _paylinePulseCoroutine = null;
        }

        private void ToggleSound()
        {
            _soundEnabled = !_soundEnabled;
            AudioListener.volume = _soundEnabled ? 1f : 0f;
            UpdateSoundLabel();
            SoundToggled?.Invoke(_soundEnabled);
        }

        private void UpdateSoundLabel()
        {
            if (soundToggleLabel != null)
            {
                soundToggleLabel.text = _soundEnabled ? "SOUND: ON" : "SOUND: OFF";
            }
        }

        private void StartSpinIdlePulse()
        {
            if (spinButton == null || !gameObject.activeInHierarchy) return;
            if (_spinPulseCoroutine != null)
            {
                StopCoroutine(_spinPulseCoroutine);
            }
            _spinPulseCoroutine = StartCoroutine(SpinIdlePulseRoutine());
        }

        private System.Collections.IEnumerator SpinIdlePulseRoutine()
        {
            Transform target = spinButton.transform;
            while (true)
            {
                if (spinButton.interactable)
                {
                    float s = 1f + 0.035f * (0.5f + 0.5f * Mathf.Sin(Time.time * 3f));
                    target.localScale = new Vector3(s, s, 1f);
                }
                else
                {
                    target.localScale = Vector3.one;
                }
                yield return null;
            }
        }

        public void SetCurrentBet(int bet)
        {
            if (currentBetText != null)
            {
                currentBetText.text = $"BET: {bet}";
            }
        }

        public void SetLastWin(int win)
        {
            if (lastWinText != null)
            {
                lastWinText.text = $"LAST WIN: {win}";
            }
        }

        public void SetSpinResult(string symbolsSummary, string message, bool animate = false)
        {
            if (spinResultSymbolsText != null)
            {
                spinResultSymbolsText.text = symbolsSummary;
            }

            if (spinResultMessageText != null)
            {
                spinResultMessageText.text = message;
            }

            if (animate && gameObject.activeInHierarchy && spinResultCanvasGroup != null)
            {
                if (_resultAnimCoroutine != null)
                {
                    StopCoroutine(_resultAnimCoroutine);
                }
                _resultAnimCoroutine = StartCoroutine(AnimateResultRoutine());
            }
        }

        private System.Collections.IEnumerator AnimateResultRoutine()
        {
            float duration = 0.2f;
            float elapsed = 0f;
            Transform target = spinResultCanvasGroup.transform;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                spinResultCanvasGroup.alpha = Mathf.Lerp(0.4f, 1f, t);
                float scale = Mathf.Lerp(0.95f, 1f, t);
                target.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            spinResultCanvasGroup.alpha = 1f;
            target.localScale = Vector3.one;
            _resultAnimCoroutine = null;
        }

        public void SetControlsInteractable(bool interactable)
        {
            if (spinButton != null)
            {
                spinButton.interactable = interactable;
            }

            if (betIncreaseButton != null)
            {
                betIncreaseButton.interactable = interactable;
            }

            if (betDecreaseButton != null)
            {
                betDecreaseButton.interactable = interactable;
            }
        }
    }
}

