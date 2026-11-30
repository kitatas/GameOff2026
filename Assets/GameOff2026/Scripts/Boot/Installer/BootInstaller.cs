using GameOff2026.Boot.Data.DataStore;
using GameOff2026.Boot.Data.Entity;
using GameOff2026.Boot.Domain.Ports;
using GameOff2026.Boot.Domain.Repository;
using GameOff2026.Boot.Domain.UseCase;
using GameOff2026.Boot.Presentation.Facade;
using GameOff2026.Boot.Presentation.Presenter;
using GameOff2026.Boot.Presentation.State;
using GameOff2026.Boot.Presentation.View;
using GameOff2026.Boot.Presentation.View.Button;
using GameOff2026.Boot.Presentation.View.Modal;
using GameOff2026.Common.Presentation.Facade;
using GameOff2026.Common.Presentation.Presenter;
using GameOff2026.Common.Presentation.View.Button;
using GameOff2026.Common.Utility;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameOff2026.Boot.Installer
{
    public sealed class BootInstaller : LifetimeScope
    {
        [SerializeField] private SplashTable splashTable = default;

        protected override void Configure(IContainerBuilder builder)
        {
            // DataStore
            builder.RegisterInstance<SplashTable>(splashTable);

            // Entity
            builder.Register<BootModalEntity>(Lifetime.Scoped);
            builder.Register<BootStateEntity>(Lifetime.Scoped);

            // Ports
            builder.Register<BootModalPorts>(Lifetime.Scoped);
            builder.Register<BootStatePorts>(Lifetime.Scoped);
            builder.Register<SplashPorts>(Lifetime.Scoped);

            // Repository
            builder.Register<SplashRepository>(Lifetime.Scoped);

            // UseCase
            builder.Register<BootModalUseCase>(Lifetime.Scoped);
            builder.Register<BootStateUseCase>(Lifetime.Scoped);
            builder.Register<DisplayNameUseCase>(Lifetime.Scoped);
            builder.Register<LoginUseCase>(Lifetime.Scoped);
            builder.Register<ResourceUseCase>(Lifetime.Scoped);
            builder.Register<SplashUseCase>(Lifetime.Scoped);

            // State
            builder.Register<BaseBootState, BootInitState>(Lifetime.Scoped);
            builder.Register<BaseBootState, BootLoadState>(Lifetime.Scoped);
            builder.Register<BaseBootState, BootLoginState>(Lifetime.Scoped);
            builder.Register<BaseBootState, BootSplashState>(Lifetime.Scoped);

            // Presenter
            builder.UseEntryPoints(Lifetime.Scoped, entryPoints =>
            {
                entryPoints.Add<BootModalPresenter>();
                entryPoints.Add<BootStatePresenter>();
                entryPoints.Add<ButtonPresenter>();
                entryPoints.Add<DisplayNamePresenter>();
                entryPoints.Add<SplashPresenter>();
            });

            // Facade
            builder.Register<BootModalFacade>(Lifetime.Scoped);
            builder.Register<ButtonFacade>(Lifetime.Scoped);
            builder.Register<DisplayNameFacade>(Lifetime.Scoped);
            builder.Register<SplashFacade>(Lifetime.Scoped);

            // View
            builder.RegisterFindObjectsByType<BaseButtonView>();
            builder.RegisterFindObjectsByType<BootModalButtonView>();
            builder.RegisterFindObjectsByType<BaseBootModalView>();
            builder.RegisterComponentInHierarchy<DisplayNameModalView>();
            builder.RegisterComponentInHierarchy<SplashView>();
        }
    }
}