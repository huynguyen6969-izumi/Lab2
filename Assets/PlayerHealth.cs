using UnityEngine;

namespace L01
{
    public class PlayerHealth3D : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 5;
        [SerializeField] private float _invulnerableDuration = 0.6f;

        [Header("Explosion (Optional)")]
        [SerializeField] private GameObject _explosionPrefab;

        private int _currentHealth;
        private float _invulnerableTimer;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        private void Start()
        {
            if (GameManager3D.Instance != null)
            {
                GameManager3D.Instance.InitializeStats(_currentHealth);
            }
        }

        private void Update()
        {
            if (_invulnerableTimer > 0f)
            {
                _invulnerableTimer -= Time.deltaTime;
            }
        }

        public void TakeDamage(int damage)
        {
            if (_invulnerableTimer > 0f || _currentHealth <= 0) return;

            _currentHealth = Mathf.Max(0, _currentHealth - damage);
            _invulnerableTimer = _invulnerableDuration;

            if (GameManager3D.Instance != null)
            {
                GameManager3D.Instance.SetLives(_currentHealth);
            }

            if (_currentHealth <= 0)
            {
                ExplodeAndGameOver();
            }
        }

        private void ExplodeAndGameOver()
        {
            if (_explosionPrefab != null)
            {
                Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            }

            if (GameManager3D.Instance != null)
            {
                GameManager3D.Instance.TriggerGameOver();
            }

            gameObject.SetActive(false);
        }
    }
}
