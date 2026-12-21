using UnityEngine;

namespace L01
{
    public class Asteroid3D : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private int _maxHealth = 2;
        [SerializeField] private int _scoreValue = 100;
        [Header("Combat")]
        [SerializeField] private int _contactDamage = 1;

        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private Vector3 _moveDirection = new Vector3(0f, 0f, -1f);
        [SerializeField] private float _spinSpeed = 60f;
        [SerializeField] private float _viewportMargin = 0.15f;

        private int _currentHealth;
        private Camera _cam;

        public int ScoreValue => _scoreValue;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        private void Start()
        {
            _cam = Camera.main;
            if (_moveDirection.sqrMagnitude > 0.0001f)
            {
                _moveDirection.Normalize();
            }
        }

        private void Update()
        {
            transform.position += _moveDirection * (_moveSpeed * Time.deltaTime);
            transform.Rotate(Vector3.up * (_spinSpeed * Time.deltaTime), Space.Self);

            CheckOutOfScreen();
        }
        private void OnTriggerEnter(Collider other)
        {
            if (AudioManager3D.Instance != null)
            {
                AudioManager3D.Instance.PlayHit();
            }
            if (other.CompareTag("Player"))
            {
                if (other.TryGetComponent(out PlayerHealth3D playerHealth))
                {
                    playerHealth.TakeDamage(_contactDamage);
                }
                Destroy(gameObject);
            }
        }
        public void TakeDamage(int damage)
        {
            if (AudioManager3D.Instance != null)
            {
                AudioManager3D.Instance.PlayHit();
            }
            _currentHealth -= damage;
            if (_currentHealth <= 0)
            {
                if (GameManager3D.Instance != null)
                {
                    GameManager3D.Instance.AddScore(_scoreValue);
                }
                else
                {
                    Debug.LogWarning("[Asteroid3D] Missing GameManager3D.Instance in scene; score not added.");
                }
                Destroy(gameObject);
            }
        }

        private void CheckOutOfScreen()
        {
            if (_cam == null) return;

            Vector3 vp = _cam.WorldToViewportPoint(transform.position);
            bool outOfView =
                vp.z < 0f ||
                vp.x < -_viewportMargin || vp.x > 1f + _viewportMargin ||
                vp.y < -_viewportMargin || vp.y > 1f + _viewportMargin;

            if (outOfView)
            {
                Destroy(gameObject);
            }
        }
    }
}
