using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
#if !UNITY_WEBGL && !UNITY_EDITOR
using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
#endif

namespace Meowdoku.Analytics
{
    public sealed class FirebaseManager : MonoBehaviour
    {
        private const int MaxQueuedEvents = 100;
        private static readonly Queue<Action> PendingEvents = new Queue<Action>();
        public static FirebaseManager Instance { get; private set; }
        public static bool IsReady { get; private set; }
        public event Action<bool> InitializationCompleted;

#if !UNITY_WEBGL && !UNITY_EDITOR
        private FirebaseApp firebaseApp;
#endif
        private bool isInitializing;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void CapydokuFirebaseInitialize();
        [DllImport("__Internal")]
        private static extern void CapydokuFirebaseLogEvent(string eventName, string parametersJson);
#endif

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }

        public void Initialize()
        {
            if (IsReady || isInitializing)
                return;
            isInitializing = true;

#if UNITY_WEBGL && !UNITY_EDITOR
            CapydokuFirebaseInitialize();
            CompleteInitialization();
#elif UNITY_EDITOR
            CompleteInitialization();
            Debug.Log("Firebase Analytics uses the JavaScript bridge in a WebGL build; Editor event upload is disabled.");
#else
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                isInitializing = false;
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError($"Firebase dependency check failed: {task.Exception}");
                    InitializationCompleted?.Invoke(false);
                    return;
                }
                if (task.Result != DependencyStatus.Available)
                {
                    Debug.LogError($"Could not resolve Firebase dependencies: {task.Result}");
                    InitializationCompleted?.Invoke(false);
                    return;
                }
                firebaseApp = FirebaseApp.DefaultInstance;
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                CompleteInitialization();
            });
#endif
        }

        public void LogEvent(string eventName, params AnalyticsParameter[] parameters)
        {
            if (string.IsNullOrWhiteSpace(eventName))
                return;
            Action logAction = () => SendEvent(eventName, parameters);
            if (IsReady)
                logAction();
            else
            {
                if (PendingEvents.Count >= MaxQueuedEvents)
                    PendingEvents.Dequeue();
                PendingEvents.Enqueue(logAction);
            }
        }

        private void SendEvent(string eventName, AnalyticsParameter[] parameters)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            CapydokuFirebaseLogEvent(eventName, JsonUtility.ToJson(new ParameterCollection(parameters)));
#elif UNITY_EDITOR
            Debug.Log($"[Analytics preview] {eventName}: {JsonUtility.ToJson(new ParameterCollection(parameters))}");
#else
            if (parameters == null || parameters.Length == 0)
            {
                FirebaseAnalytics.LogEvent(eventName);
                return;
            }
            var firebaseParameters = new Parameter[parameters.Length];
            for (var i = 0; i < parameters.Length; i++)
            {
                var parameter = parameters[i];
                firebaseParameters[i] = parameter.isString
                    ? new Parameter(parameter.name, parameter.stringValue)
                    : new Parameter(parameter.name, parameter.integerValue);
            }
            FirebaseAnalytics.LogEvent(eventName, firebaseParameters);
#endif
        }

        private void CompleteInitialization()
        {
            isInitializing = false;
            IsReady = true;
            while (PendingEvents.Count > 0)
                PendingEvents.Dequeue().Invoke();
            InitializationCompleted?.Invoke(true);
#if UNITY_WEBGL && !UNITY_EDITOR
            Debug.Log("Firebase Analytics WebGL bridge initialized; waiting for gtag.js.");
#elif UNITY_EDITOR
            Debug.Log("Firebase Analytics Editor preview initialized.");
#else
            Debug.Log("Firebase initialized successfully.");
#endif
        }

        private void OnDestroy()
        {
            if (Instance != this)
                return;
            Instance = null;
            IsReady = false;
#if !UNITY_WEBGL && !UNITY_EDITOR
            firebaseApp = null;
#endif
        }

        [Serializable]
        private sealed class ParameterCollection
        {
            public AnalyticsParameter[] parameters;
            public ParameterCollection(AnalyticsParameter[] parameters)
            {
                this.parameters = parameters ?? Array.Empty<AnalyticsParameter>();
            }
        }
    }
}
