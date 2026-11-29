using Cysharp.Text;
using TMPro;
using UnityEngine;

namespace GameOff2026.Game.Presentation.View
{
    public sealed class VersionView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI version = default;

        private void Awake()
        {
            version.text = ZString.Format("Ver.{0}", UnityEngine.Application.version);
        }
    }
}