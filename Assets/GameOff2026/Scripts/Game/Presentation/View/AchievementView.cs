using System.Collections.Generic;
using GameOff2026.Game.Application;
using UniEx;
using UnityEngine;

namespace GameOff2026.Game.Presentation.View
{
    public sealed class AchievementView : MonoBehaviour
    {
        [SerializeField] private GameObject achievementContent = default;
        [SerializeField] private AchievementEntryView achievementEntryView = default;

        public void Refresh()
        {
            achievementContent.DestroyChildren();
        }

        public void Render(IEnumerable<AchievementContentVO> achievementContents)
        {
            foreach (var achievementProgress in achievementContents)
            {
                var view = Instantiate(achievementEntryView, achievementContent.transform);
                view.Render(achievementProgress);
            }
        }
    }
}