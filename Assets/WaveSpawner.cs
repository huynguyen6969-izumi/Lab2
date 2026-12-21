using System.Collections;
using UnityEngine;

namespace L01
{
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] _spawnPrefabs;
        [SerializeField] private float _spawnInterval = 1.5f;
        [SerializeField] private float _topViewportOffset = 0.08f;
        [SerializeField] private float _horizontalPadding = 0.1f;
        [SerializeField] private float _spawnY = 0f;

        private Camera _cam;
        private Coroutine _spawnCoroutine;
        private bool _isStopped;

        private void Start()
        {
            _cam = Camera.main;
            _spawnCoroutine = StartCoroutine(SpawnRoutine());
        }

        private void OnDestroy()
        {
            StopSpawning();
        }

        public void StopSpawning()
        {
            _isStopped = true;
            if (_spawnCoroutine != null)
            {
                StopCoroutine(_spawnCoroutine);
                _spawnCoroutine = null;
            }
        }

        private IEnumerator SpawnRoutine()
        {
            while (!_isStopped)
            {
                yield return new WaitForSeconds(_spawnInterval);
                if (_isStopped) yield break;
                SpawnAtTopEdge();
            }
        }

        private void SpawnAtTopEdge()
        {
            if (_isStopped || _cam == null || _spawnPrefabs == null || _spawnPrefabs.Length == 0) return;

            float randomXViewport = Random.Range(_horizontalPadding, 1f - _horizontalPadding);
            float topYViewport = 1f + _topViewportOffset;

            float distanceToPlane = Mathf.Abs(_cam.transform.position.y - _spawnY);
            if (distanceToPlane < 0.01f)
            {
                distanceToPlane = 15f;
            }

            Vector3 spawnPos = _cam.ViewportToWorldPoint(new Vector3(randomXViewport, topYViewport, distanceToPlane));
            spawnPos.y = _spawnY;

            GameObject chosenPrefab = _spawnPrefabs[Random.Range(0, _spawnPrefabs.Length)];
            if (chosenPrefab != null)
            {
                Instantiate(chosenPrefab, spawnPos, Quaternion.identity);
            }
        }
    }
}