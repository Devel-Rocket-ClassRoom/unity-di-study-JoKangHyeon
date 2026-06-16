using System.Collections.Generic;
using VContainer;
using VContainer.Unity;

public class MoleGameLifetimeScope : LifetimeScope
{
    public MoleGameHud hud;
    public MoleGameConfigure configure;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterEntryPoint<MoleGameDirectorService>().AsSelf();
        builder.RegisterEntryPoint<MoleGameScoreService>().AsSelf();
        builder.RegisterComponentInHierarchy<MoleGameHud>();
        builder.RegisterInstance<MoleGameConfigure>(configure);
        builder.Register<IMoleGameSaveService, MoleGamePlayerprefSaveService>(Lifetime.Singleton);
    }
}
