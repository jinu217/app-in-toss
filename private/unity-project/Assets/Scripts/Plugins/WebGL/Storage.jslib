mergeInto(LibraryManager.library, {
  // LocalStorage에 데이터 저장
  SaveData: function (key, value) {
    var jsKey = UTF8ToString(key);
    var jsValue = UTF8ToString(value);
    window.localStorage.setItem(jsKey, jsValue);
  },

  // LocalStorage에서 데이터 불러오기
  LoadData: function (key) {
    var jsKey = UTF8ToString(key);
    var value = window.localStorage.getItem(jsKey);

    // 값이 없는 경우 null을 반환하면 C#에서 string.IsNullOrEmpty로 체크 가능
    if (value === null) {
      return null;
    }

    // C#으로 문자열을 반환하기 위해 메모리를 할당하고 복사
    var bufferSize = lengthBytesUTF8(value) + 1;
    var buffer = _malloc(bufferSize);
    stringToUTF8(value, buffer, bufferSize);
    return buffer; // C#은 이 포인터를 받아 문자열로 변환합니다.
  },
});
