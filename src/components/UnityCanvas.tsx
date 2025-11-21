// src/UnityCanvas.tsx
import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  generateHapticFeedback,
  submitGameCenterLeaderBoardScore,
  openGameCenterLeaderboard,
  GoogleAdMob,
} from '@apps-in-toss/web-framework';

import LoadingOverlay, { type LoadingPhase } from './LoadingOverlay';
import defaultSplash from '../assets/splash-default.svg';
import './UnityCanvas.css';

type UnityCanvasProps = {
  /** 커스텀 스플래시 이미지 경로 */
  splashImageUrl?: string;
  /** 커스텀 스플래시 이미지 대체 텍스트 */
  splashImageAlt?: string;
};

type UnityInstanceConfig = {
  dataUrl: string;
  frameworkUrl: string;
  codeUrl: string;
  streamingAssetsUrl: string;
  companyName: string;
  productName: string;
  productVersion: string;
};

type UnityInstance = {
  SendMessage: (objectName: string, methodName: string, value?: string | number) => void;
};

declare global {
  interface Window {
    createUnityInstance?: (
      canvas: HTMLCanvasElement,
      config: UnityInstanceConfig,
      onProgress?: (progress: number) => void,
    ) => Promise<UnityInstance>;
    generateHapticFeedback?: typeof generateHapticFeedback;
    submitGameCenterLeaderBoardScore?: typeof submitGameCenterLeaderBoardScore;
    openGameCenterLeaderboard?: typeof openGameCenterLeaderboard;
    GoogleAdMob?: typeof GoogleAdMob;
  }
}

const unityConfig: UnityInstanceConfig = {
  dataUrl: '/unity/Build/v1.3.1-dev.data',
  frameworkUrl: '/unity/Build/v1.3.1-dev.framework.js',
  codeUrl: '/unity/Build/v1.3.1-dev.wasm',
  streamingAssetsUrl: '/unity/StreamingAssets',
  companyName: '잘못온치킨',
  productName: '전기톱키우기',
  productVersion: '1.3.1-dev',
};

const UNITY_LOADER_SRC = '/unity/Build/v1.3.1-dev.loader.js';

const UnityCanvas = ({ splashImageUrl, splashImageAlt }: UnityCanvasProps) => {
  const [phase, setPhase] = useState<LoadingPhase>('idle');
  const [progress, setProgress] = useState(0);
  const [retryToken, setRetryToken] = useState(0);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [unityInstance, setUnityInstance] = useState<UnityInstance | null>(null);

  const resolvedSplashImage = useMemo(() => {
    return splashImageUrl ?? import.meta.env.VITE_SPLASH_IMAGE_URL ?? defaultSplash;
  }, [splashImageUrl]);

  const resolvedSplashAlt =
    splashImageAlt ?? import.meta.env.VITE_SPLASH_IMAGE_ALT ?? '게임 스플래시 이미지';

  const handleRetry = useCallback(() => {
    setPhase('idle');
    setProgress(0);
    setErrorMessage(null);
    setRetryToken((value) => value + 1);
  }, []);

  // Background audio control: Mute audio when page goes to background
  useEffect(() => {
    if (!unityInstance) return;

    const handleVisibilityChange = () => {
      try {
        if (document.hidden) {
          // Page is in background - mute audio
          unityInstance.SendMessage('BGMManager', 'MuteAudio');
        } else {
          // Page is in foreground - unmute audio
          unityInstance.SendMessage('BGMManager', 'UnmuteAudio');
        }
      } catch (error) {
        console.warn('Failed to control background audio:', error);
      }
    };

    document.addEventListener('visibilitychange', handleVisibilityChange);

    return () => {
      document.removeEventListener('visibilitychange', handleVisibilityChange);
    };
  }, [unityInstance]);

  useEffect(() => {
    window.generateHapticFeedback = generateHapticFeedback;
    window.submitGameCenterLeaderBoardScore = submitGameCenterLeaderBoardScore;
    window.openGameCenterLeaderboard = openGameCenterLeaderboard;
    window.GoogleAdMob = GoogleAdMob;

    return () => {
      delete window.generateHapticFeedback;
      delete window.submitGameCenterLeaderBoardScore;
      delete window.openGameCenterLeaderboard;
      delete window.GoogleAdMob;
    };
  }, []);

  useEffect(() => {
    let isCancelled = false;

    setPhase('downloading');
    setProgress(0);
    setErrorMessage(null);

    const script = document.createElement('script');
    script.src = UNITY_LOADER_SRC;
    script.async = true;
    script.dataset.unityLoader = 'true';

    const handleError = (message: string) => {
      if (isCancelled) return;
      setPhase('error');
      setErrorMessage(message);
    };

    script.onload = () => {
      if (isCancelled) {
        return;
      }

      const wrapper = document.getElementById('unity-canvas-wrapper');
      if (!wrapper) {
        handleError('Unity 캔버스 컨테이너를 찾을 수 없어요.');
        return;
      }

      wrapper.innerHTML = '';

      const canvas = document.createElement('canvas');
      canvas.id = 'unity-canvas';
      canvas.style.width = '100%';
      canvas.style.height = '100%';
      wrapper.appendChild(canvas);

      const handleUnityProgress = (value: number) => {
        if (isCancelled) return;
        const normalized = Number.isFinite(value) ? Math.min(Math.max(value, 0), 1) : 0;
        setProgress(normalized);

        if (normalized >= 1) {
          return;
        }
        setPhase(normalized < 0.9 ? 'downloading' : 'initializing');
      };

      if (!window.createUnityInstance) {
        handleError('Unity 로더를 초기화할 수 없어요.');
        return;
      }

      window
        .createUnityInstance(canvas, unityConfig, handleUnityProgress)
        .then((instance) => {
          if (isCancelled) return;
          setUnityInstance(instance);
          setProgress(1);
          setPhase('ready');
        })
        .catch((err: unknown) => {
          console.error('Unity 인스턴스 생성 실패:', err);
          handleError(
            err instanceof Error ? err.message : 'Unity 인스턴스를 생성하는 중 오류가 발생했어요.',
          );
        });
    };

    script.onerror = () => {
      handleError('Unity 로더 스크립트를 불러오지 못했어요. 네트워크 상태를 확인해주세요.');
    };

    document.body.appendChild(script);

    return () => {
      isCancelled = true;
      script.remove();
    };
  }, [retryToken]);

  return (
    <div id="unity-container" className="unity-shell">
      <div id="unity-canvas-wrapper" className="unity-canvas-wrapper" />
      <LoadingOverlay
        phase={phase}
        progress={progress}
        splashImageUrl={resolvedSplashImage}
        splashImageAlt={resolvedSplashAlt}
        errorMessage={errorMessage}
        onRetry={handleRetry}
      />
    </div>
  );
};

export default UnityCanvas;