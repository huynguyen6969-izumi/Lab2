using UnityEngine;

namespace L01
{
    public class Bullet3D : MonoBehaviour
    {
        [SerializeField] private float _speed = 20f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _viewportMargin = 0.05f;

        private Camera _cam;

        private void Start()
        {
            _cam = Camera.main;
        }

        private void Update()
        {
            transform.Translate(Vector3.forward * (_speed * Time.deltaTime), Space.Self);

            if (_cam == null) return;

            Vector3 vp = _cam.WorldToViewportPoint(transform.position);
            bool outOfScreen =
                vp.z < 0f ||
                vp.x < -_viewportMargin || vp.x > 1f + _viewportMargin ||
                vp.y < -_viewportMargin || vp.y > 1f + _viewportMargin;

            if (outOfScreen)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (AudioManager3D.Instance != null)
            {
                AudioManager3D.Instance.PlayHit();
            }
            Asteroid3D asteroid = other.GetComponentInParent<Asteroid3D>();
            if (asteroid != null)
            {
                asteroid.TakeDamage(_damage);
                Destroy(gameObject);
                return;
            }

            EnemyShip3D enemy = other.GetComponentInParent<EnemyShip3D>();
            if (enemy != null)
            {
                
                enemy.TakeDamage(_damage);
                Destroy(gameObject);
                return;
            }
        }
    }
}