using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Game.Application;
using GameOff2026.Game.Presentation.View;

namespace GameOff2026.Game.Presentation.Facade
{
    public sealed class PurchasedFacade
    {
        private readonly PurchasedView _purchasedView;

        public PurchasedFacade(PurchasedView purchasedView)
        {
            _purchasedView = purchasedView;
        }


        public UniTask RenderAsync(ShopVO[] shops, CancellationToken token)
        {
            _purchasedView.Render(shops);
            return UniTask.Yield(token);
        }
    }
}