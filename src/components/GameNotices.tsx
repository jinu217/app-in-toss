import { useState, useEffect } from 'react';
import DOMPurify from 'dompurify';

interface Notice {
  id: string;
  title: string;
  authorName: string;
  content: string;
  mediaUrls: string[];
  createdAt: string;
  publishedAt: string;
}

interface NoticeListItem {
  id: string;
  title: string;
  authorName: string;
  createdAt: string;
  publishedAt: string;
}

interface GameNoticesProps {
  apiBaseUrl: string;
  notices: NoticeListItem[];
}

const GameNotices = ({ apiBaseUrl, notices }: GameNoticesProps) => {
  const [selectedNotice, setSelectedNotice] = useState<Notice | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleNoticeClick = async (noticeId: string) => {
    setIsLoading(true);
    setError(null);

    try {
      const response = await fetch(`${apiBaseUrl}/api/notices/${encodeURIComponent(noticeId)}`);
      if (!response.ok) {
        throw new Error('Failed to fetch notice details');
      }
      const data: Notice = await response.json();
      setSelectedNotice(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'An error occurred');
    } finally {
      setIsLoading(false);
    }
  };

  const handleCloseDetail = () => {
    setSelectedNotice(null);
  };

  useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape' && selectedNotice) {
        handleCloseDetail();
      }
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [selectedNotice]);

  return (
    <div style={styles.container}>
      <h2 style={styles.title}>공지사항</h2>

      {/* Notice List */}
      <div style={styles.noticeList}>
        {notices.map((notice) => (
          <div
            key={notice.id}
            style={styles.noticeItem}
            onClick={() => handleNoticeClick(notice.id)}
            role="button"
            tabIndex={0}
            onKeyDown={(e) => {
              if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                handleNoticeClick(notice.id);
              }
            }}
          >
            <h3 style={styles.noticeTitle}>{notice.title}</h3>
            <div style={styles.noticeMeta}>
              <span>{notice.authorName}</span>
              <span>{new Date(notice.publishedAt).toLocaleDateString()}</span>
            </div>
          </div>
        ))}
      </div>

      {/* Notice Detail Modal */}
      {selectedNotice && (
        <div style={styles.modalOverlay} onClick={handleCloseDetail}>
          <div
            style={styles.modalContent}
            onClick={(e) => e.stopPropagation()}
          >
            <button style={styles.closeButton} onClick={handleCloseDetail}>
              ×
            </button>
            <h2 style={styles.detailTitle}>{selectedNotice.title}</h2>
            <div style={styles.detailMeta}>
              <span>{selectedNotice.authorName}</span>
              <span>
                {new Date(selectedNotice.publishedAt).toLocaleDateString()}
              </span>
            </div>
            <div
              style={styles.detailContent}
              dangerouslySetInnerHTML={{ __html: DOMPurify.sanitize(selectedNotice.content) }}
            />
          </div>
        </div>
      )}

      {/* Loading State */}
      {isLoading && (
        <div style={styles.modalOverlay}>
          <div style={styles.loadingSpinner}>로딩 중...</div>
        </div>
      )}

      {/* Error State */}
      {error && (
        <div style={styles.errorMessage}>
          {error}
          <button onClick={() => setError(null)}>닫기</button>
        </div>
      )}
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  container: {
    padding: '20px',
    maxWidth: '800px',
    margin: '0 auto',
  },
  title: {
    fontSize: '24px',
    fontWeight: 'bold',
    marginBottom: '20px',
  },
  noticeList: {
    display: 'flex',
    flexDirection: 'column',
    gap: '10px',
  },
  noticeItem: {
    padding: '15px',
    backgroundColor: '#f5f5f5',
    borderRadius: '8px',
    cursor: 'pointer',
    transition: 'background-color 0.2s',
  },
  noticeTitle: {
    fontSize: '16px',
    fontWeight: '600',
    marginBottom: '8px',
    color: '#333',
  },
  noticeMeta: {
    display: 'flex',
    justifyContent: 'space-between',
    fontSize: '12px',
    color: '#666',
  },
  modalOverlay: {
    position: 'fixed',
    top: 0,
    left: 0,
    right: 0,
    bottom: 0,
    backgroundColor: 'rgba(0, 0, 0, 0.5)',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    zIndex: 1000,
  },
  modalContent: {
    backgroundColor: '#fff',
    borderRadius: '12px',
    padding: '24px',
    maxWidth: '600px',
    maxHeight: '80vh',
    overflowY: 'auto',
    position: 'relative',
    width: '90%',
  },
  closeButton: {
    position: 'absolute',
    top: '12px',
    right: '12px',
    background: 'none',
    border: 'none',
    fontSize: '24px',
    cursor: 'pointer',
    color: '#666',
  },
  detailTitle: {
    fontSize: '20px',
    fontWeight: 'bold',
    marginBottom: '12px',
    paddingRight: '30px',
    color: '#333',
  },
  detailMeta: {
    display: 'flex',
    justifyContent: 'space-between',
    fontSize: '14px',
    color: '#666',
    marginBottom: '20px',
    paddingBottom: '15px',
    borderBottom: '1px solid #eee',
  },
  detailContent: {
    lineHeight: 1.6,
    color: '#333',
  },
  loadingSpinner: {
    backgroundColor: '#fff',
    padding: '20px 40px',
    borderRadius: '8px',
    fontSize: '16px',
  },
  errorMessage: {
    position: 'fixed',
    bottom: '20px',
    left: '50%',
    transform: 'translateX(-50%)',
    backgroundColor: '#ff4444',
    color: '#fff',
    padding: '12px 20px',
    borderRadius: '8px',
    display: 'flex',
    gap: '10px',
    alignItems: 'center',
  },
};

export default GameNotices;
