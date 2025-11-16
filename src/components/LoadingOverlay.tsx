import { memo } from 'react';

export type LoadingPhase = 'idle' | 'downloading' | 'initializing' | 'ready' | 'error';

type LoadingOverlayProps = {
  phase: LoadingPhase;
  progress: number;
  splashImageUrl: string;
  splashImageAlt: string;
  errorMessage?: string | null;
  onRetry?: () => void;
};

const STATUS_COPY: Record<LoadingPhase, { title: string; description: string }> = {
  idle: {
    title: '게임을 준비하고 있어요',
    description: '필요한 모듈을 불러오고 환경을 세팅하고 있어요.',
  },
  downloading: {
    title: '게임 파일 다운로드 중',
    description: '빠르게 시작할 수 있도록 리소스를 불러오고 있어요.',
  },
  initializing: {
    title: 'Unity 인스턴스 생성 중',
    description: '엔진을 초기화하고 그래픽 파이프라인을 구성하는 중이에요.',
  },
  ready: {
    title: '곧 시작됩니다',
    description: '마지막 설정을 마무리하는 중이에요.',
  },
  error: {
    title: '로드에 실패했어요',
    description: '네트워크 상태를 확인한 뒤 다시 시도해주세요.',
  },
};

const LoadingOverlay = memo<LoadingOverlayProps>(
  ({ phase, progress, splashImageUrl, splashImageAlt, errorMessage, onRetry }) => {
    const progressPercent = Math.round(Math.min(Math.max(progress, 0), 1) * 100);
    const isHidden = phase === 'ready';
    const isError = phase === 'error';
    const { title, description } = STATUS_COPY[phase];

    return (
      <div
        className={`unity-landing-overlay${isHidden ? ' unity-landing-overlay--hidden' : ''}`}
        aria-hidden={isHidden}
      >
        <div className="unity-landing-overlay__card">
          {splashImageUrl ? (
            <img
              className="unity-landing-overlay__splash"
              src={splashImageUrl}
              alt={splashImageAlt}
              loading="lazy"
            />
          ) : null}

          <p className="unity-landing-overlay__title">{title}</p>
          <p className="unity-landing-overlay__description">
            {isError && errorMessage ? errorMessage : description}
          </p>

          <div className="unity-progress">
            <div className="unity-progress__summary">
              <span>{isError ? '예상 진행률' : '진행률'}</span>
              <span>{progressPercent}%</span>
            </div>
            <div
              className="unity-progress__track"
              role="progressbar"
              aria-valuenow={progressPercent}
              aria-valuemin={0}
              aria-valuemax={100}
            >
              <div className="unity-progress__value" style={{ width: `${progressPercent}%` }} />
            </div>
          </div>

          {isError ? (
            <button className="unity-button" type="button" onClick={onRetry}>
              다시 시도하기
            </button>
          ) : null}
        </div>
      </div>
    );
  },
);

LoadingOverlay.displayName = 'LoadingOverlay';

export default LoadingOverlay;
