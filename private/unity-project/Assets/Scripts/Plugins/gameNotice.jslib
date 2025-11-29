mergeInto(LibraryManager.library, {
  GameNotice_Show: function() {
    if (window.showGameNotices) {
      window.showGameNotices();
    } else {
      console.warn('[GameNotice] showGameNotices is not available on window');
    }
  }
});
