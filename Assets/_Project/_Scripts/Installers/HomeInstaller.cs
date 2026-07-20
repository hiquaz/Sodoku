using UnityEngine;
using Zenject;

namespace Meowdoku.Home
{
    public class HomeInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<HomeController>().AsSingle().NonLazy();
        }
    }

}
