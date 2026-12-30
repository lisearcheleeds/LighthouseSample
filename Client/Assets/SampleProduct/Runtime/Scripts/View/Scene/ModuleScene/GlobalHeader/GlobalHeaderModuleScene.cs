using System.Linq;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using LighthouseExtends.TextTable;
using SampleProduct.LighthouseGenerated;
using SampleProduct.View.Base;
using UnityEngine;

namespace SampleProduct.View.Scene.ModuleScene.GlobalHeader
{
    public class GlobalHeaderModuleScene : ProductCanvasModuleSceneBase
    {
        [SerializeField] GlobalHeaderView globalHeaderView;

        public override ModuleSceneId ModuleSceneId => SampleProductModuleSceneId.GlobalHeader;

        public void SetHeaderText(ITextData textValue)
        {
            globalHeaderView.SetText(textValue);
        }

        // A header that stays on screen is not animated.
        public override void ResetInAnimation(ISceneTransitionContext context)
        {
            if (!context.SceneTransitionDiff.ActivateSceneModuleIds.Contains(ModuleSceneId))
            {
                return;
            }

            base.ResetInAnimation(context);
        }

        protected override async UniTask InAnimation(ISceneTransitionContext context)
        {
            if (!context.SceneTransitionDiff.ActivateSceneModuleIds.Contains(ModuleSceneId))
            {
                return;
            }

            await base.InAnimation(context);
        }

        protected override async UniTask OutAnimation(ISceneTransitionContext context)
        {
            if (!context.SceneTransitionDiff.DeactivateSceneModuleIds.Contains(ModuleSceneId))
            {
                return;
            }

            await base.OutAnimation(context);
        }
    }
}
