using DG.Tweening;
using L01;
using Lab02;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class GameHudController : MonoBehaviour
    {
        [Header("HUD")]
        [SerializeField] private Image _hpFillBar;
        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _timerText;

        [Header("Pause Popup")]
        [SerializeField] private PopupAnimator _pausePopup;

        [Header("Result Popup")]
        [SerializeField] private PopupAnimator _resultPopup;
        [SerializeField] private Text _resultScoreText;
        [SerializeField] private Text _resultHighScoreText;
        [SerializeField] private GameObject _newRecordBadge;

        [Header("Navigation")]
        [SerializeField] private string _startSceneName = "Start";

        private float _elapsedPlayTime;

        private void OnEnable()
        {
            if (GameManager3D.Instance == null) return;
            GameManager3D.Instance.OnScoreChanged += HandleScoreChanged;
            GameManager3D.Instance.OnLivesChanged += HandleLivesChanged;
            GameManager3D.Instance.OnGameOver += HandleGameOver;

            HandleScoreChanged(GameManager3D.Instance.Score);
            HandleLivesChanged(GameManager3D.Instance.Lives, GameManager3D.Instance.MaxLives);
        }

        private void OnDisable()
        {
            if (GameManager3D.Instance == null) return;
            GameManager3D.Instance.OnScoreChanged -= HandleScoreChanged;
            GameManager3D.Instance.OnLivesChanged -= HandleLivesChanged;
            GameManager3D.Instance.OnGameOver -= HandleGameOver;
        }

        private void Update()
        {
            var gm = GameManager3D.Instance;
            if (gm == null || gm.IsGameOver || gm.IsPaused) return;

            _elapsedPlayTime += Time.deltaTime;
            int sec = Mathf.FloorToInt(_elapsedPlayTime);
            if (_timerText != null)
                _timerText.text = $"{sec / 60:00}:{sec % 60:00}";
        }

        private void HandleScoreChanged(int score)
        {
            if (_scoreText == null) return;
            _scoreText.text = $"Score: {score}";
            _scoreText.rectTransform.DOKill();
            _scoreText.rectTransform.localScale = Vector3.one;
            _scoreText.rectTransform.DOPunchScale(Vector3.one * 0.22f, 0.25f, 6, 0.6f).SetUpdate(true);
        }

        private void HandleLivesChanged(int current, int max)
        {
            if (_hpFillBar != null && max > 0)
                _hpFillBar.fillAmount = Mathf.Clamp01((float)current / max);
        }

        private void HandleGameOver(int finalScore, bool isNewRecord)
        {
            if (_resultScoreText != null) _resultScoreText.text = $"Score: {finalScore}";
            if (_resultHighScoreText != null) _resultHighScoreText.text = $"Best: {GameManager3D.Instance.HighScore}";
            if (_newRecordBadge != null) _newRecordBadge.SetActive(isNewRecord);
            _resultPopup?.Open();
        }

        public void OnPauseClicked()
        {
            GameManager3D.Instance?.SetPaused(true);
            _pausePopup?.Open();
        }

        public void OnResumeClicked()
        {
            _pausePopup?.Close();
            GameManager3D.Instance?.SetPaused(false);
        }

        public void OnReplayClicked()
        {
            GameManager3D.Instance?.RestartGame();
        }

        public void OnHomeClicked()
        {
            GameManager3D.Instance?.LoadHomeScene(_startSceneName);
        }
    }
}