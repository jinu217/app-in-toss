mergeInto(LibraryManager.library, {
  Haptics_Generate: function(typePtr) {
    var type = UTF8ToString(typePtr);
    
    if (window.generateHapticFeedback) {
      window.generateHapticFeedback({ type: type })
        .catch(function(err) {
          console.error('[Haptic] Error generating haptic feedback:', err);
        });
    } else {
      console.warn('[Haptic] generateHapticFeedback is not available on window');
    }
  }
});
