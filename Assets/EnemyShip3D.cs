using UnityEngine;

namespace L01
{
    public class EnemyShip3D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 4f;
        [SerializeField] private Vector3 _moveDirection = new Vector3(0f, 0f, -1f);
        [SerializeField] private float _viewportMargin = 0.15f;

        [Header("Shooting")]
        [SerializeField] private GameObject _enemyBulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireInterval = 1.5f;
        [Header("Combat")]
        [SerializeField] private int _contactDamage = 1;

        [Header("Stats")]
        [SerializeField] private int _health = 3;
        [SerializeField] private int _scoreValue = 150;

        private Transform _player;
        private Camera _cam;
        private float _fireTimer;

        public int ScoreValue => _scoreValue;

        private void Start()
        {
            _cam = Camera.main;
            if (_moveDirection.sqrMagnitude > 0.0001f)
            {
                _moveDirection.Normalize();
            }

            // Tìm object người chơi theo Tag "Player"
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                _player = playerObj.transform;
            }
        }

        private void Update()
        {
            transform.position += _moveDirection * (_moveSpeed * Time.deltaTime);

            HandleShooting();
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

        private void HandleShooting()
        {
            if (AudioManager3D.Instance != null)
            {
                AudioManager3D.Instance.PlayShoot();
            }
            if (_enemyBulletPrefab == null || _muzzle == null || _player == null) return;

            _fireTimer += Time.deltaTime;
            if (_fireTimer >= _fireInterval)
            {
                _fireTimer = 0f;

                Vector3 aimDir = _player.position - _muzzle.position;
                aimDir.y = 0f;

                if (aimDir.sqrMagnitude > 0.0001f)
                {
                    GameObject bulletObj = Instantiate(_enemyBulletPrefab, _muzzle.position, Quaternion.identity);
                    EnemyBullet3D enemyBullet = bulletObj.GetComponent<EnemyBullet3D>();
                    if (enemyBullet != null)
                    {
                        enemyBullet.SetDirection(aimDir);
                    }
                }
            }
        }

        public void TakeDamage(int damage)
        {
            if (AudioManager3D.Instance != null)
            {
                AudioManager3D.Instance.PlayHit();
            }
            Debug.Log($"[TakeDamage] dmg={damage}, hpBefore={_health}");
            _health -= damage;
            if (_health <= 0)
            {
                if (GameManager3D.Instance != null)
                {
                    GameManager3D.Instance.AddScore(_scoreValue);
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
