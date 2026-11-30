using System;
using GameOff2026.Game.Domain.UseCase;
using GameOff2026.Game.Presentation.Facade;
using MessagePipe;
using R3;
using VContainer.Unity;

namespace GameOff2026.Game.Presentation.Presenter
{
    public sealed class RankingPresenter : IStartable, IDisposable
    {
        private readonly RankingUseCase _rankingUseCase;
        private readonly RankingFacade _rankingFacade;
        private readonly CompositeDisposable _disposable;

        public RankingPresenter(RankingUseCase rankingUseCase, RankingFacade rankingFacade)
        {
            _rankingUseCase = rankingUseCase;
            _rankingFacade = rankingFacade;
            _disposable = new CompositeDisposable();
        }

        void IStartable.Start()
        {
            _rankingUseCase.ranking
                .Subscribe(_rankingFacade.RenderAsync)
                .AddTo(_disposable);
        }

        void IDisposable.Dispose()
        {
            _disposable?.Dispose();
        }
    }
}