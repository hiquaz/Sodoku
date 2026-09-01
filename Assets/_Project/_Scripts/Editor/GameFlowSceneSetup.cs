using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Meowdoku.Runtime;
using Meowdoku.Gameplay;

namespace Meowdoku.Editor
{
    public static class GameFlowSceneSetup
    {
        private const string HomeScenePath = "Assets/_Project/Scenes/Home.unity";
        private const string GameplayScenePath = "Assets/_Project/Scenes/Sodoku.unity";

        [MenuItem("Meowdoku/Setup Game Flow Scenes")]
        public static void SetupGameFlowScenes()
        {
            SetupGameplayScene();
            SetupHomeScene();
            AssetDatabase.SaveAssets();
            Debug.Log("Meowdoku game flow scene setup completed.");
        }

        [MenuItem("Meowdoku/Setup Gameplay Scene")]
        public static void SetupGameplayScene()
        {
            var scene = EditorSceneManager.OpenScene(GameplayScenePath);
            var installer = FindObject<GameplayInstaller>("GameInstaller");
            if (installer == null)
                throw new InvalidOperationException("GameInstaller with GameplayInstaller component was not found.");

            var boardPresenter = FindObject<BoardPresenter>();
            var canvas = FindGameObject("Canvas");
            if (canvas == null)
                throw new InvalidOperationException("Canvas was not found in gameplay scene.");

            var gameplayView = GetOrAddComponent<GameplayView>(FindGameObject("GameplayUI") ?? canvas);
            var uiController = GetOrAddComponent<UIController>(canvas);
            var popupView = GetOrAddComponent<GameplayPopupView>(canvas);

            SetObject(installer, "_boardPresenter", boardPresenter);
            SetObject(installer, "_uiController", uiController);
            SetObject(uiController, "gameplayView", gameplayView);

            SetObject(gameplayView, "levelText", FindText("LevelText"));
            SetObject(gameplayView, "targetText", FindGameObject("TargetCounter")?.GetComponentInChildren<TMP_Text>(true));
            SetObject(gameplayView, "scoreText", FindGameObject("Text_Score")?.GetComponent<NumberCounterText>());
            SetObject(gameplayView, "comboText", FindObject<ComboText>());
            SetObject(gameplayView, "starProgress", FindObject<StarProgressDisplay>());
            SetObject(gameplayView, "comboSlider", FindGameObject("ComboTimerSlider")?.GetComponent<Slider>());
            SetObject(gameplayView, "hintCountText", FindText("Text"));
            SetObject(gameplayView, "settingButton", FindButton("ButtonSetting"));
            SetObject(gameplayView, "homeButton", FindButton("ButtonHome"));
            SetObject(gameplayView, "hintButton", FindButton("ButtonHint"));

            SetObject(popupView, "settingPopup", FindGameObject("PopupSetting"));
            SetObject(popupView, "completePopup", FindGameObject("LevelCompleted"));
            SetObject(popupView, "failPopup", FindGameObject("LevelFailed"));
            SetObject(popupView, "openSettingButton", FindButton("ButtonSetting"));
            SetObject(popupView, "closeSettingButton", FindButton("Button_Close"));
            SetObject(popupView, "homeButton", FindButton("Button_Home"));
            SetObject(popupView, "restartButton", FindButton("Button_Restart"));
            SetObject(popupView, "resumeButton", FindButton("Button_Resume"));
            SetObject(popupView, "nextButton", FindButton("Button_Next"));
            SetObject(popupView, "resultTitleText", FindText("Text_Title"));
            SetObject(popupView, "resultScoreText", FindText("Text_Score"));
            SetObject(popupView, "resultStarsText", FindText("Complete_Star"));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Gameplay scene game flow references assigned.");
        }

        [MenuItem("Meowdoku/Setup Home Scene")]
        public static void SetupHomeScene()
        {
            var scene = EditorSceneManager.OpenScene(HomeScenePath);
            var canvas = FindGameObject("Canvas");
            if (canvas == null)
                throw new InvalidOperationException("Canvas was not found in home scene.");

            var homeView = FindObject<Meowdoku.Home.HomeView>()
                ?? GetOrAddComponent<Meowdoku.Home.HomeView>(canvas);
            var uiController = FindObject<Meowdoku.Home.UIController>()
                ?? GetOrAddComponent<Meowdoku.Home.UIController>(canvas);
            var selectLevel = FindObject<Meowdoku.Home.SelectLevel>();
            var settingPopup = FindObject<SettingPopup>();

            SetObject(homeView, "continueButton", FindButton("ButtonContinue"));
            SetObject(homeView, "selectLevelButton", FindButton("ButtonPlay"));
            SetObject(homeView, "dailyPuzzleButton", FindButton("ButtonDaily"));
            SetObject(homeView, "currentLevelText", FindText("Text_CurrentLevel"));
            SetObject(homeView, "dailyTimeCounterText", FindText("Text_DailyTime"));
            SetObject(uiController, "homeView", homeView);
            SetObject(uiController, "selectLevel", selectLevel);
            SetObject(uiController, "settingPopup", settingPopup);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Home scene game flow references assigned.");
        }

        private static T GetOrAddComponent<T>(GameObject target) where T : Component
        {
            var component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static T FindObject<T>(string objectName = null) where T : Component
        {
            var objects = UnityEngine.Object.FindObjectsByType<T>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            if (string.IsNullOrEmpty(objectName))
                return objects.FirstOrDefault();

            return objects.FirstOrDefault(item => item.name == objectName);
        }

        private static GameObject FindGameObject(string objectName)
        {
            var transforms = UnityEngine.Object.FindObjectsByType<Transform>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            return transforms.FirstOrDefault(item => item.name == objectName)?.gameObject;
        }

        private static Button FindButton(string objectName)
            => FindGameObject(objectName)?.GetComponent<Button>();

        private static TMP_Text FindText(string objectName)
            => FindGameObject(objectName)?.GetComponent<TMP_Text>();

        private static void SetObject(UnityEngine.Object target, string propertyName, UnityEngine.Object value)
        {
            if (target == null || value == null)
                return;

            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"{target.name} does not have serialized field {propertyName}.");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }
}
