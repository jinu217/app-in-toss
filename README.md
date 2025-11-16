# Apps in Toss - Unity WebGL

## 📚 프로젝트 개요

이 프로젝트는 **Unity로 개발한 게임을 WebGL 형식으로 배포**하는 시스템입니다.
- **게임 개발**: Unity 엔진에서 진행
- **웹 배포**: Node.js 기반 React 환경에서 WebGL 게임 호스팅
- **협업 방식**: GitHub Flow 기반의 브랜치 전략

## 🖼️ WebGL 로딩 랜딩 화면

Unity WebGL 번들이 로드되는 동안 사용자에게 피드백을 제공하는 **랜딩 페이지(스플래시 화면)**가 기본 포함됩니다.

- 다운로드 단계와 Unity 인스턴스 초기화 단계를 각각 안내하며 진행률을 시각화합니다.
- 오류 발생 시 메시지와 재시도 버튼을 노출합니다.
- 스플래시 이미지는 기본 제공 자산(`src/assets/splash-default.svg`)을 사용하거나, 아래와 같이 원하는 이미지로 간편 교체할 수 있습니다.

```bash
# .env 혹은 .env.local 에서 URL/경로 지정
VITE_SPLASH_IMAGE_URL=/unity/splash/custom.png
VITE_SPLASH_IMAGE_ALT="전기톱키우기 스플래시"
```

또는 `UnityCanvas` 컴포넌트에 `splashImageUrl` / `splashImageAlt` props를 전달하면 코드 레벨에서 개별 제어가 가능합니다.

---

## 🛠️ 개발 환경 구성

### Unity Engine
- **Version**: 6000.2.8f1
- **필수 추가 설정**: Web Build Support 필수 설치
  - Unity Hub에서 설치 시 `Web Build Support` 모듈 확인 필요

### Node.js 개발 환경
- **Node.js Version**: V22.20.0 (LTS)
- **패키지 매니저**: Yarn V1.22.22
  - ⚠️ **중요**: 팀 전체에서 **Yarn만 사용**하세요 (npm 사용 금지)
  - 패키지 매니저 통일로 의존성 충돌 방지

### 설치 방법

#### 1. Node.js 설치
```bash
# Node.js V22.20.0 설치 (공식 사이트 또는 nvm 사용)
node --version  # v22.20.0 확인
```

#### 2. Yarn 설치 및 확인
```bash
npm install -g yarn@1.22.22
yarn --version  # 1.22.22 확인
```

#### 3. 프로젝트 의존성 설치
```bash
cd /경로/apps-in-toss-unity-webgl
yarn install
```

---

## 🌳 Git 브랜치 전략 (GitHub Flow)

### 브랜치 구조
```
main (배포 브랜치)
  └── game (게임 개발 메인 브랜치)
        ├── feature/게임-기능-1
        ├── feature/게임-기능-2
        └── feature/게임-기능-3
```

### 워크플로우

#### 1️⃣ 게임 개발 시작

**CLI 방법**
```bash
# game 브랜치에서 최신 코드 가져오기
git checkout game
git pull origin game

# 새로운 feature 브랜치 생성 (game 기반)
git checkout -b feature/내-기능-이름
```

**GitHub Desktop 방법**
1. GitHub Desktop 실행
2. 상단 메뉴 → Branch → New Branch
3. 브랜치 이름: `feature/내-기능-이름`
4. Publish branch 클릭
5. Branch 탭에서 `game` 브랜치 선택하여 전환

#### 2️⃣ 개발 진행

**CLI 방법**
```bash
# 코드 작성 및 커밋
git add .
git commit -m "feat: 기능 설명"
git push origin feature/내-기능-이름
```

**GitHub Desktop 방법**
1. 좌측 Changes 탭에서 수정된 파일 확인
2. 하단 Summary 필드에 커밋 메시지 입력 (예: "feat: 기능 설명")
3. "Commit to feature/내-기능-이름" 버튼 클릭
4. 상단 메뉴 → Repository → Push (또는 우측 상단 Push 버튼)

#### 3️⃣ Pull Request (PR) 생성

