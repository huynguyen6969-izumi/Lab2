using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab02
{
    public class LoadingScreenController : MonoBehaviour
    {
        [SerializeField] private string _gameSceneName = "Game";
        [SerializeField] private Slider _progressBar;
        [SerializeField] private RectTransform _spinner;
        [SerializeField] private float _minHoldSeconds = 0.6f;

        private void Start()
        {
            if (_spinner != null)
            {
                _spinner.DORotate(new Vector3(0f, 0f, -360f), 1.1f, RotateMode.FastBeyond360)
                    .SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear).SetUpdate(true);
            }
            StartCoroutine(LoadRoutine());
        }

        private IEnumerator LoadRoutine()
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(_gameSceneName);
            op.allowSceneActivation = false;
            float elapsed = 0f;

            while (!op.isDone)
            {
                elapsed += Time.unscaledDeltaTime;
                float target = Mathf.Clamp01(op.progress / 0.9f);
                if (_progressBar != null)
                    _progressBar.value = Mathf.MoveTowards(_progressBar.value, target, Time.unscaledDeltaTime * 1.6f);

                if (op.progress >= 0.9f && elapsed >= _minHoldSeconds)
                {
                    if (_progressBar != null) _progressBar.value = 1f;
                    op.allowSceneActivation = true;
                }
                yield return null;
            }
        }

        private void OnDestroy()
        {
            if (_spinner != null) _spinner.DOKill();
        }
    }
}
