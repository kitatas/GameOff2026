using System;
using GameOff2026.Common.Application;
using GameOff2026.Common.Domain.UseCase;
using GameOff2026.Game.Domain.UseCase;
using GameOff2026.Game.Presentation.Facade;
using R3;
using VContainer.Unity;

namespace GameOff2026.Game.Presentation.Presenter
{
    public sealed class DeletePresenter : IStartable, IDisposable
    {
        private readonly AccountUseCase _accountUseCase;
        private readonly SceneUseCase _sceneUseCase;
        private readonly DeleteFacade _deleteFacade;
        private readonly CompositeDisposable _disposable;

        public DeletePresenter(AccountUseCase accountUseCase, SceneUseCase sceneUseCase, DeleteFacade deleteFacade)
        {
            _accountUseCase = accountUseCase;
            _sceneUseCase = sceneUseCase;
            _deleteFacade = deleteFacade;
            _disposable = new CompositeDisposable();
        }

        void IStartable.Start()
        {
            _deleteFacade.clickDecision
                .Subscribe(_ => _accountUseCase.Delete())
                .AddTo(_disposable);

            _deleteFacade.clickBackTitle
                .Subscribe(_ => _sceneUseCase.LoadFade(SceneName.Boot))
                .AddTo(_disposable);
        }

        void IDisposable.Dispose()
        {
            _disposable?.Dispose();
        }
    }
}