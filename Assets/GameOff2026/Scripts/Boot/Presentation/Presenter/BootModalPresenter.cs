using GameOff2026.Boot.Application;
using GameOff2026.Boot.Domain.UseCase;
using GameOff2026.Boot.Presentation.Facade;
using GameOff2026.Common.Presentation.Presenter;

namespace GameOff2026.Boot.Presentation.Presenter
{
    public sealed class BootModalPresenter : BaseModalPresenter<BootModalType>
    {
        public BootModalPresenter(BootModalUseCase modalUseCase, BootModalFacade modalFacade) : base(modalUseCase,
            modalFacade)
        {
        }
    }
}