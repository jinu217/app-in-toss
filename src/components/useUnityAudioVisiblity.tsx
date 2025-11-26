import { useEffect } from 'react';

export const useUnityAudioVisibility = () => {
  useEffect(() => {
    const handleVisibilityChange = () => {
      // 1. Unity AudioContext 존재 여부 방어 코드
      // window.WEBAudio는 Unity 로딩이 끝나야 생성됩니다.
      const audioCtx = window.WEBAudio?.audioContext;

      if (!audioCtx) {
        return;
      }

      // 2. 탭이 숨겨졌을 때 (Suspend)
      if (document.hidden) {
        if (audioCtx.state === 'running') {
          audioCtx.suspend().then(() => {
            console.log('[Unity Audio] Suspended due to background tab.');
          });
        }
      } 
      // 3. 탭이 다시 활성화되었을 때 (Resume)
      else {
        if (audioCtx.state === 'suspended') {
          audioCtx.resume().then(() => {
            console.log('[Unity Audio] Resumed.');
          });
        }
      }
    };

    // 이벤트 리스너 등록
    document.addEventListener('visibilitychange', handleVisibilityChange);

    // Cleanup: 컴포넌트 언마운트 시 리스너 제거 (메모리 누수 방지)
    return () => {
      document.removeEventListener('visibilitychange', handleVisibilityChange);
    };
  }, []);
};
