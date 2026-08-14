using UnityEngine;
using Zenject;

namespace Meowdoku.Home
{
    public class HomeInstaller : MonoInstaller
    {
        [SerializeField] private HomeViewOld homeViewOld;
        [SerializeField] private SelectLevelOld selectLevelOld;
        [SerializeField] private UIControllerOld uiControllerOld;

        public override void InstallBindings()
        {
            homeViewOld = ResolveSceneView(homeViewOld);
            selectLevelOld = ResolveSceneView(selectLevelOld);
            uiControllerOld = ResolveSceneView(uiControllerOld);

            BindOptionalSceneView(homeViewOld);
            BindOptionalSceneView(selectLevelOld);
            BindOptionalSceneView(uiControllerOld);

            Container.BindInterfacesAndSelfTo<HomeControllerOld>().AsSingle().NonLazy();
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
