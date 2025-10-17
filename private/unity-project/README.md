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

### 📝 관련 파일
- 루트 폴더의 `.gitignore` 확인 필수
- WebGL 빌드 결과물은 `public/unity/` 폴더에 배치해야함
