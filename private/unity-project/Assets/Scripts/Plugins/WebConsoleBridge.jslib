mergeInto(LibraryManager.library, {
  AIT_InstallWebConsole: function (goPtr, methodPtr) {
    var goName = UTF8ToString(goPtr);
    var methodName = UTF8ToString(methodPtr);

    if (typeof window.__aitConsoleForwarderInstalled !== "undefined") {
      return;
    }

    var levels = ["log", "info", "warn", "error", "debug"];
    var originals = {};

    function safeArg(arg) {
      if (typeof arg === "undefined") return "undefined";
      if (arg === null) return "null";
      if (typeof arg === "string") return arg;
      if (typeof arg === "number" || typeof arg === "boolean")
        return String(arg);
      if (arg instanceof Error) {
        return arg.stack || arg.message;
      }
      try {
        return JSON.stringify(arg);
      } catch (err) {
        try {
          return String(arg);
        } catch (stringErr) {
          return "[object]";
        }
      }
    }

    function forward(level, argsLike) {
      var argsArray = Array.prototype.slice.call(argsLike).map(safeArg);
      var payload = JSON.stringify({
        level: level,
        args: argsArray,
        ts: Date.now(),
      });

      try {
        SendMessage(goName, methodName, payload);
      } catch (err) {
        // ignore delivery errors
      }
    }

    levels.forEach(function (level) {
      var original = console[level]
        ? console[level].bind(console)
        : console.log.bind(console);
      originals[level] = original;
      console[level] = function () {
        forward(level, arguments);
        original.apply(console, arguments);
      };
    });

    window.__aitConsoleForwarderInstalled = true;
    window.__aitConsoleForwarderRestore = function () {
      levels.forEach(function (level) {
        if (originals[level]) {
          console[level] = originals[level];
        }
      });
      delete window.__aitConsoleForwarderInstalled;
      delete window.__aitConsoleForwarderRestore;
    };
  },
});
