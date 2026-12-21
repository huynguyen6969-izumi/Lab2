using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class ScreenManager : MonoBehaviour
    {
        [SerializeField] private List<Image> _backgrounds = new List<Image>();
        [SerializeField] private List<Image> _panels = new List<Image>();
        [SerializeField] private List<Image> _accents = new List<Image>();
        [SerializeField] private List<Text> _texts = new List<Text>();
        [SerializeField] private float _duration = 0.2f;

        private void OnEnable()
        {
            if (SettingManager.Instance != null)
            {
                SettingManager.Instance.OnThemeChanged += Apply;
                Apply(SettingManager.Instance.CurrentTheme);
            }
        }

        private void OnDisable()
        {
            if (SettingManager.Instance != null)
                SettingManager.Instance.OnThemeChanged -= Apply;
        }

        private void Apply(ThemePalette t)
        {
            foreach (var img in _backgrounds) if (img != null) img.DOColor(t.Background, _duration).SetUpdate(true);
            foreach (var img in _panels) if (img != null) img.DOColor(t.Panel, _duration).SetUpdate(true);
            foreach (var img in _accents) if (img != null) img.DOColor(t.Accent, _duration).SetUpdate(true);
            foreach (var txt in _texts) if (txt != null) txt.DOColor(t.Text, _duration).SetUpdate(true);
        }
    }
}
