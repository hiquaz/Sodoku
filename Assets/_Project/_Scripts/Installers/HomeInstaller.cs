using UnityEngine;
using Zenject;

namespace Meowdoku.Home
{
    public class HomeInstaller : MonoInstaller
    {
        [SerializeField] private HomeView homeView;
        [SerializeField] private SelectLevel selectLevel;
        [SerializeField] private UIController uiController;

        public override void InstallBindings()
        {
            homeView = ResolveSceneView(homeView);
            selectLevel = ResolveSceneView(selectLevel);
            uiController = ResolveSceneView(uiController);

            BindRequiredSceneView(homeView);
            BindRequiredSceneView(selectLevel);
            BindRequiredSceneView(uiController);

            Container.BindInterfacesAndSelfTo<HomeController>().AsSingle().NonLazy();
        }

        private void BindRequiredSceneView<T>(T view) where T : Component
        {
            if (view == null)
                throw new System.InvalidOperationException($"Home scene is missing {typeof(T).Name}.");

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
