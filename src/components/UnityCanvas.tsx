// src/UnityCanvas.tsx
import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  generateHapticFeedback,
  submitGameCenterLeaderBoardScore,
  openGameCenterLeaderboard,
  GoogleAdMob,
  getUserKeyForGame,
} from '@apps-in-toss/web-framework';
import { useUnityAudioVisibility } from './useUnityAudioVisiblity';
import LoadingOverlay, { type LoadingPhase } from './LoadingOverlay';
import GameNotices from './GameNotices';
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
    showGameNotices?: () => void;
    WEBAudio?: {
      audioContext?: AudioContext;
    };
    getUserKeyForGame?: () => Promise<{ userKey: string } | undefined>;
    sendGameData?: (params: {
      userKey: string;
      dataType: string;
      dataValue: string;
    }) => Promise<void>;
    sendBulkGameData?: (params: {
      userKey: string;
      data: Record<string, number>;
    }) => Promise<void>;
    getGameData?: (userKey: string) => Promise<Record<string, number> | null>;
  }
}

const unityConfig: UnityInstanceConfig = {
  dataUrl: '/unity/Build/v1.4.1-dev.data.br',
  frameworkUrl: '/unity/Build/v1.4.1-dev.framework.js.br',
  codeUrl: '/unity/Build/v1.4.1-dev.wasm.br',
  streamingAssetsUrl: '/unity/StreamingAssets',
  companyName: '잘못온치킨',
  productName: '전기톱키우기',
  productVersion: '1.4.0',
};

const UNITY_LOADER_SRC = '/unity/Build/v1.4.1-dev.loader.js';

const UnityCanvas = ({ splashImageUrl, splashImageAlt }: UnityCanvasProps) => {
  const [phase, setPhase] = useState<LoadingPhase>('idle');
  const [progress, setProgress] = useState(0);
  const [retryToken, setRetryToken] = useState(0);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [isNoticesOpen, setIsNoticesOpen] = useState(false);
  useUnityAudioVisibility();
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

  const handleShowNotices = useCallback(() => {
    setIsNoticesOpen(true);
  }, []);

  const handleCloseNotices = useCallback(() => {
    setIsNoticesOpen(false);
  }, []);

  useEffect(() => {
    window.generateHapticFeedback = generateHapticFeedback;
    window.submitGameCenterLeaderBoardScore = submitGameCenterLeaderBoardScore;
    window.openGameCenterLeaderboard = openGameCenterLeaderboard;
    window.GoogleAdMob = GoogleAdMob;
    window.showGameNotices = handleShowNotices;

    // Network functions for game data synchronization
    // getUserKeyForGame: Retrieves a unique user identifier for the game
    // Uses the actual framework function to get the user key
    window.getUserKeyForGame = async () => {
      console.log('[Network] getUserKeyForGame called');

      const result = await getUserKeyForGame();

      if (!result) {
        console.warn('[Network] 지원하지 않는 앱 버전이에요.');
        return undefined;
      }

      if (result === 'INVALID_CATEGORY') {
        console.error('[Network] 게임 카테고리가 아닌 미니앱이에요.');
        return undefined;
      }

      if (result === 'ERROR') {
        console.error('[Network] 사용자 키 조회 중 오류가 발생했어요.');
        return undefined;
      }

      if (result.type === 'HASH') {
        console.log('[Network] 사용자 키 조회 성공');
        return { userKey: result.hash };
      }

      return undefined;
    };

    // API endpoint for game data
    const API_ENDPOINT = 'https://live.chainsaw-grow-up.bonobo.kr/api/data/ingame';

    // sendGameData: Sends individual game data to the server
    // Note: Runs silently in background without blocking game or showing errors
    window.sendGameData = async (params) => {
      try {
        await fetch(API_ENDPOINT, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify({
            userKey: params.userKey,
            dataType: params.dataType,
            dataValue: params.dataValue,
          }),
        });
      } catch {
        // Silently ignore errors - no feedback to user
      }
    };

    // sendBulkGameData: Sends multiple game data entries to the server
    // Note: Runs silently in background without blocking game or showing errors
    window.sendBulkGameData = async (params) => {
      try {
        await fetch(API_ENDPOINT, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify({
            userKey: params.userKey,
            data: params.data,
            isBulk: true,
          }),
        });
      } catch {
        // Silently ignore errors - no feedback to user
      }
    };

    // getGameData: Retrieves game data from the server
    // Returns the data object or null if request fails
    window.getGameData = async (userKey: string) => {
      try {
        const response = await fetch(`${API_ENDPOINT}?userKey=${encodeURIComponent(userKey)}`, {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
          },
        });
        if (!response.ok) {
          return null;
        }
        const data = await response.json();
        return data;
      } catch {
        // Silently ignore errors
        return null;
      }
    };

    return () => {
      delete window.generateHapticFeedback;
      delete window.submitGameCenterLeaderBoardScore;
      delete window.openGameCenterLeaderboard;
      delete window.GoogleAdMob;
      delete window.showGameNotices;
      delete window.getUserKeyForGame;
      delete window.sendGameData;
      delete window.sendBulkGameData;
      delete window.getGameData;
    };
  }, [handleShowNotices]);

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
        .then(() => {
          if (isCancelled) return;
          setProgress(1);
          setPhase('ready');
        })
        .catch((err: unknown) => {
          console.error('Unity 인스턴스 생성 실패:', err);
          handleError(
            err instanceof Error ? err.message : `Unity 인스턴스를 생성하는 중 오류가 발생했어요. ${err}`,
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
      <GameNotices isOpen={isNoticesOpen} onClose={handleCloseNotices} />
    </div>
  );
};

export default UnityCanvas;