mergeInto(LibraryManager.library, {
  Leaderboard_SubmitScore: function(scorePtr) {
    var score = UTF8ToString(scorePtr);
    
    if (window.submitGameCenterLeaderBoardScore) {
      window.submitGameCenterLeaderBoardScore({ score: score })
        .then(function(result) {
          if (result) {
            console.log('[Leaderboard] Score submitted:', result.statusCode);
          } else {
            console.warn('[Leaderboard] Score submission not supported');
          }
        })
        .catch(function(err) {
          console.error('[Leaderboard] Error submitting score:', err);
        });
    } else {
      console.warn('[Leaderboard] submitGameCenterLeaderBoardScore is not available on window');
    }
  },

  Leaderboard_Open: function() {
    if (window.openGameCenterLeaderboard) {
      window.openGameCenterLeaderboard()
        .catch(function(err) {
          console.error('[Leaderboard] Error opening leaderboard:', err);
        });
    } else {
      console.warn('[Leaderboard] openGameCenterLeaderboard is not available on window');
    }
  }
});
