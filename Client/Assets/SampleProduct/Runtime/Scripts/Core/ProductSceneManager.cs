using System;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using UnityEngine;
using VContainer;

namespace SampleProduct.Core
{
    /// <summary>
    /// Wraps Lighthouse's SceneManager and catches unhandled transition exceptions.
    /// When an unexpected exception occurs, it logs the error and reboots the application
    /// rather than attempting partial recovery, which could leave the app in an inconsistent state.
    /// </summary>
    public sealed class ProductSceneManager : IProductSceneManager
    {
        readonly ISceneManager sceneManager;
        readonly IApplicationLauncher applicationLauncher;

        public bool IsTransition => sceneManager.IsTransition;

        [Inject]
        public ProductSceneManager(ISceneManager sceneManager, IApplicationLauncher applicationLauncher)
        {
            this.sceneManager = sceneManager;
            this.applicationLauncher = applicationLauncher;
        }

        async UniTask IProductSceneManager.TransitionScene(
            TransitionDataBase nextTransitionData,
            TransitionType transitionType,
            MainSceneId backMainSceneId)
        {
            try
            {
                await sceneManager.TransitionScene(nextTransitionData, transitionType, backMainSceneId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception e)
            {
                Debug.LogError($"[ProductSceneManager] Unhandled exception during transition. Rebooting.\n{e}");

                // NOTE: The sample does not reboot.
                // In a real project, it is recommended to reboot after displaying a dialog box and reporting errors.
                // applicationLauncher.Reboot().Forget();
            }
        }

        async UniTask IProductSceneManager.BackScene(TransitionType transitionType)
        {
            try
            {
                await sceneManager.BackScene(transitionType);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception e)
            {
                Debug.LogError($"[ProductSceneManager] Unhandled exception during back transition. Rebooting.\n{e}");
                // The calling scene is destroyed by the reboot, so do not wait for it here.
                applicationLauncher.Reboot().Forget();
            }
        }
    }
}
