using UnityEngine;

namespace L01
{
    public class EnemyBullet3D : MonoBehaviour
    {
        [SerializeField] private float _speed = 12f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _viewportMargin = 0.05f;

        private Vector3 _direction = new Vector3(0f, 0f, -1f);
        private Camera _cam;

        public int Damage => _damage;

        public void SetDirection(Vector3 dir)
        {
            if (dir.sqrMagnitude > 0.0001f)
            {
                _direction = dir.normalized;
                transform.rotation = Quaternion.LookRotation(_direction, Vector3.up);
            }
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
                    playerHealth.TakeDamage(_damage);
                }
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            _cam = Camera.main;
        }

        private void Update()
        {
            transform.position += _direction * (_speed * Time.deltaTime);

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