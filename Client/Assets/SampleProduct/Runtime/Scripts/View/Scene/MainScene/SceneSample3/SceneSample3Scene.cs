using System.Threading;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using LighthouseExtends.InputLayer;
using SampleProduct.Input;
using SampleProduct.Input.Layer;
using SampleProduct.LighthouseGenerated;
using SampleProduct.View.Base;
using SampleProduct.View.Scene.MainScene.SceneSample1;
using UnityEngine;
using VContainer;

namespace SampleProduct.View.Scene.MainScene.SceneSample3
{
    public sealed class SceneSample3Scene : ProductCanvasMainSceneBase<SceneSample3Scene.SceneSample3TransitionData>
    {
        ISceneSample3Presenter sceneSample3Presenter;

        public override MainSceneId MainSceneId => SampleProductMainSceneId.SceneSample3;

        public sealed class SceneSample3TransitionData : ProductTransitionDataBase
        {
            public override MainSceneId MainSceneId => SampleProductMainSceneId.SceneSample3;

            const int ChoiceCount = 3;

            public int ChoiceData { get; }

            public SceneSample3TransitionData(int choiceData)
            {
                ChoiceData = choiceData;
            }

            // Runs before the scene is entered, and can still change the destination. The buttons only offer choices that exist.
            // Any other choice leads to the first scene. SceneSample2 would be wrong here: this transition can start there,
            // and a redirect to the scene on screen is an error.
            public override UniTask LoadSceneState(TransitionDirectionType transitionDirectionType, CancellationToken cancelToken)
            {
                if (ChoiceData < 1 || ChoiceCount < ChoiceData)
                {
                    throw new LHSceneInterceptException(new SceneSample1Scene.SceneSample1TransitionData());
                }

                return UniTask.CompletedTask;
            }
        }

        [Inject]
        public void Construct(ISceneSample3Presenter sceneSample3Presenter)
        {
            this.sceneSample3Presenter = sceneSample3Presenter;
        }

        protected override IInputLayer CreateInputLayer(InputActions inputActions)
        {
            return new DefaultSceneInputLayer(inputActions, () => sceneSample3Presenter.TryClickBackButton());
        }

        protected override async UniTask OnSetup()
        {
            await base.OnSetup();
            sceneSample3Presenter.Setup();
        }

        protected override async UniTask OnEnter(SceneSample3TransitionData transitionData, ISceneTransitionContext context, CancellationToken cancelToken)
        {
            await base.OnEnter(transitionData, context, cancelToken);
            sceneSample3Presenter.OnEnter();
            sceneSample3Presenter.ApplyChoiceData(transitionData.ChoiceData);

            // The transition waits until the picture is loaded. AssetScope releases it when the scene is unloaded.
            var choiceSprite = await AssetScope.LoadAsync<Sprite>($"SceneSample3Choice{transitionData.ChoiceData}", cancelToken);
            sceneSample3Presenter.ApplyChoiceSprite(choiceSprite.Asset);
        }
    }
}
