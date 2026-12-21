using UnityEngine;
using UnityEngine.InputSystem;

namespace L01
{
    public class InputSystem : MonoBehaviour
    {
        [Header("Camera & Movement")]
        [SerializeField] private Transform _camera;
        [SerializeField] private InputActionReference _move;
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _turnSpeed = 0.3f;
        [SerializeField] private float _zoomSpeed = 0.01f;

        [Header("Shooting")]
        [SerializeField] private InputActionReference _attack;
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireRate = 0.2f;

        private float _nextFireTime;

        private void OnEnable()
        {
            if (_move != null) _move.action.Enable();
            if (_attack != null) _attack.action.Enable();
        }

        private void OnDisable()
        {
            if (_move != null) _move.action.Disable();
            if (_attack != null) _attack.action.Disable();
        }

        private void Update()
        {
            HandleMovementAndCamera();
            RotateTowardMouse();
            HandleShooting();
        }

        private void HandleMovementAndCamera()
        {
            if (_move != null)
            {
                Vector2 input = _move.action.ReadValue<Vector2>();
                Vector3 dir = new Vector3(input.x, 0f, input.y);
                Vector3 step = dir * (_moveSpeed * Time.deltaTime);
                transform.position += step;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null || _camera == null) return;

            float dx = mouse.delta.ReadValue().x * _turnSpeed;
            Vector3 center = transform.position;

            if (mouse.rightButton.isPressed)
                _camera.RotateAround(center, Vector3.up, dx);

            float zoom = mouse.scroll.ReadValue().y * _zoomSpeed;
            _camera.Translate(0f, 0f, zoom);
        }

        private void RotateTowardMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || _camera == null) return;

            Camera cam = _camera.GetComponent<Camera>();
            if (cam == null) return;

            Plane movePlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));
            Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());

            if (movePlane.Raycast(ray, out float enter))
            {
                Vector3 hitPoint = ray.GetPoint(enter);
                Vector3 lookDir = hitPoint - transform.position;
                lookDir.y = 0f;

                if (lookDir.sqrMagnitude > 0.0001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 15f * Time.deltaTime);
                }
            }
        }

        private void HandleShooting()
        {
            if (UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                return;

            if (L01.GameManager3D.Instance != null &&
                (L01.GameManager3D.Instance.IsPaused || L01.GameManager3D.Instance.IsGameOver))
                return;

            if (_attack == null || _bulletPrefab == null || _muzzle == null) return;

            if (_attack.action.IsPressed() && Time.time >= _nextFireTime)
            {
                Instantiate(_bulletPrefab, _muzzle.position, _muzzle.rotation);
                _nextFireTime = Time.time + _fireRate;
            }
        }
    }
}
