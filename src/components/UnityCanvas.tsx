// src/UnityCanvas.tsx
import { useEffect } from 'react';
import { generateHapticFeedback } from '@apps-in-toss/web-framework';

const UnityCanvas = () => {
  useEffect(() => {
<<<<<<< HEAD
    /** ==============================
     * 🔌 HAPTIC BRIDGE 등록
     * (Unity .jslib → 여기로 연결됨)
     * ============================== */
    let lastAt = 0;
    const GAP_MS = 250;   // 최소 간격
    const VIBE_MS = 60;   // 웹 폴백 진동 길이

    window.AppsInToss_generateHaptic = async (type?: string) => {
      try {
        const now = Date.now();
        if (now - lastAt < GAP_MS) return; // 너무 빠른 중복 호출 방지
        lastAt = now;

        // 1️⃣ Toss SDK가 있으면 그걸로 실행
        const sdk =
          window.generateHapticFeedback ||
          window.AppsInToss?.generateHapticFeedback;
        if (typeof sdk === 'function') {
          await Promise.resolve(sdk({ type: type || 'tickWeak' }));
          return;
        }

        // 2️⃣ 폴백: 일반 웹 진동 (안드로이드 Chrome만)
        if (typeof navigator !== 'undefined' && navigator.vibrate) {
          navigator.vibrate(0);
          navigator.vibrate(VIBE_MS);
        } else {
          console.log('[HAPTIC] unavailable');
        }
      } catch (e) {
        console.warn('[HAPTIC] error:', e);
      }
    };

    /** ==============================
     * 🎮 Unity 로드
     * ============================== */
=======
    // Bind generateHapticFeedback to window for Unity to access
    // @ts-expect-error -- binding for Unity WebGL
    window.generateHapticFeedback = generateHapticFeedback;

>>>>>>> 99137266abcb794313c57e4e56da7fa5b8d59021
    const script = document.createElement('script');
    script.src = '/unity/Build/v1.0.2.loader.js';

    script.onload = () => {
      const canvas = document.createElement('canvas');
      canvas.id = 'unity-canvas';
      canvas.style.width = '100%';
      canvas.style.height = '100%';

      const container = document.getElementById('unity-container');
      if (!container) return;
      container.appendChild(canvas);
<<<<<<< HEAD

      // createUnityInstance는 loader.js에서 글로벌로 등록됨
      window
        .createUnityInstance(canvas, {
          dataUrl: '/unity/Build/app.data.br',
          frameworkUrl: '/unity/Build/app.framework.js.br',
          codeUrl: '/unity/Build/app.wasm.br',
=======
      // @ts-expect-error -- UnityLoader is loaded from the script
      window.createUnityInstance(canvas, {
          dataUrl: '/unity/Build/v1.0.2.data',
          frameworkUrl: '/unity/Build/v1.0.2.framework.js',
          codeUrl: '/unity/Build/v1.0.2.wasm',
>>>>>>> 99137266abcb794313c57e4e56da7fa5b8d59021
          streamingAssetsUrl: '/unity/StreamingAssets',
          companyName: '잘못온치킨',
          productName: '전기톱키우기',
          productVersion: '1.0.2',
      })
      .catch((err: unknown) => {
        console.error('Unity 인스턴스 생성 실패:', err);
      });
    };

    document.body.appendChild(script);

    /** 🔧 정리(cleanup) */
    return () => {
      document.body.removeChild(script);
<<<<<<< HEAD
      delete window.AppsInToss_generateHaptic;
=======
      // @ts-expect-error -- cleanup binding
      delete window.generateHapticFeedback;
>>>>>>> 99137266abcb794313c57e4e56da7fa5b8d59021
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