**GitHub Desktop 방법**
1. feature 브랜치 commit 후 push 완료
2. GitHub Desktop에서 "Create Pull Request" 버튼 나타남
3. 해당 버튼 클릭
4. GitHub 웹사이트에서 PR 생성 페이지 자동으로 열림
5. PR 제목과 설명 입력
6. Create pull request 버튼 클릭

**또는 GitHub 웹사이트에서**
1. GitHub 저장소 방문
2. Pull requests 탭 → New pull request
3. Base: `game`, Compare: `feature/내-기능-이름` 선택
4. Create pull request 클릭

#### 4️⃣ game 브랜치에 병합

**GitHub Desktop 방법**
1. GitHub 웹사이트에서 PR 승인/리뷰 완료
2. Merge pull request 버튼 클릭
3. GitHub Desktop에서 game 브랜치 선택
4. Repository → Pull (최신 코드 반영)

#### 5️⃣ WebGL 빌드 및 배포

```bash
# game 브랜치에서 Unity WebGL 빌드
# 빌드 결과물을 public/unity/ 폴더에 배치
```

#### 6️⃣ main 브랜치에 적용 (특수한 경우만)

**CLI 방법**
```bash
# game 브랜치의 특정 커밋 조회
git log --oneline origin/game | head -5

# main 브랜치로 체리픽
git checkout main
git cherry-pick <commit-hash>
git push origin main
```

**GitHub Desktop 방법**
1. History 탭에서 배포할 커밋 찾기
2. 커밋 우클릭 → Cherry-pick this commit
3. main 브랜치로 자동 체리픽
4. Repository → Push로 원격 저장소에 푸시
5. 또는 우측 상단 Push 버튼 클릭

### ⚠️ 중요 규칙

| 규칙 | 설명 |
|------|------|
| **main ← game 병합 금지** | 게임 개발은 game 브랜치에서만 진행 |
| **Unity 프로젝트** | `private/unity-project/` 폴더는 main에 올라가지 않음 |
| **빌드 배포** | WebGL 빌드만 public/unity/에 배치하여 배포 |
| **feature 브랜치** | 항상 game 브랜치에서 생성 |

---

## 📁 프로젝트 폴더 구조

### 주요 디렉토리

```
apps-in-toss-unity-webgl/
├── src/                      # React 애플리케이션 소스
│   ├── components/           # React 컴포넌트
│   │   └── UnityCanvas.tsx   # Unity WebGL 캔버스 컴포넌트
│   ├── App.tsx
│   └── main.tsx
├── public/
│   └── unity/                # 📌 WebGL 빌드 결과물 저장 위치
│       ├── Build/
│       ├── TemplateData/
│       └── index.html
├── private/
│   └── unity-project/        # 🔒 Unity 프로젝트 (main에 미포함)
│       ├── Assets/
│       ├── Packages/
│       ├── ProjectSettings/
│       └── README.md
├── vite.config.ts            # Vite 빌드 설정
├── package.json
├── tsconfig.json
└── README.md (이 파일)
```

### 핵심 폴더 설명

#### `public/unity/` 📌
- **용도**: Unity WebGL 빌드 결과물
- **관리**: game 브랜치에서 빌드 후 배치
- **배포**: main 브랜치에 cherry-pick으로 배포

#### `private/unity-project/` 🔒
- **용도**: Unity 프로젝트 파일 (에셋, 씬, 스크립트 등)
- **관리**: main 브랜치에 업로드되지 않음
- **접근**: game 브랜치에서만 관리
- **상세**: [`private/unity-project/README.md`](./private/unity-project/README.md) 참고

---

## 🚀 WebGL 빌드 및 배포 프로세스

### 1. Unity에서 WebGL 빌드

#### 빌드 설정
```
File → Build Settings
├─ Platform: WebGL
├─ Scene: 게임 씬 추가
└─ Build
```

#### 빌드 결과물 위치
```
[임시 폴더]/
├── Build/
├── TemplateData/
└── index.html
```

### 2. 빌드 결과물 배치

**CLI 방법**
```bash
# 빌드 결과물을 public/unity/에 복사
cp -r [빌드폴더]/* public/unity/

# 변경사항 커밋 및 푸시 (game 브랜치)
git add public/unity/
git commit -m "build: WebGL 빌드 배포"
git push origin game
```

