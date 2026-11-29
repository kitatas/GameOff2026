using GameOff2026.Common.Application;
using R3;
using UnityEngine;

namespace GameOff2026.Common.Presentation.View.Button
{
    public abstract class BaseButtonView : MonoBehaviour
    {
        [SerializeField] protected UnityEngine.UI.Button button = default;
        [SerializeField] protected SeType seType = default;

        public Observable<SeType> click => button
            .OnClickAsObservable()
            .Select(_ => seType);

        public UnityEngine.UI.Button.ButtonClickedEvent onClick => button.onClick;

        public bool isInitialized { get; private set; } = false;

        public void Init()
        {
            isInitialized = true;
        }

        public void SetInteractable(bool value)
        {
            button.interactable = value;
        }
    }
}