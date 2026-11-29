using Cysharp.Text;
using GameOff2026.Common.Utility;
using GameOff2026.Game.Application;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameOff2026.Game.Presentation.View
{
    public sealed class PurchasedItemView : MonoBehaviour
    {
        [SerializeField] private Image icon = default;
        [SerializeField] private TextMeshProUGUI count = default;
        [SerializeField] private GameObject uniqLabel = default;

        public void Render(ShopVO shop)
        {
            var path = ZString.Format(ShopItemConfig.IMG_PATH, shop.shopItem.id);
            this.LoadAsset<Sprite>(path, x =>
            {
                icon.sprite = x;
                count.text = ZString.Format("{0}", shop.purchasedItem.count);
                uniqLabel.SetActive(shop.shopItem.isUniq);
            });
        }
    }
}