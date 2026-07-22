using Meowdoku.Runtime;
using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    private UserData _userData;
    public override void InstallBindings()
    {
        Application.targetFrameRate = 60;
        
        _userData = GameTool.LoadUserData();
        Container.BindInstance(_userData).AsSingle();
        Container.Bind<ILevelSelectionService>().To<LevelSelectionService>().AsSingle();
    }
}
