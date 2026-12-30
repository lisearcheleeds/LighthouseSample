using System.Threading;
using Cysharp.Threading.Tasks;
using LighthouseExtends.Addressable;
using LighthouseExtends.ScreenStack;
using UnityEngine;
using VContainer;

namespace SampleProduct.Infrastructure.AssetLoader
{
    public sealed class ProductScreenStackInstanceFactory : IScreenStackInstanceFactory
    {
        readonly IAssetManager assetManager;

        [Inject]
        public ProductScreenStackInstanceFactory(IAssetManager assetManager)
        {
            this.assetManager = assetManager;
        }

        async UniTask<TScreenStack> IScreenStackInstanceFactory.CreateScreenStackInstance<TScreenStack>(
            string screenStackAddress, IScreenStackData data, CancellationToken ct)
        {
            var assetScope = assetManager.CreateScope();
            try
            {
                var prefab = await assetScope.LoadAsync<GameObject>(screenStackAddress, ct);

                // ScreenStackEntityFactory injects the dependencies, so a plain Instantiate is enough.
                var instance = Object.Instantiate(prefab.Asset);

                // The Prefab is released when the dialog is destroyed.
                assetScope.AddTo(instance.GetCancellationTokenOnDestroy());
                return instance.GetComponent<TScreenStack>();
            }
            catch
            {
                assetScope.Dispose();
                throw;
            }
        }
    }
}
