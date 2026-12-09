using System;
using System.Collections;
using UnityEngine;
using ARMedicalAnatomy.Data;

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
using System.Diagnostics;
#endif

namespace ARMedicalAnatomy.Audio
{
    public class VoiceNarrationManager : MonoBehaviour
    {
        public static VoiceNarrationManager Instance { get; private set; }

        public event Action<bool, string> OnNarrationStateChanged;

        private AudioSource _audioSource;
        private bool _isSpeaking;
        private float _speechRate = 1.0f;
        private Coroutine _simulatedNarrationRoutine;
        private string _activeScript = string.Empty;

#if UNITY_ANDROID && !UNITY_EDITOR
        private AndroidJavaObject _ttsEngine;
        private bool _ttsInitialized;
#endif

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        private Process _windowsSpeechProcess;
#endif

        public bool IsSpeaking => _isSpeaking;
        public float SpeechRate => _speechRate;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;

            InitializePlatformTTS();
        }

        private void InitializePlatformTTS()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    _ttsEngine = new AndroidJavaObject("android.speech.tts.TextToSpeech", activity, new TTSInitListener(this));
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning($"Android TTS initialization failed: {ex.Message}");
            }
#endif
        }

        public void SetSpeechRate(float rate)
        {
            _speechRate = Mathf.Clamp(rate, 0.7f, 1.5f);
#if UNITY_ANDROID && !UNITY_EDITOR
            if (_ttsEngine != null && _ttsInitialized)
            {
                _ttsEngine.Call<int>("setSpeechRate", _speechRate);
            }
#endif
        }

        public void SpeakOrgan(OrganRuntimeInfo organ)
        {
            if (organ == null)
            {
                return;
            }

            StopSpeaking();

            if (organ.preRecordedVoiceClip != null)
            {
                _activeScript = organ.voiceExplanationScript;
                _audioSource.clip = organ.preRecordedVoiceClip;
                _audioSource.pitch = _speechRate;
                _audioSource.Play();
                _isSpeaking = true;
                OnNarrationStateChanged?.Invoke(true, _activeScript);
                _simulatedNarrationRoutine = StartCoroutine(WaitForAudioClipEnd(organ.preRecordedVoiceClip.length));
                return;
            }

            SpeakText(organ.voiceExplanationScript);
        }

        public void SpeakText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            StopSpeaking();
            _activeScript = text;
            _isSpeaking = true;
            OnNarrationStateChanged?.Invoke(true, text);

#if UNITY_ANDROID && !UNITY_EDITOR
            if (_ttsEngine != null && _ttsInitialized)
            {
                _ttsEngine.Call<int>("setSpeechRate", _speechRate);
                _ttsEngine.Call<int>("speak", text, 0, null, "anatomy_voice_utterance");
                float estimatedDuration = Mathf.Clamp(text.Length / (14f * _speechRate), 3f, 35f);
                _simulatedNarrationRoutine = StartCoroutine(WaitForEstimatedSpeechEnd(estimatedDuration));
                return;
            }
#endif

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            TrySpeakOnWindows(text);
#endif
            float fallbackSeconds = Mathf.Clamp(text.Length / (14.5f * _speechRate), 3.5f, 30f);
            _simulatedNarrationRoutine = StartCoroutine(WaitForEstimatedSpeechEnd(fallbackSeconds));
        }

        public void StopSpeaking()
        {
            if (_simulatedNarrationRoutine != null)
            {
                StopCoroutine(_simulatedNarrationRoutine);
                _simulatedNarrationRoutine = null;
            }

            if (_audioSource != null && _audioSource.isPlaying)
            {
                _audioSource.Stop();
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            if (_ttsEngine != null && _ttsInitialized)
            {
                _ttsEngine.Call<int>("stop");
            }
#endif

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            KillWindowsSpeechProcess();
#endif

            if (_isSpeaking)
            {
                _isSpeaking = false;
                OnNarrationStateChanged?.Invoke(false, string.Empty);
            }
        }

        private IEnumerator WaitForAudioClipEnd(float duration)
        {
            yield return new WaitForSeconds(duration / Mathf.Max(_speechRate, 0.5f));
            _isSpeaking = false;
            OnNarrationStateChanged?.Invoke(false, string.Empty);
        }

        private IEnumerator WaitForEstimatedSpeechEnd(float duration)
        {
            yield return new WaitForSeconds(duration);
            _isSpeaking = false;
            OnNarrationStateChanged?.Invoke(false, string.Empty);
        }

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        private void TrySpeakOnWindows(string text)
        {
            try
            {
                KillWindowsSpeechProcess();
                string sanitized = text.Replace("'", "''").Replace("\r", " ").Replace("\n", " ");
                int rateInt = Mathf.RoundToInt((_speechRate - 1.0f) * 5f);
                string psScript = $"Add-Type -AssemblyName System.Speech; $s = New-Object System.Speech.Synthesis.SpeechSynthesizer; $s.Rate = {rateInt}; $s.Speak('{sanitized}');";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -NonInteractive -WindowStyle Hidden -Command \"{psScript}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                _windowsSpeechProcess = Process.Start(psi);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.Log($"Windows SAPI preview unavailable: {ex.Message}");
            }
        }

        private void KillWindowsSpeechProcess()
        {
            try
            {
                if (_windowsSpeechProcess != null && !_windowsSpeechProcess.HasExited)
                {
                    _windowsSpeechProcess.Kill();
                    _windowsSpeechProcess.Dispose();
                }
            }
            catch
            {
                // Ignore cleanup exceptions
            }
            _windowsSpeechProcess = null;
        }
#endif

        private void OnDestroy()
        {
            StopSpeaking();
#if UNITY_ANDROID && !UNITY_EDITOR
            if (_ttsEngine != null)
            {
                _ttsEngine.Call("shutdown");
                _ttsEngine.Dispose();
                _ttsEngine = null;
            }
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private class TTSInitListener : AndroidJavaProxy
        {
            private readonly VoiceNarrationManager _owner;

            public TTSInitListener(VoiceNarrationManager owner)
                : base("android.speech.tts.TextToSpeech$OnInitListener")
            {
                _owner = owner;
            }

            public void onInit(int status)
            {
                if (status == 0)
                {
                    _owner._ttsInitialized = true;
                    using (AndroidJavaClass localeClass = new AndroidJavaClass("java.util.Locale"))
                    {
                        AndroidJavaObject usLocale = localeClass.GetStatic<AndroidJavaObject>("US");
                        _owner._ttsEngine.Call<int>("setLanguage", usLocale);
                    }
                }
            }
        }
#endif
    }
}
