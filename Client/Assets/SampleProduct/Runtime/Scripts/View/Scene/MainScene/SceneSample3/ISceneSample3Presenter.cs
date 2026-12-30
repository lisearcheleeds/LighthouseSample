using UnityEngine;

namespace SampleProduct.View.Scene.MainScene.SceneSample3
{
    public interface ISceneSample3Presenter
    {
        void Setup();
        void OnEnter();
        void ApplyChoiceData(int choiceData);
        void ApplyChoiceSprite(Sprite sprite);
        bool TryClickBackButton();
    }
}