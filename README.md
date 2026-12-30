# Lighthouse Sample

A Unity application framework providing a structured scene management system, dialog stack, and a set of extensible runtime modules — built on [VContainer](https://github.com/hadashiA/VContainer) and [UniTask](https://github.com/Cysharp/UniTask).

---

## Repository

| Repository | Description |
|---|---|
| [Lighthouse](https://github.com/lisearcheleeds/Lighthouse) | Unity Architecture Framework |
| [LighthouseSample](https://github.com/lisearcheleeds/LighthouseSample) | Sample project demonstrating framework usage |
| [LighthouseQuickPackage](https://github.com/lisearcheleeds/LighthouseQuickPackage) | A pre-configured, empty project |

---

## WebGL Demonstration
https://lisearcheleeds.github.io/LighthouseSample/

---

## Where to Find What

Open the folder `Client` with Unity and press Play. The app starts from `Launcher.unity`, whichever scene is open. The paths are relative to `Client/Assets/SampleProduct/Runtime/Scripts`.

| Topic | Where |
|---|---|
| Launch, reboot, reaction to a failed transition | `Core/LaunchProcess.cs`, `Core/ProductSceneManager.cs` |
| DI registration of all packages | `Core/ProductLifetimeScope.cs` |
| Scene groups and module scenes | `Core/SceneGroupProvider.cs` |
| Cross transition | `HomePresenter.cs` |
| Transition data, redirect to another scene | `SceneSample3Scene.cs` |
| Save the state of a scene and restore it on the way back | `SampleTopScene.cs` |
| Animations of scenes and dialogs | `ProductCanvasMainSceneBase.cs`, `ProductScreenStackBase.cs`, `GlobalHeaderModuleScene.cs` |
| Assets that are released with their scene | `ProductCanvasMainSceneBase.cs`, `SceneSample3Scene.cs` |
| Dialogs, also on top of each other | `View/Scene/MainScene/SampleTop/DialogSample1Dialog` |
| Input layers | `Input/Layer`, `ProductCanvasMainSceneBase.cs`, `ProductScreenStackBase.cs` |
| Languages, fonts, texts | `HomePresenter.cs`, `Infrastructure/AssetLoader/ProductAssetLoader.cs` |

---

## Author

**Lise** — [GitHub](https://github.com/lisearcheleeds) / [X](https://x.com/archeleeds)

---

## License

This project is licensed under the [MIT License](LICENSE).
