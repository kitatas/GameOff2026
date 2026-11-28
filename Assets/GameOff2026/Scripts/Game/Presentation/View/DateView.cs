using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameOff2026.Game.Presentation.View
{
    public sealed class DateView : MonoBehaviour
    {
        [SerializeField] private Image mask = default;

        public Tween RenderDay(float duration)
        {
            return DOTween.Sequence()
                .Append(mask.rectTransform
                    .DORotate(new Vector3(0.0f, 0.0f, -360.0f), duration)
                    .SetEase(Ease.Linear))
                .Join(mask.rectTransform
                    .DORotate(Vector3.zero, 0.0f))
                .SetLink(gameObject);
        }

        public Tween RenderNight(float duration)
        {
            return DOTween.Sequence()
                .Append(mask.rectTransform
                    .DORotate(new Vector3(0.0f, 0.0f, -180.0f), duration)
                    .SetEase(Ease.Linear))
                .SetLink(gameObject);
        }
    }
}