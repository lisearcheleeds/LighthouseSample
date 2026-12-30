using System.Threading;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using LighthouseExtends.InputLayer;
using SampleProduct.Input;
using SampleProduct.Input.Layer;
using SampleProduct.LighthouseGenerated;
using SampleProduct.View.Base;
using VContainer;

namespace SampleProduct.View.Scene.MainScene.SampleTop
{
    public class SampleTopScene : ProductCanvasMainSceneBase<SampleTopScene.SampleTopTransitionData>
    {
        ISampleTopPresenter sampleTopPresenter;

        public override MainSceneId MainSceneId => SampleProductMainSceneId.SampleTop;

        public class SampleTopTransitionData : ProductTransitionDataBase
        {
            public override MainSceneId MainSceneId => SampleProductMainSceneId.SampleTop;

            public TabType TargetTabType { get; private set; }

            public SampleTopTransitionData() : this(TabType.Overview)
            {
            }

            public SampleTopTransitionData(TabType targetTabType)
            {
                SetTargetTabType(targetTabType);
            }

            public void SetTargetTabType(TabType targetTabType)
            {
                TargetTabType = targetTabType;
            }
        }

        [Inject]
        public void Construct(ISampleTopPresenter sampleTopPresenter)
        {
            this.sampleTopPresenter = sampleTopPresenter;
        }

        protected override IInputLayer CreateInputLayer(InputActions inputActions)
        {
            return new DefaultSceneInputLayer(inputActions, () => sampleTopPresenter.TryClickBackButton());
        }

        protected override async UniTask OnSetup()
        {
            await base.OnSetup();
            sampleTopPresenter.Setup();
        }

        protected override async UniTask OnEnter(SampleTopTransitionData transitionData, ISceneTransitionContext context, CancellationToken cancelToken)
        {
            await base.OnEnter(transitionData, context, cancelToken);
            sampleTopPresenter.OnEnter(transitionData.TargetTabType);
        }

        protected override void OnCompleteInAnimation(ISceneTransitionContext context)
        {
            sampleTopPresenter.OnCompleteInAnimation();
        }

        // The history keeps the transition data. BackScene enters this scene with them, and opens the same tab again.
        public override UniTask SaveSceneState(CancellationToken cancelToken)
        {
            TransitionData.SetTargetTabType(sampleTopPresenter.CurrentTabType);
            return UniTask.CompletedTask;
        }
    }
}
