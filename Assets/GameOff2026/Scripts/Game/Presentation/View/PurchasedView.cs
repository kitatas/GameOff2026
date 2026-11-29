using GameOff2026.Game.Application;
using UnityEngine;

namespace GameOff2026.Game.Presentation.View
{
    public sealed class PurchasedView : MonoBehaviour
    {
        [SerializeField] private PurchasedItemView[] purchasedItemViews = default;

        public void Render(ShopVO[] shops)
        {
            for (int i = 0; i < shops.Length; i++)
            {
                purchasedItemViews[i].Render(shops[i]);
            }
        }
    }
}