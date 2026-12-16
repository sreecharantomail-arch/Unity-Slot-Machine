using System.Collections;
using UnityEngine;

namespace SlotMachine.Audio
{
    /// <summary>
    /// Lightweight audio manager for slot machine spin loop, staggered reel stops, and win SFX.
    /// Safely handles missing AudioClips and avoids Update() loops.
    /// </summary>
    public class SlotMachineAudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource spinAudioSource;
        [SerializeField] private AudioSource sfxAudioSource;

        [Header("Audio Clips")]
        [Tooltip("Looping mechanical reel spin clip (e.g., Assets/Audio/Reel_Spin_Stop.wav).")]
        [SerializeField] private AudioClip spinLoopClip;

        [Tooltip("Short mechanical click played as each reel stops.")]
        [SerializeField] private AudioClip reelStopClip;

        [Tooltip("Celebration sound played on a winning combination.")]
        [SerializeField] private AudioClip winClip;

        [Header("Settings")]
        [SerializeField] private float spinFadeOutDuration = 0.15f;

        private Coroutine _fadeCoroutine;
        private bool _isMuted;

        public bool IsMuted => _isMuted;

        private void Awake()
        {
            if (spinAudioSource == null)
            {
                spinAudioSource = gameObject.AddComponent<AudioSource>();
            }
            spinAudioSource.enabled = true;
            spinAudioSource.playOnAwake = false;
            spinAudioSource.loop = true;
            spinAudioSource.mute = false;
            spinAudioSource.volume = 1f;
            spinAudioSource.spatialBlend = 0f;

            if (sfxAudioSource == null)
            {
                sfxAudioSource = gameObject.AddComponent<AudioSource>();
            }
            sfxAudioSource.enabled = true;
            sfxAudioSource.playOnAwake = false;
            sfxAudioSource.loop = false;
            sfxAudioSource.mute = false;
            sfxAudioSource.volume = 1f;
            sfxAudioSource.spatialBlend = 0f;

            Debug.Log($"[SlotMachineAudioManager] Initialized. spinLoopClip={(spinLoopClip != null ? spinLoopClip.name : "NULL")}, spinAudioSource={(spinAudioSource != null)}, sfxAudioSource={(sfxAudioSource != null)}, AudioListener.volume={AudioListener.volume}");
        }

        public void PlaySpinSound()
        {
            if (_isMuted || spinLoopClip == null || spinAudioSource == null)
            {
                Debug.LogWarning($"[SlotMachineAudioManager] PlaySpinSound skipped: muted={_isMuted}, spinLoopClip={(spinLoopClip != null)}, spinAudioSource={(spinAudioSource != null)}");
                return;
            }

            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
                _fadeCoroutine = null;
            }

            spinAudioSource.clip = spinLoopClip;
            spinAudioSource.volume = 1f;
            if (!spinAudioSource.isPlaying)
            {
                spinAudioSource.Play();
                Debug.Log($"[SlotMachineAudioManager] Spin audio started: {spinLoopClip.name}");
            }
        }

        public void PlayReelStopSound()
        {
            if (_isMuted || reelStopClip == null || sfxAudioSource == null) return;
            sfxAudioSource.PlayOneShot(reelStopClip);
        }

        public void StopSpinSound()
        {
            if (spinAudioSource == null || !spinAudioSource.isPlaying) return;

            if (!gameObject.activeInHierarchy || spinFadeOutDuration <= 0f)
            {
                spinAudioSource.Stop();
                return;
            }

            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
            }
            _fadeCoroutine = StartCoroutine(FadeOutSpinRoutine());
        }

        public void PlayWinSound()
        {
            if (_isMuted || winClip == null || sfxAudioSource == null) return;
            sfxAudioSource.PlayOneShot(winClip);
        }

        public void SetMuted(bool muted)
        {
            _isMuted = muted;
            AudioListener.volume = _isMuted ? 0f : 1f;
            Debug.Log($"[SlotMachineAudioManager] Audio muted={_isMuted}, AudioListener.volume={AudioListener.volume}");

            if (_isMuted && spinAudioSource != null && spinAudioSource.isPlaying)
            {
                spinAudioSource.Stop();
            }
        }

        private IEnumerator FadeOutSpinRoutine()
        {
            float startVolume = spinAudioSource.volume;
            float elapsed = 0f;

            while (elapsed < spinFadeOutDuration)
            {
                elapsed += Time.deltaTime;
                spinAudioSource.volume = Mathf.Lerp(startVolume, 0f, Mathf.Clamp01(elapsed / spinFadeOutDuration));
                yield return null;
            }

            spinAudioSource.Stop();
            spinAudioSource.volume = 1f;
            _fadeCoroutine = null;
            Debug.Log("[SlotMachineAudioManager] Spin audio stopped.");
        }
    }
}