**GitHub Desktop 방법**
1. 빌드 폴더의 파일들을 `public/unity/` 폴더에 복사 (Finder에서)
2. GitHub Desktop 좌측 Changes 탭에서 변경 파일 확인
3. 하단 Summary: "build: WebGL 빌드 배포" 입력
4. "Commit to game" 버튼 클릭
5. Repository → Push (또는 우측 상단 Push 버튼)

### 3. main 브랜치에 배포

**CLI 방법**
```bash
# game 브랜치의 특정 커밋 조회
git log --oneline origin/game | head -5

# main 브랜치로 체리픽
git checkout main
git cherry-pick <commit-hash>
git push origin main
```

**GitHub Desktop 방법**
1. History 탭에서 배포할 커밋(public/unity/ 변경) 찾기
2. 커밋 우클릭 → "Cherry-pick this commit" 선택
3. main 브랜치로 자동 체리픽됨
4. Repository → Push (우측 상단 Push 버튼)

### 4. 실제 배포 확인
```bash
# 로컬에서 빌드 서버 실행
yarn dev

# 브라우저에서 확인
# http://localhost:5173
```
### 5. 앱인토스 샌드박스에서 확인
[앱인토스 샌드박스 문서](https://developers-apps-in-toss.toss.im/development/test/sandbox.html)
**위 문서를 참고하여 샌드박스 환경에서 게임을 테스트하세요.**

---

## 💡 개발 팁 및 주의사항

### ✅ DO's
- ✔️ 작업 시작 전 `README.md` 파일 확인
- ✔️ feature 브랜치는 항상 game에서 생성
- ✔️ 패키지 설치/업데이트는 **Yarn만 사용**
- ✔️ WebGL 빌드만 public/unity/에 저장
- ✔️ 의미 있는 커밋 메시지 작성

### ❌ DON'Ts
- ✖️ `private/unity-project/`를 main에 푸시
- ✖️ game과 main을 직접 병합
- ✖️ npm으로 패키지 설치 (Yarn만 사용)
- ✖️ 게임 개발을 main 브랜치에서 진행
- ✖️ .gitignore 규칙 무시

---

## 📖 참고 자료

- [GitHub Flow 가이드](https://velog.io/@gmlstjq123/Git-Flow-VS-Github-Flow)
---

## 🖥️ GUI 기반 Git 클라이언트 설정

### GitHub Desktop

#### 설치
https://desktop.github.com/

#### 초기 설정
1. GitHub Desktop 실행
2. File → Clone Repository
3. URL 탭에서 저장소 주소 입력
4. 로컬 경로 선택 후 Clone

#### 주요 기능
| 기능 | 위치 |
|------|------|
| 브랜치 전환 | 상단 **Branch** 탭 |
| 새 브랜치 생성 | **Branch** → **New Branch** 메뉴 |
| 파일 커밋 | **Changes** 탭 → 메시지 입력 → **Commit** 버튼 |
| Push/Pull | **Repository** 메뉴 또는 우측 상단 버튼 |
| PR 생성 | Changes 후 자동 "Create Pull Request" 버튼 |
| 커밋 히스토리 | **History** 탭에서 확인 |
| Cherry-pick | 커밋 우클릭 → "Cherry-pick this commit" |


---

## ❓ FAQ

### Q: 왜 Yarn만 사용하나요?
**A**: 팀 전체에서 같은 패키지 매니저를 사용해야 `yarn.lock` 파일로 의존성이 통일되고, 로컬 환경 간 패키지 버전 차이로 인한 충돌을 방지할 수 있습니다.

### Q: WebGL 빌드를 main에 직접 푸시해도 되나요?
**A**: 아니오. 반드시 game 브랜치에 먼저 커밋한 후, cherry-pick으로 main에 배포해야 합니다.

### Q: feature 브랜치는 언제 삭제하나요?
**A**: PR이 game에 병합된 후 GitHub에서 자동 삭제하거나 수동으로 `git branch -d feature/이름`으로 삭제하세요.

---

