using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BojongsoangStory
{
    public class VNAudioManager : MonoBehaviour
    {
        private AudioSource bgmA;
        private AudioSource bgmB;
        private AudioSource sfxSource;
        private bool usingA = true;
        private string currentBgmKey = "";
        private Coroutine fadeRoutine;

        private float bgmVolume = 0.65f;
        private float sfxVolume = 0.85f;

        private readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();

        private static readonly Dictionary<string, string> BgmPaths = new Dictionary<string, string>
        {
            { "main_menu",        "Audio/BGM/bgm_mainMenu" },
            { "daily",            "Audio/BGM/bgm_morning" },
            { "campus",           "Audio/BGM/campus_working" },
            { "casual",           "Audio/BGM/casual_friendship" },
            { "romance",          "Audio/BGM/bgm_dating1" },
            { "dating2",          "Audio/BGM/bgm_dating2" },
            { "chapter_complete", "Audio/BGM/bgm_chapterComplete" },
            { "night",            "Audio/BGM/night_melancholic" },
            { "horror",           "Audio/BGM/horror_suspense" },
            { "drama",            "Audio/BGM/drama_emotional" },
            { "ending_good",      "Audio/BGM/ending_hopeful" },
            { "ending_warm",      "Audio/BGM/romance_date" },
            { "ending_bad",       "Audio/BGM/ending_sad" }
        };

        private static readonly Dictionary<string, string> SfxPaths = new Dictionary<string, string>
        {
            { "click",     "Audio/SFX/ui_click" },
            { "notif",     "Audio/SFX/sfx_notif" },
            { "typing",    "Audio/SFX/keyboard_typing" },
            { "footstep",  "Audio/SFX/footsteps" },
            { "door",      "Audio/SFX/door_open" },
            { "cash",      "Audio/SFX/cash_gain" },
            { "heartbeat", "Audio/SFX/heartbeat" },
            { "stinger",   "Audio/SFX/horror_stinger" },
            { "laugh",     "Audio/SFX/horror_laugh" },
            { "karaoke",   "Audio/SFX/karaoke_chord" }
        };

        public void Initialize(GameSettingsData settings)
        {
            bgmA = CreateSource("BGM_A", true);
            bgmB = CreateSource("BGM_B", true);
            sfxSource = CreateSource("SFX", false);

            ApplySettings(settings);
        }

        private AudioSource CreateSource(string childName, bool loop)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            AudioSource src = go.AddComponent<AudioSource>();
            src.loop = loop;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            return src;
        }

        public void ApplySettings(GameSettingsData settings)
        {
            if (settings == null) return;
            bgmVolume = Mathf.Clamp01(settings.bgmVolume);
            sfxVolume = Mathf.Clamp01(settings.sfxVolume);

            AudioSource active = usingA ? bgmA : bgmB;
            if (active != null && active.isPlaying && fadeRoutine == null)
            {
                active.volume = bgmVolume;
            }
            if (sfxSource != null)
            {
                sfxSource.volume = sfxVolume;
            }
        }

        public void PlayBgm(string key, float fadeDuration = 1.0f)
        {
            if (string.IsNullOrEmpty(key) || key == currentBgmKey) return;
            if (!BgmPaths.TryGetValue(key, out string path)) return;

            AudioClip clip = LoadClip(path);
            if (clip == null) return;

            currentBgmKey = key;
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(CrossfadeBgm(clip, Mathf.Max(0.1f, fadeDuration)));
        }

        public void StopBgm(float fadeDuration = 0.8f)
        {
            currentBgmKey = "";
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(FadeOutAllBgm(Mathf.Max(0.1f, fadeDuration)));
        }

        public void PlaySfx(string key, float volumeScale = 1f)
        {
            if (sfxSource == null || string.IsNullOrEmpty(key)) return;
            if (!SfxPaths.TryGetValue(key, out string path)) return;

            AudioClip clip = LoadClip(path);
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * volumeScale));
            }
        }

        private AudioClip LoadClip(string path)
        {
            if (clipCache.TryGetValue(path, out AudioClip cached) && cached != null) return cached;
            AudioClip clip = Resources.Load<AudioClip>(path);
            if (clip != null) clipCache[path] = clip;
            return clip;
        }

        private IEnumerator CrossfadeBgm(AudioClip nextClip, float duration)
        {
            AudioSource from = usingA ? bgmA : bgmB;
            AudioSource to = usingA ? bgmB : bgmA;
            usingA = !usingA;

            to.clip = nextClip;
            to.volume = 0f;
            to.Play();

            float startFromVol = from.isPlaying ? from.volume : 0f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                to.volume = Mathf.Lerp(0f, bgmVolume, t);
                if (from.isPlaying) from.volume = Mathf.Lerp(startFromVol, 0f, t);
                yield return null;
            }

            to.volume = bgmVolume;
            if (from.isPlaying) from.Stop();
            fadeRoutine = null;
        }

        private IEnumerator FadeOutAllBgm(float duration)
        {
            float volA = bgmA.isPlaying ? bgmA.volume : 0f;
            float volB = bgmB.isPlaying ? bgmB.volume : 0f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                if (bgmA.isPlaying) bgmA.volume = Mathf.Lerp(volA, 0f, t);
                if (bgmB.isPlaying) bgmB.volume = Mathf.Lerp(volB, 0f, t);
                yield return null;
            }

            bgmA.Stop();
            bgmB.Stop();
            fadeRoutine = null;
        }
    }
}
