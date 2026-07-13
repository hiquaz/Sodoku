using System;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Meowdoku.Runtime
{
    public class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private BoardPresenter _boardPresenter;

        private LevelAsset _currentLevelData;

        public override void InstallBindings()
        {
            Container.BindInstance(_boardPresenter);

            BindLevelData();

            Container.BindInterfacesAndSelfTo<GameController>().AsSingle().NonLazy();
        }

        private void BindLevelData()
        {
            LevelAsset[] levels = Resources.LoadAll<LevelAsset>("LevelData");
            if (levels == null || levels.Length == 0)
            {
                throw new Exception("No LevelAsset found in Resources/LevelData");
            }
            
            int currentLevelIndex = LoadCurrentLevelIndex();
            _currentLevelData = levels[Mathf.Clamp(currentLevelIndex, 0, levels.Length - 1)];
            Container.BindInstance(_currentLevelData);
        }

        private int LoadCurrentLevelIndex()
        {
            // TO DO Change this to UserData
            return PlayerPrefs.GetInt("CurrentLevelIndex", 1);
        }
    }
}