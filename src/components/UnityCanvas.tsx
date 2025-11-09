// src/UnityCanvas.tsx
import { useEffect } from 'react';
import { generateHapticFeedback, submitGameCenterLeaderBoardScore, openGameCenterLeaderboard, GoogleAdMob } from '@apps-in-toss/web-framework';


const UnityCanvas = () => {
  useEffect(() => {
    // Bind generateHapticFeedback to window for Unity to access
    // @ts-expect-error -- binding for Unity WebGL
    window.generateHapticFeedback = generateHapticFeedback;
    // @ts-expect-error -- binding for Unity WebGL
    window.submitGameCenterLeaderBoardScore = submitGameCenterLeaderBoardScore;
    // @ts-expect-error -- binding for Unity WebGL
    window.openGameCenterLeaderboard = openGameCenterLeaderboard;
    // @ts-expect-error -- binding for Unity WebGL
    window.GoogleAdMob = GoogleAdMob;

    const script = document.createElement('script');
    script.src = '/unity/Build/v1.2.1-dev.loader.js';

    script.onload = () => {
      const canvas = document.createElement('canvas');
      canvas.id = 'unity-canvas';
      canvas.style.width = '100%';
      canvas.style.height = '100%';

      const container = document.getElementById('unity-container');
      if (!container) return;
      container.appendChild(canvas);
      // @ts-expect-error -- UnityLoader is loaded from the script
      window.createUnityInstance(canvas, {
          dataUrl: '/unity/Build/v1.2.1-dev.data',
          frameworkUrl: '/unity/Build/v1.2.1-dev.framework.js',
          codeUrl: '/unity/Build/v1.2.1-dev.wasm',
          streamingAssetsUrl: '/unity/StreamingAssets',
          companyName: '잘못온치킨',
          productName: '전기톱키우기',
          productVersion: '1.2.1-dev',
      })
      .catch((err: unknown) => {
        console.error('Unity 인스턴스 생성 실패:', err);
      });
    };

    document.body.appendChild(script);

    return () => {
      document.body.removeChild(script);
      // @ts-expect-error -- cleanup binding
      delete window.generateHapticFeedback;
      // @ts-expect-error -- cleanup binding
      delete window.submitGameCenterLeaderBoardScore;
      // @ts-expect-error -- cleanup binding
      delete window.openGameCenterLeaderboard;
      // @ts-expect-error -- cleanup binding
      delete window.GoogleAdMob;
    };
  }, []);

  return (
    <div
      id="unity-container"
      style={{ width: '100vw', height: '100vh', background: '#000' }}
    ></div>
  );
};

export default UnityCanvas;