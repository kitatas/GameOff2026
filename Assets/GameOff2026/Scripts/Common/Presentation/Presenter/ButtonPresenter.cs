using System;
using GameOff2026.Common.Domain.UseCase;
using GameOff2026.Common.Presentation.Facade;
using R3;
using VContainer.Unity;

namespace GameOff2026.Common.Presentation.Presenter
{
    public sealed class ButtonPresenter : IInitializable, IDisposable
    {
        private readonly SeUseCase _seUseCase;
        private readonly ButtonFacade _buttonFacade;
        private readonly CompositeDisposable _disposable;

        public ButtonPresenter(SeUseCase seUseCase, ButtonFacade buttonFacade)
        {
            _seUseCase = seUseCase;
            _buttonFacade = buttonFacade;
            _disposable = new CompositeDisposable();
        }

        void IInitializable.Initialize()
        {
            foreach (var observable in _buttonFacade.OnClickAsObservables())
            {
                observable
                    .Subscribe(x => _seUseCase.Play(x))
                    .AddTo(_disposable);
            }

            _buttonFacade.Init();
        }

        void IDisposable.Dispose()
        {
            _disposable?.Dispose();
        }
    }
}