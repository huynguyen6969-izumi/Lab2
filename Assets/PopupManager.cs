using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lab02
{
    public class PopupAnimator : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private float _duration = 0.22f;

        private void Awake()
        {
            if (_group == null) _group = GetComponent<CanvasGroup>();
            if (_panel == null) _panel = GetComponent<RectTransform>();
        }

        public void Open()
        {
            gameObject.SetActive(true);
            _group.DOKill();
            _panel.DOKill();

            _group.alpha = 0f;
            _panel.localScale = Vector3.one * 0.85f;

            _group.DOFade(1f, _duration).SetUpdate(true);
            _panel.DOScale(1f, _duration).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void Close()
        {
            _group.DOKill();
            _panel.DOKill();

            _group.DOFade(0f, _duration * 0.8f).SetUpdate(true);
            _panel.DOScale(0.9f, _duration * 0.8f).SetEase(Ease.InQuad).SetUpdate(true)
                .OnComplete(() => gameObject.SetActive(false));
        }
    }

    public class ButtonPunchDOTween : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float _pressedScale = 0.92f;
        [SerializeField] private float _duration = 0.1f;

        public void OnPointerDown(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(_pressedScale, _duration).SetUpdate(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(1f, _duration).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }
}