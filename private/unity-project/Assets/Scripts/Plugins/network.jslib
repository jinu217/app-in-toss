mergeInto(LibraryManager.library, {
  Network_GetUserKey: function(gameObjectNamePtr, callbackMethodPtr) {
    var gameObjectName = UTF8ToString(gameObjectNamePtr);
    var callbackMethod = UTF8ToString(callbackMethodPtr);
    
    if (window.getUserKeyForGame) {
      window.getUserKeyForGame()
        .then(function(result) {
          if (result && result.userKey) {
            SendMessage(gameObjectName, callbackMethod, 'success:' + result.userKey);
          } else {
            SendMessage(gameObjectName, callbackMethod, 'error:userKey not found');
          }
        })
        .catch(function(err) {
          SendMessage(gameObjectName, callbackMethod, 'error:' + err.toString());
        });
    } else {
      SendMessage(gameObjectName, callbackMethod, 'error:getUserKeyForGame not available');
    }
  },

  Network_SendData: function(userKeyPtr, dataTypePtr, dataValuePtr, gameObjectNamePtr, callbackMethodPtr) {
    var userKey = UTF8ToString(userKeyPtr);
    var dataType = UTF8ToString(dataTypePtr);
    var dataValue = UTF8ToString(dataValuePtr);
    var gameObjectName = UTF8ToString(gameObjectNamePtr);
    var callbackMethod = UTF8ToString(callbackMethodPtr);
    
    // Fire and forget - no blocking, no error feedback
    if (window.sendGameData) {
      window.sendGameData({
        userKey: userKey,
        dataType: dataType,
        dataValue: dataValue
      }).catch(function() {
        // Silently ignore errors
      });
    }
    
    // Always report success to Unity to prevent any blocking
    if (gameObjectName && callbackMethod) {
      SendMessage(gameObjectName, callbackMethod, 'success:' + dataType);
    }
  },

  Network_SendBulkData: function(userKeyPtr, dataJsonPtr, gameObjectNamePtr, callbackMethodPtr) {
    var userKey = UTF8ToString(userKeyPtr);
    var dataJson = UTF8ToString(dataJsonPtr);
    var gameObjectName = UTF8ToString(gameObjectNamePtr);
    var callbackMethod = UTF8ToString(callbackMethodPtr);
    
    var parsedData;
    try {
      parsedData = JSON.parse(dataJson);
    } catch (e) {
      // Silently ignore JSON parse errors, still report success to Unity
      if (gameObjectName && callbackMethod) {
        SendMessage(gameObjectName, callbackMethod, 'success:bulk');
      }
      return;
    }
    
    // Fire and forget - no blocking, no error feedback
    if (window.sendBulkGameData) {
      window.sendBulkGameData({
        userKey: userKey,
        data: parsedData
      }).catch(function() {
        // Silently ignore errors
      });
    }
    
    // Always report success to Unity to prevent any blocking
    if (gameObjectName && callbackMethod) {
      SendMessage(gameObjectName, callbackMethod, 'success:bulk');
    }
  },

  Network_GetData: function(userKeyPtr, gameObjectNamePtr, callbackMethodPtr) {
    var userKey = UTF8ToString(userKeyPtr);
    var gameObjectName = UTF8ToString(gameObjectNamePtr);
    var callbackMethod = UTF8ToString(callbackMethodPtr);
    
    if (window.getGameData) {
      window.getGameData(userKey)
        .then(function(data) {
          if (data) {
            SendMessage(gameObjectName, callbackMethod, 'success:' + JSON.stringify(data));
          } else {
            SendMessage(gameObjectName, callbackMethod, 'error:data not found');
          }
        })
        .catch(function(err) {
          SendMessage(gameObjectName, callbackMethod, 'error:' + err.toString());
        });
    } else {
      SendMessage(gameObjectName, callbackMethod, 'error:getGameData not available');
    }
  }
});
