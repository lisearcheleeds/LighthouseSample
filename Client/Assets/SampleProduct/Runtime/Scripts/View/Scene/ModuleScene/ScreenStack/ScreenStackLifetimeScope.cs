using LighthouseExtends.ScreenStack;
using SampleProduct.Infrastructure.AssetLoader;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SampleProduct.View.Scene.ModuleScene.ScreenStack
{
    public sealed class ScreenStackLifetimeScope : ScreenStackLifetimeScopeBase
    {
        [SerializeField] ScreenStackBackgroundInputBlocker screenStackBackgroundInputBlockerPrefab;

        protected override void Configure(IContainerBuilder builder)
        {
            // Registers the scene, the Canvas controller and the services of ScreenStack.
            base.Configure(builder);

            builder.Register<ProductScreenStackInstanceFactory>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<ScreenStackEntityFactory>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterComponentInNewPrefab(screenStackBackgroundInputBlockerPrefab, Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}
