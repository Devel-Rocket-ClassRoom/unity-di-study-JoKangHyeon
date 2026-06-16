using VContainer;
using VContainer.Unity;

namespace DIStudy.LifetimeLab
{
    public class SingletonALifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder) 
        { 
        
            builder.RegisterComponentInHierarchy<UISingleton>();
        }
    }
}
