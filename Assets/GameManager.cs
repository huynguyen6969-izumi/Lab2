using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace L01
{
    public class GameManager3D : MonoBehaviour
    {
        public const string HighScoreKey = "L01_HIGH_SCORE";

        public static GameManager3D Instance { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action<int, int> OnLivesChanged;   // (current, max)
        public event Action<int, bool> OnGameOver;        // (finalScore, isNewRecord)
        public event Action<bool> OnPauseChanged;

        [Header("Gameplay References")]
        [SerializeField] private WaveSpawner _spawner;

        [Header("Legacy Lab01 UI (Optional)")]
        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _livesText;
        [SerializeField] private GameObject _gameOverPanel;

        private int _score;
        private int _lives;
        private int _maxLives = 3;
        private bool _isGameOver;
        private bool _isPaused;

        public int Score => _score;
        public int Lives => _lives;
        public int MaxLives => _maxLives;
        public int HighScore { get; private set; }
        public bool IsGameOver => _isGameOver;
        public bool IsPaused => _isPaused;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(false);
        }

        private void Update()
        {
            if (_isGameOver && !_isPaused)
            {
                var kb = Keyboard.current;
                if (kb != null && kb.rKey.wasPressedThisFrame)
                {
                    RestartGame();
                }
            }
        }

        public void InitializeStats(int startLives)
        {
            Time.timeScale = 1f;
            _isPaused = false;
            _isGameOver = false;

            _score = 0;
            _maxLives = Mathf.Max(1, startLives);
            _lives = _maxLives;

            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(false);

            RefreshLegacyUI();
            OnScoreChanged?.Invoke(_score);
            OnLivesChanged?.Invoke(_lives, _maxLives);
        }

        public void AddScore(int points)
        {
            if (_isGameOver || points <= 0) return;

            _score += points;
            RefreshLegacyUI();
            OnScoreChanged?.Invoke(_score);
        }

        public void SetLives(int currentLives)
        {
            _lives = Mathf.Clamp(currentLives, 0, _maxLives);
            RefreshLegacyUI();
            OnLivesChanged?.Invoke(_lives, _maxLives);
        }

        public void SetPaused(bool paused)
        {
            if (_isGameOver) return;

            _isPaused = paused;
            Time.timeScale = _isPaused ? 0f : 1f;
            OnPauseChanged?.Invoke(_isPaused);
        }

        public void TriggerGameOver()
        {
            if (_isGameOver) return;

            _isGameOver = true;
            _isPaused = false;
            Time.timeScale = 0f;

            if (_spawner != null)
                _spawner.StopSpawning();

            bool isNewRecord = _score > HighScore;
            if (isNewRecord)
            {
                HighScore = _score;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
                PlayerPrefs.Save();
            }

            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(true);

            if (AudioManager3D.Instance != null)
                AudioManager3D.Instance.PlayGameOver();

            OnGameOver?.Invoke(_score, isNewRecord);
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            _isPaused = false;
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex);
        }

        public void LoadHomeScene(string startSceneName = "Start")
        {
            Time.timeScale = 1f;
            _isPaused = false;
            SceneManager.LoadScene(startSceneName);
        }

        private void RefreshLegacyUI()
        {
            if (_scoreText != null) _scoreText.text = $"Score: {_score}";
            if (_livesText != null) _livesText.text = $"Lives: {_lives}";
        }
    }
}