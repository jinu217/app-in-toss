mergeInto(LibraryManager.library, {
  Haptics_Generate: function (typePtr) {
    try {
      var type = UTF8ToString(typePtr || 0);
      if (typeof window.AppsInToss_generateHaptic === 'function') {
        window.AppsInToss_generateHaptic(type);
        return;
      }

      if (navigator && navigator.vibrate) {
        navigator.vibrate(0);
        navigator.vibrate(50);
      }
    } catch (e) {
      console.warn('[HAPTIC] jslib error:', e);
    }
  }
});
