// src/UnityCanvas.tsx
import { useEffect, useState, useCallback } from 'react';
import GameNotices from './GameNotices';

declare global {
  interface Window {
    createUnityInstance: (
      canvas: HTMLCanvasElement,
      config: {
        dataUrl: string;
        frameworkUrl: string;
        codeUrl: string;
        streamingAssetsUrl: string;
        companyName: string;
        productName: string;
        productVersion: string;
      }
    ) => Promise<unknown>;
    showGameNotices?: () => void;
  }
}

const UnityCanvas = () => {
  const [isNoticesOpen, setIsNoticesOpen] = useState(false);

  const handleShowNotices = useCallback(() => {
    setIsNoticesOpen(true);
  }, []);

  const handleCloseNotices = useCallback(() => {
    setIsNoticesOpen(false);
  }, []);

  useEffect(() => {
    window.showGameNotices = handleShowNotices;

    return () => {
      delete window.showGameNotices;
    };
  }, [handleShowNotices]);

  useEffect(() => {
    const script = document.createElement('script');
    script.src = '/unity/Build/test.loader.js';

    script.onload = () => {
      const canvas = document.createElement('canvas');
      canvas.id = 'unity-canvas';
      canvas.style.width = '100%';
      canvas.style.height = '100%';

      const container = document.getElementById('unity-container');
      if (!container) return;
      container.appendChild(canvas);

      window
        .createUnityInstance(canvas, {
          dataUrl: '/unity/Build/test.data.br',
          frameworkUrl: '/unity/Build/test.framework.js.br',
          codeUrl: '/unity/Build/test.wasm.br',
          streamingAssetsUrl: '/unity/StreamingAssets',
          companyName: 'MyCompany',
          productName: 'MyGame',
          productVersion: '1.0',
        })
        .catch((err: unknown) => {
          console.error('Unity 인스턴스 생성 실패:', err);
        });
    };

    document.body.appendChild(script);

    return () => {
      document.body.removeChild(script);
    };
  }, []);

  return (
    <div
      id="unity-container"
      style={{ width: '100vw', height: '100vh', background: '#000' }}
    >
      <GameNotices isOpen={isNoticesOpen} onClose={handleCloseNotices} />
    </div>
  );
};

export default UnityCanvas;