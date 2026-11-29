using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameOff2026.Common.Presentation.View
{
    public sealed class TransitionView : MonoBehaviour
    {
        [SerializeField] private Image maskUp = default;
        [SerializeField] private Image maskDown = default;
        [SerializeField] private Image blocker = default;

        public Tween FadeIn(float duration)
        {
            return DOTween.Sequence()
                .AppendCallback(() => blocker.raycastTarget = true)
                .Join(Hide())
                .Append(maskUp.rectTransform
                    .DOAnchorPosY(-540.0f, duration)
                    .SetEase(Ease.OutQuad))
                .Join(maskDown.rectTransform
                    .DOAnchorPosY(540.0f, duration)
                    .SetEase(Ease.OutQuad))
                .SetLink(gameObject);
        }

        public Tween FadeOut(float duration)
        {
            return DOTween.Sequence()
                .Append(maskUp
                    .DOFade(0.0f, duration)
                    .SetEase(Ease.OutQuad))
                .Join(maskDown
                    .DOFade(0.0f, duration)
                    .SetEase(Ease.OutQuad))
                .AppendCallback(() => blocker.raycastTarget = false)
                .Join(Hide())
                .SetLink(gameObject);
        }

        private Tween Hide()
        {
            return DOTween.Sequence()
                .Append(maskUp.rectTransform
                    .DOAnchorPosY(0.0f, 0.0f))
                .Join(maskDown.rectTransform
                    .DOAnchorPosY(0.0f, 0.0f))
                .Join(maskUp
                    .DOFade(1.0f, 0.0f))
                .Join(maskDown
                    .DOFade(1.0f, 0.0f));
        }
    }
}