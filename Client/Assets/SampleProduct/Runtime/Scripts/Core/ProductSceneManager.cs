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
    /// Requests that Lighthouse refuses, for example during another transition, are dropped here on purpose.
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

        UniTask IProductSceneManager.TransitionScene(
            TransitionDataBase nextTransitionData,
            TransitionType transitionType,
            MainSceneId backMainSceneId)
        {
            return Run(() => sceneManager.TransitionScene(nextTransitionData, transitionType, backMainSceneId));
        }

        UniTask IProductSceneManager.BackScene(TransitionType transitionType)
        {
            return Run(() => sceneManager.BackScene(transitionType));
        }

        async UniTask Run(Func<UniTask> transition)
        {
            try
            {
                await transition();
            }
            catch (LHSceneTransitionRefusedException e)
            {
                // Nothing has changed. In this product, a tap that arrives while a transition is running (for example, a double tap)
                // is a normal user action.
                Debug.LogWarning($"[ProductSceneManager] The request was ignored. {e.Message}");
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                // A real product shows a dialog and reports the error before the reboot.
                Debug.LogError($"[ProductSceneManager] Unhandled exception during a transition. Rebooting.\n{e}");

                // The calling scene is destroyed by the reboot, so do not wait for it here.
                applicationLauncher.Reboot().Forget();
            }
        }
    }
}
