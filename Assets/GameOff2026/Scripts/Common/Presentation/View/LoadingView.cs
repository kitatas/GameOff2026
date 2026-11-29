using DG.Tweening;
using TMPro;
using UnityEngine;

namespace GameOff2026.Common.Presentation.View
{
    public sealed class LoadingView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI loading = default;
        [SerializeField] private CanvasGroup canvasGroup = default;

        private Tween _tween;

        private void Awake()
        {
            var frames = new[]
            {
                "NOW LOADING",
                "NOW LOADING.",
                "NOW LOADING..",
                "NOW LOADING...",
            };

            var sequence = DOTween.Sequence();
            foreach (var frame in frames)
            {
                sequence
                    .AppendCallback(() => loading.text = frame)
                    .AppendInterval(0.25f);
            }

            _tween = sequence
                .SetLoops(-1)
                .SetLink(gameObject);
        }

        public Tween FadeIn(float duration)
        {
            _tween?.Restart();
            return DOTween.Sequence()
                .AppendCallback(() => canvasGroup.blocksRaycasts = true)
                .Append(canvasGroup
                    .DOFade(1.0f, duration)
                    .SetEase(Ease.OutBack))
                .SetLink(gameObject);
        }

        public Tween FadeOut(float duration)
        {
            _tween?.Pause();
            return DOTween.Sequence()
                .Append(canvasGroup
                    .DOFade(0.0f, duration)
                    .SetEase(Ease.OutQuart))
                .AppendCallback(() => canvasGroup.blocksRaycasts = false)
                .SetLink(gameObject);
        }
    }
}