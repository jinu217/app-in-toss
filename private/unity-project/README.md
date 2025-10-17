# Unity Project Directory

## 📁 폴더 설명

이 폴더(`private/unity-project/`)는 다음과 같은 목적으로 사용됩니다:

### 주요 역할
- **Unity 프로젝트 공유**: 팀 멤버들과 Unity 게임 프로젝트를 공유하기 위한 별도의 저장소
- **main 브랜치에 제외**: `.gitignore` 설정으로 인해 main 브랜치에 업로드되지 않음
- **격리된 개발 환경**: WebGL 빌드 관련 Unity 에셋, 씬, 스크립트 등을 별도로 관리

### 구조
```
private/
└── unity-project/          # 🔒 주 저장소에서 제외
    ├── Assets/             # Unity 에셋 (스크립트, 모델, 텍스처 등)
    ├── Packages/           # Unity 패키지 설정
    ├── ProjectSettings/    # 프로젝트 설정
    ├── Library/            # 빌드 캐시 (일반적으로 gitignore에 포함)
    └── README.md           # 이 파일
```

### 게임 빌드 파일 저장 방법
- WebGL 빌드 결과물을 `public/unity/` 폴더에 배치
- game 브랜치에 해당 내용을 커밋 및 푸시
- 위에서 푸시한 커밋을 체리픽하여 main 브랜치에 병합
- **주의**: 해당 브랜치와 main 브랜치를 병합하지 않도록 주의

