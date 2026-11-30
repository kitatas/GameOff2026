using GameOff2026.Game.Application;
using UniEx;
using UnityEngine;

namespace GameOff2026.Game.Presentation.View
{
    public sealed class RankingView : MonoBehaviour
    {
        [SerializeField] private GameObject rankingContent = default;
        [SerializeField] private RankingEntryView rankingEntryView = default;

        public void Refresh()
        {
            rankingContent.DestroyChildren();
        }

        public void Render(RankingVO ranking)
        {
            foreach (var entry in ranking.entries)
            {
                var view = Instantiate(rankingEntryView, rankingContent.transform);
                view.Render(entry);
            }
        }
    }
}