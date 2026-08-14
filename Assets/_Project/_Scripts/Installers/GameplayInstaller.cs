using UnityEngine;
using Zenject;
using Meowdoku.Application;
using Meowdoku.Gameplay;

namespace Meowdoku.Runtime
{
    public sealed class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private BoardPresenter _boardPresenter;
        [SerializeField] private HUDView _hudView;
        [SerializeField] private GameplayPopupView _popupView;

        [SerializeField] private UIController _uiController;

        public override void InstallBindings()
        {
            _boardPresenter = ResolveSceneView(_boardPresenter);
            _hudView = ResolveSceneView(_hudView);
            _popupView = ResolveSceneView(_popupView);
            Container.BindInstance(_boardPresenter);
            BindOptionalSceneView(_hudView);
            BindOptionalSceneView(_popupView);

            var levelSelectionService = Container.Resolve<ILevelSelectionService>();
            var currentLevel = levelSelectionService.GetCurrentLevel();

            Container.Bind<IGameplayScoreService>().To<GameplayScoreService>().AsSingle();
            Container.BindInstance(currentLevel);
            
            Container.BindInstance(_uiController).AsSingle();
            
            Container.BindInstance(new GameplayLevelContext(currentLevel, levelSelectionService.CurrentLevelIndex));
            Container.BindInterfacesAndSelfTo<GameControllerOld>().AsSingle().NonLazy();
        }

        private static T ResolveSceneView<T>(T view) where T : Component
        {
            return view != null
                ? view
                : FindFirstObjectByType<T>(FindObjectsInactive.Include);
        }

        private void BindOptionalSceneView<T>(T view) where T : Component
        {
            if (view != null)
                Container.BindInstance(view).AsSingle();
        }
    }
}
