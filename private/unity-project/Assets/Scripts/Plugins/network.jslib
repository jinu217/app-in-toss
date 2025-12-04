mergeInto(LibraryManager.library, {
  Network_GetUserKey: function(gameObjectNamePtr, callbackMethodPtr) {
    var gameObjectName = UTF8ToString(gameObjectNamePtr);
    var callbackMethod = UTF8ToString(callbackMethodPtr);
    
    if (window.getUserKeyForGame) {
      window.getUserKeyForGame()
        .then(function(result) {
          if (result && result.userKey) {
            console.log('[Network] User key retrieved successfully');
            SendMessage(gameObjectName, callbackMethod, 'success:' + result.userKey);
          } else {
            console.warn('[Network] User key not found in response');
            SendMessage(gameObjectName, callbackMethod, 'error:userKey not found');
          }
        })
        .catch(function(err) {
          console.error('[Network] Error getting user key:', err);
          SendMessage(gameObjectName, callbackMethod, 'error:' + err.toString());
        });
    } else {
      console.warn('[Network] getUserKeyForGame is not available on window');
      SendMessage(gameObjectName, callbackMethod, 'error:getUserKeyForGame not available');
    }
  },

  Network_SendData: function(userKeyPtr, dataTypePtr, dataValuePtr, gameObjectNamePtr, callbackMethodPtr) {
    var userKey = UTF8ToString(userKeyPtr);
    var dataType = UTF8ToString(dataTypePtr);
    var dataValue = UTF8ToString(dataValuePtr);
    var gameObjectName = UTF8ToString(gameObjectNamePtr);
    var callbackMethod = UTF8ToString(callbackMethodPtr);
    
    if (window.sendGameData) {
      window.sendGameData({
        userKey: userKey,
        dataType: dataType,
        dataValue: dataValue
      })
        .then(function(result) {
          console.log('[Network] Data sent successfully:', dataType);
          if (gameObjectName && callbackMethod) {
            SendMessage(gameObjectName, callbackMethod, 'success:' + dataType);
          }
        })
        .catch(function(err) {
          console.error('[Network] Error sending data:', err);
          if (gameObjectName && callbackMethod) {
            SendMessage(gameObjectName, callbackMethod, 'error:' + err.toString());
          }
        });
    } else {
      console.warn('[Network] sendGameData is not available on window');
      if (gameObjectName && callbackMethod) {
        SendMessage(gameObjectName, callbackMethod, 'error:sendGameData not available');
      }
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
      console.error('[Network] Error parsing data JSON:', e);
      if (gameObjectName && callbackMethod) {
        SendMessage(gameObjectName, callbackMethod, 'error:JSON parse error');
      }
      return;
    }
    
    if (window.sendBulkGameData) {
      window.sendBulkGameData({
        userKey: userKey,
        data: parsedData
      })
        .then(function(result) {
          console.log('[Network] Bulk data sent successfully');
          if (gameObjectName && callbackMethod) {
            SendMessage(gameObjectName, callbackMethod, 'success:bulk');
          }
        })
        .catch(function(err) {
          console.error('[Network] Error sending bulk data:', err);
          if (gameObjectName && callbackMethod) {
            SendMessage(gameObjectName, callbackMethod, 'error:' + err.toString());
          }
        });
    } else {
      console.warn('[Network] sendBulkGameData is not available on window');
      if (gameObjectName && callbackMethod) {
        SendMessage(gameObjectName, callbackMethod, 'error:sendBulkGameData not available');
      }
    }
  }
});
