import { memo, useState, useEffect, useCallback, useRef } from 'react';
import './GameNotices.css';

type Notice = {
  id: string;
  title: string;
  authorName: string;
  createdAt: string;
  publishedAt: string;
};

type NoticeDetail = {
  id: string;
  title: string;
  authorName: string;
  content: string;
  mediaUrls: string[];
  createdAt: string;
  publishedAt: string;
};

type NoticesResponse = {
  notices: Notice[];
  pagination: {
    page: number;
    limit: number;
    total: number;
    totalPages: number;
  };
};

type GameNoticesProps = {
  isOpen: boolean;
  onClose: () => void;
};

const NOTICES_API_URL = 'https://live.chainsaw-grow-up.bonobo.kr/api/notices';
const LIMIT = 10;

const GameNotices = memo<GameNoticesProps>(({ isOpen, onClose }) => {
  const [notices, setNotices] = useState<Notice[]>([]);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [selectedNoticeId, setSelectedNoticeId] = useState<string | null>(null);
  const [noticeDetail, setNoticeDetail] = useState<NoticeDetail | null>(null);
  const [isDetailLoading, setIsDetailLoading] = useState(false);
  const [detailError, setDetailError] = useState<string | null>(null);
  const [viewerImageUrl, setViewerImageUrl] = useState<string | null>(null);
  const [imageScale, setImageScale] = useState(1);
  const [imagePosition, setImagePosition] = useState({ x: 0, y: 0 });
  const contentRef = useRef<HTMLDivElement>(null);
  const imageRef = useRef<HTMLImageElement>(null);
  const lastTouchDistanceRef = useRef<number | null>(null);
  const lastTouchPositionRef = useRef<{ x: number; y: number } | null>(null);
  const isPanningRef = useRef(false);

  const fetchNotices = useCallback(async (pageNum: number) => {
    setIsLoading(true);
    setError(null);
    try {
      const response = await fetch(`${NOTICES_API_URL}?page=${pageNum}&limit=${LIMIT}`);
      if (!response.ok) {
        throw new Error('공지사항을 불러오는데 실패했어요.');
      }
      const data: NoticesResponse = await response.json();
      setNotices(data.notices);
      setTotalPages(data.pagination.totalPages);
    } catch (err) {
      setError(err instanceof Error ? err.message : '알 수 없는 오류가 발생했어요.');
    } finally {
      setIsLoading(false);
    }
  }, []);

  const fetchNoticeDetail = useCallback(async (noticeId: string) => {
    setIsDetailLoading(true);
    setDetailError(null);
    try {
      const response = await fetch(`${NOTICES_API_URL}/${noticeId}`);
      if (!response.ok) {
        throw new Error('공지사항 상세 내용을 불러오는데 실패했어요.');
      }
      const data: NoticeDetail = await response.json();
      setNoticeDetail(data);
    } catch (err) {
      setDetailError(err instanceof Error ? err.message : '알 수 없는 오류가 발생했어요.');
    } finally {
      setIsDetailLoading(false);
    }
  }, []);

  useEffect(() => {
    if (isOpen) {
      fetchNotices(page);
    }
  }, [isOpen, page, fetchNotices]);

  const handlePrevPage = useCallback(() => {
    if (page > 1) {
      setPage(page - 1);
    }
  }, [page]);

  const handleNextPage = useCallback(() => {
    if (page < totalPages) {
      setPage(page + 1);
    }
  }, [page, totalPages]);

  const handleNoticeClick = useCallback((noticeId: string) => {
    setSelectedNoticeId(noticeId);
    fetchNoticeDetail(noticeId);
  }, [fetchNoticeDetail]);

  const handleBackToList = useCallback(() => {
    setSelectedNoticeId(null);
    setNoticeDetail(null);
    setDetailError(null);
  }, []);

  const handleImageClick = useCallback((imageUrl: string) => {
    setViewerImageUrl(imageUrl);
    setImageScale(1);
    setImagePosition({ x: 0, y: 0 });
  }, []);

  // Close image viewer and return to notice detail (not close entire modal)
  const handleCloseImageViewer = useCallback(() => {
    setViewerImageUrl(null);
    setImageScale(1);
    setImagePosition({ x: 0, y: 0 });
    lastTouchDistanceRef.current = null;
    lastTouchPositionRef.current = null;
    isPanningRef.current = false;
  }, []);

  // Common reset function for closing the modal
  const resetAndClose = useCallback(() => {
    setSelectedNoticeId(null);
    setNoticeDetail(null);
    setDetailError(null);
    setPage(1);
    onClose();
  }, [onClose]);

  // Handle overlay close - reset to list and page 1
  const handleOverlayClose = resetAndClose;

  // Handle close button click - reset to list and page 1
  const handleCloseButtonClick = resetAndClose;

  // Handle pinch-to-zoom and pan for image viewer
  const handleImageTouchStart = useCallback((e: React.TouchEvent) => {
    if (e.touches.length === 2) {
      // Pinch zoom start
      e.preventDefault();
      const touch1 = e.touches[0];
      const touch2 = e.touches[1];
      const distance = Math.hypot(touch2.clientX - touch1.clientX, touch2.clientY - touch1.clientY);
      lastTouchDistanceRef.current = distance;
      isPanningRef.current = false;
    } else if (e.touches.length === 1 && imageScale > 1) {
      // Single touch pan start - only when zoomed in
      e.preventDefault();
      const touch = e.touches[0];
      lastTouchPositionRef.current = { x: touch.clientX, y: touch.clientY };
      isPanningRef.current = true;
    }
  }, [imageScale]);

  const handleImageTouchMove = useCallback((e: React.TouchEvent) => {
    if (e.touches.length === 2 && lastTouchDistanceRef.current !== null) {
      // Pinch zoom
      e.preventDefault();
      const touch1 = e.touches[0];
      const touch2 = e.touches[1];
      const distance = Math.hypot(touch2.clientX - touch1.clientX, touch2.clientY - touch1.clientY);
      const scaleChange = distance / lastTouchDistanceRef.current;
      setImageScale((prevScale) => Math.min(Math.max(prevScale * scaleChange, 0.5), 5));
      lastTouchDistanceRef.current = distance;
    } else if (e.touches.length === 1 && isPanningRef.current && lastTouchPositionRef.current !== null) {
      // Single touch pan with boundary constraints
      e.preventDefault();
      const touch = e.touches[0];
      const deltaX = touch.clientX - lastTouchPositionRef.current.x;
      const deltaY = touch.clientY - lastTouchPositionRef.current.y;
      
      // Calculate max pan distance based on scale (allow panning proportional to zoom level)
      const maxPan = Math.max(0, (imageScale - 1) * 300);
      
      setImagePosition((prev) => ({
        x: Math.max(-maxPan, Math.min(maxPan, prev.x + deltaX)),
        y: Math.max(-maxPan, Math.min(maxPan, prev.y + deltaY)),
      }));
      lastTouchPositionRef.current = { x: touch.clientX, y: touch.clientY };
    }
  }, [imageScale]);

  const handleImageTouchEnd = useCallback(() => {
    lastTouchDistanceRef.current = null;
    lastTouchPositionRef.current = null;
    isPanningRef.current = false;
  }, []);

  useEffect(() => {
    if (!contentRef.current || !noticeDetail) return;

    const images = contentRef.current.querySelectorAll('img');
    const handleClick = (e: Event) => {
      const target = e.target;
      if (target instanceof HTMLImageElement && target.src) {
        handleImageClick(target.src);
      }
    };

    images.forEach((img) => {
      img.style.cursor = 'zoom-in';
      img.addEventListener('click', handleClick);
    });

    return () => {
      images.forEach((img) => {
        img.removeEventListener('click', handleClick);
      });
    };
  }, [noticeDetail, handleImageClick]);

  useEffect(() => {
    if (!viewerImageUrl) return;

    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') {
        handleCloseImageViewer();
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    return () => {
      document.removeEventListener('keydown', handleKeyDown);
    };
  }, [viewerImageUrl, handleCloseImageViewer]);

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('ko-KR', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  if (!isOpen) {
    return null;
  }

  return (
    <div className="game-notices-overlay" onClick={handleOverlayClose}>
      <div className="game-notices-modal" onClick={(e) => e.stopPropagation()}>
        <div className="game-notices-header">
          {selectedNoticeId ? (
            <button className="game-notices-back" onClick={handleBackToList} aria-label="뒤로">
              ←
            </button>
          ) : null}
          <h2 className="game-notices-title">
            {selectedNoticeId && noticeDetail ? noticeDetail.title : '공지사항'}
          </h2>
          <button className="game-notices-close" onClick={handleCloseButtonClick} aria-label="닫기">
            ✕
          </button>
        </div>

        <div className="game-notices-content">
          {selectedNoticeId ? (
            <>
              {isDetailLoading && <p className="game-notices-loading">불러오는 중...</p>}
              {detailError && <p className="game-notices-error">{detailError}</p>}
              {!isDetailLoading && !detailError && noticeDetail && (
                <div className="game-notices-detail">
                  <div className="game-notices-detail-meta">
                    <span className="game-notices-item-author">{noticeDetail.authorName}</span>
                    <span className="game-notices-item-date">{formatDate(noticeDetail.createdAt)}</span>
                  </div>
                  {/* Content is HTML from trusted internal API - sanitization handled server-side */}
                  <div 
                    ref={contentRef}
                    className="game-notices-detail-content"
                    dangerouslySetInnerHTML={{ __html: noticeDetail.content }}
                  />
                </div>
              )}
            </>
          ) : (
            <>
              {isLoading && <p className="game-notices-loading">불러오는 중...</p>}
              {error && <p className="game-notices-error">{error}</p>}
              {!isLoading && !error && notices.length === 0 && (
                <p className="game-notices-empty">공지사항이 없어요.</p>
              )}
              {!isLoading && !error && notices.length > 0 && (
                <ul className="game-notices-list">
                  {notices.map((notice) => (
                    <li 
                      key={notice.id} 
                      className="game-notices-item"
                      onClick={() => handleNoticeClick(notice.id)}
                    >
                      <p className="game-notices-item-title">{notice.title}</p>
                      <div className="game-notices-item-meta">
                        <span className="game-notices-item-author">{notice.authorName}</span>
                        <span className="game-notices-item-date">{formatDate(notice.createdAt)}</span>
                      </div>
                    </li>
                  ))}
                </ul>
              )}
            </>
          )}
        </div>

        {!selectedNoticeId && totalPages > 1 && (
          <div className="game-notices-pagination">
            <button
              className="game-notices-page-btn"
              onClick={handlePrevPage}
              disabled={page <= 1}
            >
              이전
            </button>
            <span className="game-notices-page-info">
              {page} / {totalPages}
            </span>
            <button
              className="game-notices-page-btn"
              onClick={handleNextPage}
              disabled={page >= totalPages}
            >
              다음
            </button>
          </div>
        )}
      </div>

      {viewerImageUrl && (
        <div className="game-notices-image-viewer" onClick={(e) => { e.stopPropagation(); handleCloseImageViewer(); }}>
          <button className="game-notices-image-viewer-close" aria-label="닫기">
            ✕
          </button>
          <img 
            ref={imageRef}
            src={viewerImageUrl} 
            alt="확대된 이미지" 
            className="game-notices-image-viewer-img"
            style={{ transform: `translate(${imagePosition.x}px, ${imagePosition.y}px) scale(${imageScale})` }}
            onClick={(e) => e.stopPropagation()}
            onTouchStart={handleImageTouchStart}
            onTouchMove={handleImageTouchMove}
            onTouchEnd={handleImageTouchEnd}
          />
        </div>
      )}
    </div>
  );
});

GameNotices.displayName = 'GameNotices';

export default GameNotices;
