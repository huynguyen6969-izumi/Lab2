using L01;
using Lab02;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab02
{
    public class StartScreenController : MonoBehaviour
    {
        [SerializeField] private Text _highScoreText;
        [SerializeField] private PopupAnimator _settingsPopup;
        [SerializeField] private Text _musicButtonLabel;
        [SerializeField] private Text _themeButtonLabel;
        [SerializeField] private string _loadingSceneName = "Loading";

        private void Start()
        {
            int best = PlayerPrefs.GetInt(GameManager3D.HighScoreKey, 0);
            if (_highScoreText != null) _highScoreText.text = $"High Score: {best}";

            if (SettingManager.Instance != null)
            {
                SettingManager.Instance.OnMusicChanged += RefreshMusicLabel;
                SettingManager.Instance.OnThemeChanged += RefreshThemeLabel;
                RefreshMusicLabel(SettingManager.Instance.IsMusicOn);
                RefreshThemeLabel(SettingManager.Instance.CurrentTheme);
            }
        }

        private void OnDestroy()
        {
            if (SettingManager.Instance != null)
            {
                SettingManager.Instance.OnMusicChanged -= RefreshMusicLabel;
                SettingManager.Instance.OnThemeChanged -= RefreshThemeLabel;
            }
        }

        public void OnPlayClicked() => SceneManager.LoadScene(_loadingSceneName);
        public void OnOpenSettings() => _settingsPopup.Open();
        public void OnCloseSettings() => _settingsPopup.Close();
        public void OnToggleMusic() => SettingManager.Instance?.ToggleMusic();
        public void OnCycleTheme() => SettingManager.Instance?.CycleTheme();

        private void RefreshMusicLabel(bool isOn)
        {
            if (_musicButtonLabel != null) _musicButtonLabel.text = isOn ? "Music: ON" : "Music: OFF";
        }

        private void RefreshThemeLabel(ThemePalette t)
        {
            if (_themeButtonLabel != null) _themeButtonLabel.text = $"Theme: {t.Name}";
        }
    }
}
