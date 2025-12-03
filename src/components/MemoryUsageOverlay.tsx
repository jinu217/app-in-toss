import { memo, useEffect, useState } from 'react';
import './MemoryUsageOverlay.css';

type MemoryInfo = {
  usedJSHeapSize: number;
  totalJSHeapSize: number;
  jsHeapSizeLimit: number;
};

declare global {
  interface Performance {
    memory?: MemoryInfo;
  }
}

type MemoryUsageOverlayProps = {
  /** 메모리 정보 업데이트 주기 (ms) */
  updateInterval?: number;
};

const formatBytes = (bytes: number): string => {
  if (bytes === 0) return '0 B';
  const k = 1024;
  const sizes = ['B', 'KB', 'MB', 'GB'];
  const i = Math.floor(Math.log(bytes) / Math.log(k));
  return `${(bytes / Math.pow(k, i)).toFixed(1)} ${sizes[i]}`;
};

const getUsageClass = (usedPercent: number): string => {
  if (usedPercent >= 90) return 'memory-usage-overlay__value--danger';
  if (usedPercent >= 70) return 'memory-usage-overlay__value--warning';
  return '';
};

const MemoryUsageOverlay = memo<MemoryUsageOverlayProps>(({ updateInterval = 1000 }) => {
  const [memoryInfo, setMemoryInfo] = useState<MemoryInfo | null>(null);

  useEffect(() => {
    if (!performance.memory) {
      return;
    }

    const updateMemory = () => {
      if (performance.memory) {
        setMemoryInfo({
          usedJSHeapSize: performance.memory.usedJSHeapSize,
          totalJSHeapSize: performance.memory.totalJSHeapSize,
          jsHeapSizeLimit: performance.memory.jsHeapSizeLimit,
        });
      }
    };

    updateMemory();
    const intervalId = setInterval(updateMemory, updateInterval);

    return () => clearInterval(intervalId);
  }, [updateInterval]);

  if (!memoryInfo) {
    return null;
  }

  const usedPercent = memoryInfo.jsHeapSizeLimit > 0
    ? (memoryInfo.usedJSHeapSize / memoryInfo.jsHeapSizeLimit) * 100
    : 0;

  return (
    <div className="memory-usage-overlay">
      <div className="memory-usage-overlay__row">
        <span className="memory-usage-overlay__label">사용 중:</span>
        <span className={`memory-usage-overlay__value ${getUsageClass(usedPercent)}`}>
          {formatBytes(memoryInfo.usedJSHeapSize)}
        </span>
      </div>
      <div className="memory-usage-overlay__row">
        <span className="memory-usage-overlay__label">총 힙:</span>
        <span className="memory-usage-overlay__value">
          {formatBytes(memoryInfo.totalJSHeapSize)}
        </span>
      </div>
      <div className="memory-usage-overlay__row">
        <span className="memory-usage-overlay__label">한도:</span>
        <span className="memory-usage-overlay__value">
          {formatBytes(memoryInfo.jsHeapSizeLimit)}
        </span>
      </div>
    </div>
  );
});

MemoryUsageOverlay.displayName = 'MemoryUsageOverlay';

export default MemoryUsageOverlay;
