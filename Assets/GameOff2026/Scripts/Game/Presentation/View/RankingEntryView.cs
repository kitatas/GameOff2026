using GameOff2026.Game.Application;
using TMPro;
using UnityEngine;

namespace GameOff2026.Game.Presentation.View
{
    public sealed class RankingEntryView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI rank = default;
        [SerializeField] private TextMeshProUGUI displayName = default;
        [SerializeField] private TextMeshProUGUI score = default;
        [SerializeField] private GameObject highlight = default;

        public void Render(RankingEntryVO vo)
        {
            rank.text = vo.rank.ToString();
            displayName.text = vo.displayName;
            score.text = vo.score;
            highlight.SetActive(vo.isSelf);
        }
    }
}