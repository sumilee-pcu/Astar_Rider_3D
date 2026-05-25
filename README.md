# 🛵 배달왕 3D (Astar Rider 3D) — NavMesh 자율주행 캡스톤

> 1학기 [Astar_Rider](https://github.com/sumilee-pcu/Astar_Rider) (2D · A* 직접 구현) 의 3D 확장판
> **Unity 6 NavMesh 기반 자율주행 배달 시뮬레이션**
> 배재대학교 소프트웨어공학부 · 이수미 교수

![License](https://img.shields.io/badge/License-MIT-E63946)
![Unity 6](https://img.shields.io/badge/Unity-6000.0.x-1D3557)
![CC0 Assets](https://img.shields.io/badge/Assets-Kenney_CC0-2A9D8F)

---

## 📑 빠른 안내

1. [학생용 — 첫 실행 가이드](#-학생용--첫-실행-3-단계)
2. [NavMesh 이론 — 왜 1학기 A* 안 쓰고 NavMesh?](#-navmesh-왜-쓰나)
3. [코드 구조](#-코드-구조)
4. [8주 로드맵](#-8주-학습-로드맵)
5. [트러블슈팅](#-트러블슈팅)

---

## 🎯 학생용 — 첫 실행 3 단계

### Step 1. 프로젝트 받기 (5분)

```bash
git clone https://github.com/sumilee-pcu/Astar_Rider_3D.git
```

Git 없으면 → 저장소 우상단 **Code → Download ZIP** → 압축풀기 (한글 경로 X)

### Step 2. Unity로 열기 (3-5분 첫 로딩)

```
Unity Hub → Add project from disk → Astar_Rider_3D 폴더 선택
→ Unity 6 (6000.0.x) 로 열기
```

⏳ **첫 로딩 = 3~5분** (Library/ 자동 생성, Kenney 모델 663개 임포트)
콘솔에 import 메시지 다 끝나기 기다리기.

### Step 3. 데모 도시 자동 생성 → Play

```
Unity 메뉴 → Tools → 배달왕 3D → Setup Demo City
```

→ 30초 안에 도시 자동 빌드 + NavMesh 베이크 완료

```
▶ Play 누르고 Game 뷰에서 좌클릭
→ 배달 트럭이 빌딩 자동 회피하며 클릭 지점으로 주행
```

**끝!** NavMesh 의 모든 것을 30초 안에 체험.

---

## 🧭 NavMesh 왜 쓰나?

### 1학기 vs 2학기 비교

| 항목 | 1학기 (2D A*) | 2학기 (3D NavMesh) |
|---|---|---|
| **공간 표현** | 32×24 격자 셀 | 임의 3D 메쉬 (Triangle Mesh) |
| **이동 단위** | 셀 → 셀 (4·8방향) | 임의 방향 자유 |
| **알고리즘** | 학생이 직접 A* 구현 | Unity 빌트인 |
| **장애물** | `node.Walkable = false` | NavMesh 베이크 시 자동 제외 |
| **회전·물리** | 단순 보간 | 가속·각속도·회전반경 모두 자동 |
| **경로 갱신** | 매번 재계산 | NavMeshObstacle 만 갱신 |
| **다중 에이전트** | 별도 충돌 처리 | RVO 회피 자동 |
| **학습 가치** | 알고리즘 본질 이해 | 프로덕션 기술 활용 |

### NavMesh 개념

**NavMesh = Navigation Mesh = 걸을 수 있는 영역을 삼각형 메쉬로 표현**

```
   ┌─────────────────────┐
   │ ▓▓▓        ▓▓▓     │  ▓ = 빌딩 (NavMesh 제외됨)
   │ ▓▓▓        ▓▓▓     │
   │                     │  공백 = 걸을 수 있는 영역 (NavMesh)
   │       ┌──┐          │
   │       │  │     ▓▓▓  │
   │       └──┘     ▓▓▓  │
   │                     │
   └─────────────────────┘
```

**핵심 컴포넌트 3개**:
- **NavMeshSurface** — 베이크 대상 메쉬 정의 (예: 바닥 평면)
- **NavMeshAgent** — 이 NavMesh 위를 자율 주행하는 객체 (차량·NPC)
- **NavMeshObstacle** — 동적 장애물 (이동·삭제 시 NavMesh 갱신)

### 한 줄 코드로 자율 주행

```csharp
// 1학기 A* — 직접 구현 100줄
var path = astar.FindPath(grid, start, goal);
rider.FollowPath(path);

// 2학기 NavMesh — 1줄
agent.SetDestination(targetPosition);
```

→ Unity가 내부적으로 A* 비슷한 알고리즘 + 경로 평활화 + 동적 회피 모두 처리.

---

## 📂 코드 구조

```
Astar_Rider_3D/
├── Assets/
│   ├── Scripts/
│   │   ├── Editor/
│   │   │   └── SceneBuilder3D.cs    ← 메뉴: Setup Demo City / Bake NavMesh / Clear
│   │   ├── Vehicles/
│   │   │   ├── DeliveryVehicle.cs   ← NavMeshAgent 래퍼, MoveTo()
│   │   │   └── ClickToMove.cs       ← 마우스 클릭 → 카메라 레이캐스트 → 이동
│   │   └── UI/
│   │       └── SimpleHUD3D.cs       ← IMGUI 화면 좌상단 안내
│   ├── ThirdParty/Kenney3D/         ← CC0 3D 에셋 (663개)
│   │   ├── CityCommercial/  ← 빌딩 (배달 출발지)
│   │   ├── CitySuburban/    ← 주택 (배달 도착지)
│   │   ├── CityRoads/       ← 도로·교차로·신호등
│   │   ├── CarKit/          ← 차량 (delivery·taxi·van·truck)
│   │   └── BlockyCharacters/ ← NPC
│   └── Scenes/SampleScene.unity
├── Packages/manifest.json            ← AI Navigation 2.0.10 포함
└── README.md (이 파일)
```

### 핵심 스크립트 3개 (모두 50줄 이하)

| 파일 | 역할 | 핵심 코드 |
|---|---|---|
| **DeliveryVehicle.cs** | NavMeshAgent 래퍼 | `agent.SetDestination(target)` |
| **ClickToMove.cs** | 클릭 핸들러 | `Physics.Raycast(ray, out hit)` |
| **SceneBuilder3D.cs** | 데모 자동 빌드 | `surface.BuildNavMesh()` |

---

## 📅 8주 학습 로드맵

| 주차 | 학습 내용 | 핵심 API |
|---|---|---|
| **1** | NavMesh 개념 + Static 베이크 | NavMeshSurface |
| **2** | NavMeshAgent.SetDestination | agent.SetDestination() |
| **3** | OffMeshLink (점프·계단) | OffMeshLink |
| **4** | NavMeshObstacle (동적 장애물) | NavMeshObstacle |
| **5** | NavMeshSurface 런타임 베이크 | surface.BuildNavMesh() |
| **6** | 다중 Agent Type (자동차·보행자) | NavMeshAgentBuildSettings |
| **7** | Crowd 시뮬레이션 (RVO) | avoidancePriority |
| **8** | 발표 — 실제 도시 좌표로 베이크 | 전체 |

---

## 🛠 트러블슈팅

### 빌딩이 안 보임 / 회색 큐브로 표시됨

Unity가 Kenney FBX 임포트 중. **콘솔에 import 메시지 끝날 때까지 대기** (3~5분 가능). 끝나면 Tools → 배달왕 3D → Setup Demo City 다시 실행.

### NavMesh 베이크 실패 (차량이 안 움직임)

```
Unity 메뉴 → Tools → 배달왕 3D → Bake NavMesh
```

또는 Scene 뷰에서 Window → AI → Navigation → **AI Navigation 창** → Bake 탭 → "Bake" 버튼.

### 좌클릭 무반응

- Game 뷰 안에서 클릭 (Scene 뷰 X)
- ▶ Play 모드인지 확인
- 콘솔 에러 확인 (Input System 관련)

### Scene 뷰에 NavMesh 안 보임

```
Window → AI → Navigation → AI Navigation 창
→ "Show NavMesh" 체크
```

파란색 메쉬가 걸을 수 있는 영역.

### 학생 PC에서 처음 열 때 Safe Mode 다이얼로그

컴파일 에러 있을 때 뜸. **"Ignore" 누르고 Console 에러 확인 → 카톡 단톡방에 스크린샷**

### Unity 버전이 6000.0.x 가 아니면

ProjectSettings/ProjectVersion.txt 의 `m_EditorVersion` 본인 Unity 버전으로 수정 가능. 단 Unity 6 LTS (6000.0.x) 권장.

---

## 📜 라이선스

**MIT** — [LICENSE](LICENSE) 참고

### 외부 에셋 (모두 CC0 Public Domain)

| 에셋 | 출처 |
|---|---|
| City Kit Commercial | [Kenney.nl](https://kenney.nl/assets/city-kit-commercial) |
| City Kit Suburban | [Kenney.nl](https://kenney.nl/assets/city-kit-suburban) |
| City Kit Roads | [Kenney.nl](https://kenney.nl/assets/city-kit-roads) |
| Car Kit | [Kenney.nl](https://kenney.nl/assets/car-kit) |
| Blocky Characters | [Kenney.nl](https://kenney.nl/assets/blocky-characters) |

---

## 🔗 관련

- **1학기 (2D A* 알고리즘)**: https://github.com/sumilee-pcu/Astar_Rider
- **Unity NavMesh 공식문서**: https://docs.unity3d.com/Manual/nav-NavigationSystem.html
- **AI Navigation 패키지**: https://docs.unity3d.com/Packages/com.unity.ai.navigation@latest
