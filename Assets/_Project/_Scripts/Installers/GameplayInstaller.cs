using UnityEngine;
using Zenject;
using Meowdoku.Application;
using Meowdoku.Gameplay;

namespace Meowdoku.Runtime
{
    public sealed class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private BoardPresenter _boardPresenter;
        [SerializeField] private UIController _uiController;

        public override void InstallBindings()
        {
            _boardPresenter = ResolveSceneView(_boardPresenter);
            _uiController = ResolveSceneView(_uiController);
            Container.BindInstance(_boardPresenter);

            var levelSelectionService = Container.Resolve<ILevelSelectionService>();
            var currentLevel = levelSelectionService.GetCurrentLevel();

            Container.Bind<IGameplayScoreService>().To<GameplayScoreService>().AsSingle();
            Container.BindInstance(currentLevel);
            
            Container.BindInstance(_uiController).AsSingle();
            
            Container.BindInstance(new GameplayLevelContext(currentLevel, levelSelectionService.CurrentLevelIndex));
            Container.BindInterfacesAndSelfTo<GameController>().AsSingle().NonLazy();
        }

        private static T ResolveSceneView<T>(T view) where T : Component
        {
            return view != null
                ? view
                : FindFirstObjectByType<T>(FindObjectsInactive.Include);
        }
    }
}
