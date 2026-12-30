using Lighthouse.Input;
using Lighthouse.Scene;
using Lighthouse.Scene.SceneCamera;
using LighthouseExtends.Addressable;
using LighthouseExtends.Font;
using LighthouseExtends.InputLayer;
using LighthouseExtends.Language;
using LighthouseExtends.ScreenStack;
using LighthouseExtends.TextTable;
using LighthouseExtends.UIComponent.CanvasSceneObject;
using LighthouseExtends.UIComponent.ExclusiveInput;
using LighthouseExtends.UIComponent.InputBlocker;
using SampleProduct.Infrastructure.AssetLoader;
using SampleProduct.Input;
using SampleProduct.View.Scene.ModuleScene.Background;
using SampleProduct.View.Scene.ModuleScene.GlobalHeader;
using SampleProduct.View.Scene.ModuleScene.Overlay;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SampleProduct.Core
{
    public class ProductLifetimeScope : LifetimeScope
    {
        [SerializeField] ProductLifetimeScopeSettings productLifetimeScopeSettings;
        [SerializeField] SupportedLanguageSettings supportedLanguageSettings;
        [SerializeField] LanguageFontSettings languageFontSettings;
        [SerializeField] LHCanvasSceneObject canvasSceneObjectPrefab;
        [SerializeField] LHInputBlocker inputBlockerPrefab;

        protected override void Configure(IContainerBuilder builder)
        {
            // Product
            builder.RegisterEntryPoint<ProductEntryPoint>();
            builder.RegisterInstance(productLifetimeScopeSettings);

            {
                // LightHouse
                builder.Register<SceneManager>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<ProductSceneManager>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<SceneTransitionController>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<DefaultSceneTransitionContextFactory>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<SceneGroupProvider>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<MainSceneManager>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<ModuleSceneManager>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<SceneCameraManager>(Lifetime.Singleton).AsImplementedInterfaces();

                builder.Register<DefaultSceneTransitionSequenceProvider>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<ApplicationLauncher>(Lifetime.Singleton).AsImplementedInterfaces();
            }

            {
                // LightHouse.Extends
                builder.RegisterExclusiveInput();

                builder.Register<LanguageService>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.RegisterInstance(supportedLanguageSettings);
                builder.Register<SupportedLanguageService>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<TextTableService>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.RegisterInstance(languageFontSettings);
                builder.Register<FontService>(Lifetime.Singleton).AsImplementedInterfaces();

                // Force eager resolution so these services register their handlers
                // to LanguageService before SetLanguage is called in ProductEntryPoint.
                builder.RegisterBuildCallback(container =>
                {
                    container.Resolve<ITextTableService>();
                    container.Resolve<IFontService>();
                });

                // Modules
                builder.Register<ScreenStackModuleProxy>(Lifetime.Singleton).AsImplementedInterfaces();
            }

            {
                // SampleProduct
                builder.Register<LaunchProcess>(Lifetime.Singleton).AsImplementedInterfaces();

                {
                    // LightHouse Require
                    builder.RegisterComponentInNewPrefab(canvasSceneObjectPrefab, Lifetime.Singleton).DontDestroyOnLoad().AsImplementedInterfaces();
                    builder.RegisterComponentInNewPrefab(inputBlockerPrefab, Lifetime.Singleton).DontDestroyOnLoad().AsImplementedInterfaces();

                    var inputActions = new InputActions();
                    builder.RegisterInstance(inputActions);
                    builder.RegisterDisposeCallback(_ => inputActions.Dispose());
                    builder.Register<IInputLayerController>(container =>
                    {
                        // The layers receive no input while it is blocked, for example during a scene transition.
                        var inputBlocker = container.Resolve<IInputBlocker>();
                        return new InputLayerController(inputActions.asset, () => inputBlocker.IsBlocked);
                    }, Lifetime.Singleton);
                }

                builder.Register<AssetManager>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<ProductAssetLoader>(Lifetime.Singleton).AsImplementedInterfaces();

                // Module
                builder.Register<OverlayModuleProxy>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<GlobalHeaderModuleProxy>(Lifetime.Singleton).AsImplementedInterfaces();
                builder.Register<BackgroundModuleProxy>(Lifetime.Singleton).AsImplementedInterfaces();
            }
        }

    }
}
