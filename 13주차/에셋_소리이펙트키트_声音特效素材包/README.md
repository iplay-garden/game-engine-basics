# 소리 · 이펙트 키트 · 声音特效素材包 (13주차)

이 수업용으로 직접 만든 소리와 이펙트입니다. **기말 프로젝트에 자유롭게 쓰고, 고쳐 써도 됩니다.** (CC0 · 노트에는 "수업 팩"이라고 적기)
本课专门制作的声音和特效。**期末项目可以自由使用、修改。**（CC0 · 笔记里写“课程素材包”）

| 폴더 (가져온 뒤) | 파일 | 쓰는 곳 |
|---|---|---|
| `_Project/Audio/Sound13/Pixel` | `SFX_Pixel_*` 11개 (Boom · Click · Hit · Hover · Jump · Key · Lose · PowerUp · Score · Start · Win) | 도트 · 레트로 느낌 게임 |
| `_Project/Audio/Sound13/Soft` | `SFX_Soft_*` 11개 (같은 사건) | 부드러운 · 캐주얼 느낌 게임 |
| `_Project/Audio/Sound13/BGM` | `BGM_Pixel_Loop` · `BGM_Soft_Loop` | BgmDirector의 Play Music · Title Music |
| `_Project/Prefabs/FX13` | `FX_Score` · `FX_Hit` · `FX_Win` · `FX_Lose` | 규칙 부품의 **Effect** 칸 |

## 가져오는 법 · 导入方法

[`게임엔진기초_13주차_소리이펙트키트_声音特效素材包.unitypackage`](게임엔진기초_13주차_소리이펙트키트_声音特效素材包.unitypackage) 를 내려받아 (GitHub에서 파일을 누른 뒤 오른쪽 위 다운로드 버튼)

1. Unity 메뉴 **Assets → Import Package → Custom Package…** → 받은 파일 고르기 · Unity 菜单 **Assets → Import Package → Custom Package…** → 选择下载的文件
2. 목록이 모두 체크된 채로 **Import** · 保持全部勾选，点 **Import**
3. Project 창에 `Sound13` · `FX13` 폴더가 생겼는지, Console에 빨간 에러가 없는지 확인 · 确认 Project 窗口里出现 `Sound13` · `FX13` 文件夹，Console 没有红色报错

- 한 게임에는 **한 스타일**(Pixel 또는 Soft)만 쓰세요. · 一个游戏只用**一种风格**（Pixel 或 Soft）。
- 이펙트 프리팹은 끝나면 스스로 사라집니다(Stop Action: Destroy). 색은 Main의 **Start Color** 를 내 팔레트로 바꾸면 됩니다. · 特效预制体播完会自己消失（Stop Action: Destroy）。颜色改 Main 的 **Start Color** 即可。
- 소리 파일만 필요하면 [소리팩_声音包](../소리팩_声音包) 폴더의 .wav를 `_Project/Audio` 에 끌어 넣어도 됩니다. 둘 다 넣으면 같은 이름이 두 개씩 보여 헷갈립니다. · 只要声音文件的话，也可以把 [소리팩_声音包](../소리팩_声音包) 里的 .wav 拖进 `_Project/Audio`。两种都放会出现同名文件，容易搞混。
- Unity 6.3 LTS (6000.3.11f1)에서 만들어 내보낸 패키지입니다. · 在 Unity 6.3 LTS (6000.3.11f1) 中制作并导出。
