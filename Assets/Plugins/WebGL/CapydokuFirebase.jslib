mergeInto(LibraryManager.library, {
  $CapydokuFirebase: {
    promise: null,
    measurementId: "G-N0NLSQSB0L",
    initialize: function () {
      if (CapydokuFirebase.promise) return CapydokuFirebase.promise;
      CapydokuFirebase.promise = new Promise(function (resolve) {
        window.dataLayer = window.dataLayer || [];
        window.gtag = window.gtag || function () { window.dataLayer.push(arguments); };
        window.gtag("js", new Date());
        window.gtag("config", CapydokuFirebase.measurementId, {
          send_page_view: false,
          debug_mode: true,
          cookie_flags: "SameSite=None;Secure"
        });

        var scriptId = "capydoku-gtag-script";
        if (document.getElementById(scriptId)) {
          resolve(true);
          return;
        }

        var script = document.createElement("script");
        script.id = scriptId;
        script.async = true;
        script.src = "https://www.googletagmanager.com/gtag/js?id=" +
          encodeURIComponent(CapydokuFirebase.measurementId);
        script.onload = function () {
          console.log("[Firebase Analytics] gtag.js loaded.");
          resolve(true);
        };
        script.onerror = function () {
          console.error("[Firebase Analytics] Could not load gtag.js. Check ad blockers, tracking protection, or the site's Content Security Policy.");
          resolve(false);
        };
        document.head.appendChild(script);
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
    var payload;
    try {
      payload = JSON.parse(UTF8ToString(parametersJsonPtr));
    } catch (error) {
      console.error("[Firebase Analytics] Invalid event parameters:", error);
      return;
    }
    var eventParameters = {};
    (payload.parameters || []).forEach(function (parameter) {
      eventParameters[parameter.name] = parameter.isString ? parameter.stringValue : parameter.integerValue;
    });
    CapydokuFirebase.initialize().then(function (ready) {
      if (!ready) return;
      eventParameters.send_to = CapydokuFirebase.measurementId;
      eventParameters.debug_mode = true;
      eventParameters.event_timeout = 5000;
      eventParameters.event_callback = function () {
        console.log("[Firebase Analytics] Event processed by gtag:", eventName);
      };
      window.gtag("event", eventName, eventParameters);
      console.log("[Firebase Analytics] Event queued for delivery:", eventName, eventParameters);
    });
  }
});
