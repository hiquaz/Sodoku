mergeInto(LibraryManager.library, {
  $CapydokuFirebase: {
    promise: null,
    initialize: function () {
      if (CapydokuFirebase.promise) return CapydokuFirebase.promise;
      var config = {
        apiKey: "AIzaSyBGZ40xFfgPdE0_piffx2GJIthHYUdZJcY",
        authDomain: "capydoku-242f8.firebaseapp.com",
        projectId: "capydoku-242f8",
        storageBucket: "capydoku-242f8.firebasestorage.app",
        messagingSenderId: "332796071536",
        appId: "1:332796071536:web:d8f3801c4d3730d27aeeb5",
        measurementId: "G-N0NLSQSB0L"
      };
      CapydokuFirebase.promise = Promise.all([
        import("https://www.gstatic.com/firebasejs/12.18.0/firebase-app.js"),
        import("https://www.gstatic.com/firebasejs/12.18.0/firebase-analytics.js")
      ]).then(function (modules) {
        var appModule = modules[0];
        var analyticsModule = modules[1];
        var app = appModule.getApps().length > 0 ? appModule.getApp() : appModule.initializeApp(config);
        return analyticsModule.isSupported().then(function (supported) {
          if (!supported) {
            console.warn("Firebase Analytics is not supported by this browser.");
            return null;
          }
          return { analytics: analyticsModule.getAnalytics(app), logEvent: analyticsModule.logEvent };
        });
      }).catch(function (error) {
        console.error("Firebase initialization failed:", error);
        return null;
      });
      return CapydokuFirebase.promise;
    }
  },
  CapydokuFirebaseInitialize__deps: ["$CapydokuFirebase"],
  CapydokuFirebaseInitialize: function () {
    CapydokuFirebase.initialize();
  },
  CapydokuFirebaseLogEvent__deps: ["$CapydokuFirebase"],
  CapydokuFirebaseLogEvent: function (eventNamePtr, parametersJsonPtr) {
    var eventName = UTF8ToString(eventNamePtr);
    var payload = JSON.parse(UTF8ToString(parametersJsonPtr));
    var eventParameters = {};
    (payload.parameters || []).forEach(function (parameter) {
      eventParameters[parameter.name] = parameter.isString ? parameter.stringValue : parameter.integerValue;
    });
    CapydokuFirebase.initialize().then(function (firebase) {
      if (firebase) firebase.logEvent(firebase.analytics, eventName, eventParameters);
    });
  }
});
