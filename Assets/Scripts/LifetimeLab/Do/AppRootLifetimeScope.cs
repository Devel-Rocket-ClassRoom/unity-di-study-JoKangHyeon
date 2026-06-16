using VContainer;
using VContainer.Unity;

namespace DIStudy.LifetimeLab
{
    public class AppRootLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<GlobalCounterService>(Lifetime.Singleton);
        }
    }
}
