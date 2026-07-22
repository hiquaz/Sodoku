using UnityEngine;
using Zenject;

namespace Meowdoku.Home
{
    public class HomeInstaller : MonoInstaller
    {
        [SerializeField] private HomeView _homeView;
        [SerializeField] private SelectLevel _selectLevel;
        [SerializeField] private UIController _uiController;

        public override void InstallBindings()
        {
            _homeView = ResolveSceneView(_homeView);
            _selectLevel = ResolveSceneView(_selectLevel);
            _uiController = ResolveSceneView(_uiController);

            BindOptionalSceneView(_homeView);
            BindOptionalSceneView(_selectLevel);
            BindOptionalSceneView(_uiController);

            Container.BindInterfacesAndSelfTo<HomeController>().AsSingle().NonLazy();
        }

        private void BindOptionalSceneView<T>(T view) where T : Component
        {
            if (view != null)
                Container.BindInstance(view).AsSingle();
        }

        private static T ResolveSceneView<T>(T view) where T : Component
        {
            return view != null
                ? view
                : FindFirstObjectByType<T>(FindObjectsInactive.Include);
        }
    }
}
