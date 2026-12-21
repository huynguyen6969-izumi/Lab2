using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lab02
{
    [Serializable]
    public struct ThemePalette
    {
        public string Name;
        public Color Background;
        public Color Panel;
        public Color Accent;
        public Color Text;
    }

    public class SettingManager : MonoBehaviour
    {
        private const string ThemeKey = "LAB02_THEME_IDX";
        private const string MusicKey = "LAB02_MUSIC_ON";

        public static SettingManager Instance { get; private set; }

        public event Action<ThemePalette> OnThemeChanged;
        public event Action<bool> OnMusicChanged;

        [SerializeField] private List<ThemePalette> _themes = new List<ThemePalette>();
        [SerializeField] private AudioSource _musicSource;

        public int ThemeIndex { get; private set; }
        public bool IsMusicOn { get; private set; } = true;
        public ThemePalette CurrentTheme => _themes.Count > 0 ? _themes[ThemeIndex] : default;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(transform.root.gameObject);

            int maxIdx = Mathf.Max(0, _themes.Count - 1);
            ThemeIndex = Mathf.Clamp(PlayerPrefs.GetInt(ThemeKey, 0), 0, maxIdx);
            IsMusicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;

            ApplyMusic();
            OnThemeChanged?.Invoke(CurrentTheme);
            OnMusicChanged?.Invoke(IsMusicOn);
        }

        public void CycleTheme()
        {
            if (_themes.Count == 0) return;
            SetTheme((ThemeIndex + 1) % _themes.Count);
        }

        public void SetTheme(int index)
        {
            if (_themes.Count == 0) return;
            ThemeIndex = (index + _themes.Count) % _themes.Count;
            PlayerPrefs.SetInt(ThemeKey, ThemeIndex);
            PlayerPrefs.Save();
            OnThemeChanged?.Invoke(CurrentTheme);
        }

        public void ToggleMusic()
        {
            IsMusicOn = !IsMusicOn;
            PlayerPrefs.SetInt(MusicKey, IsMusicOn ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMusic();
            OnMusicChanged?.Invoke(IsMusicOn);
        }

        private void ApplyMusic()
        {
            if (_musicSource == null) return;

            _musicSource.loop = true;
            _musicSource.playOnAwake = false;
            _musicSource.mute = !IsMusicOn;
            _musicSource.volume = IsMusicOn ? Mathf.Max(_musicSource.volume, 0.8f) : 0f;

            if (IsMusicOn && _musicSource.clip != null && !_musicSource.isPlaying)
            {
                _musicSource.Play();
            }
        }
    }
}
