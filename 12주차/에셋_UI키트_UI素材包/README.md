# UI 키트 · UI 素材包 (12주차)

이 수업용으로 직접 그린 그림입니다. **기말 프로젝트에 자유롭게 쓰고, 고쳐 써도 됩니다.** (출처 표기 불필요)
本课专门绘制的图片。**期末项目可以自由使用、修改。**（无需注明出处）

![미리보기](_미리보기_preview.png)

| 폴더 | 파일 | 크기 | 쓰는 곳 |
|---|---|---|---|
| Buttons | `Button_Round_*` · `Button_Pill_*` (7색: Orange · Blue · Green · Red · Purple · Gray · White) | 480 × 128 | START · RETRY · QUIT 버튼 |
| Panels | `Panel_Card_Light` · `Panel_Card_Dark` | 512 × 512 | 결과 화면 카드 · 설명 상자 |
| Panels | `Ribbon_*` (5색) | 640 × 160 | 결과 제목(CLEAR! · GAME OVER) 띠 |
| Bars | `Bar_Back` + `Bar_Fill_*` | 512 × 48 | 남은 시간 · 체력 막대 |
| Icons | `Icon_*` 18종 (Heart · Star · Coin · Clock · Pause · Play · Home · Retry · SoundOn · SoundOff · Settings · Trophy · Flag · Key · Lock · ArrowRight · Close · Check) | 128 × 128 | HUD · 버튼 아이콘 |

## 가져오는 법 · 导入方法

1. 필요한 PNG를 `Assets/_Project/Textures/UI` 로 끌어 넣기 · 把 PNG 拖进 `Assets/_Project/Textures/UI`
2. 그림 선택 → Inspector **Texture Type: Sprite (2D and UI)** · **Sprite Mode: Single** → **Apply** · 选中图片 → **Sprite (2D and UI)** · **Sprite Mode: Single** → **Apply**
   - Unity 6.3에서는 Sprite Mode가 **Multiple** 로 잡힐 수 있습니다. Multiple이면 Sprite가 생기지 않아 Source Image 칸에 안 들어갑니다. 여러 장은 Ctrl로 함께 골라 한 번에 바꾸면 됩니다. · Unity 6.3 里 Sprite Mode 有时是 **Multiple**，这样不会生成 Sprite，放不进 Source Image 栏。多张图可以按 Ctrl 一起选中一次改完。
3. UI의 **Image → Source Image** 칸에 끌어 놓기 · 拖到 **Image → Source Image** 栏

- **아이콘은 흰색**입니다. Image의 **Color** 를 바꾸면 그 색이 됩니다 (코인 = 노랑 `#FFC84A` 처럼). 图标是**白色**的，改 Image 的 **Color** 就会变成那个颜色。
- **버튼은 기본 코스**: Image Type **Simple** + **Preserve Aspect** 체크 → 버튼 크기를 480 × 128의 비율(약 3.75 : 1)로. 例：W 360 · H 96
- **흰 버튼 `Button_*_White`** 는 Button 컴포넌트의 Normal Color로 원하는 색을 입히는 용도입니다.

## (도전) 9-slice — 모서리를 지킨 채 늘리기 · （挑战）九宫格

버튼 · 카드를 원래 비율과 다르게 늘리고 싶을 때만 합니다.

1. **Window → Package Management → Package Manager** → Unity Registry → **2D Sprite** 설치 (Sprite Editor 창에 필요)
2. 그림 선택 → **Sprite Editor** → 오른쪽 아래 **Border** 칸에 아래 값 → Apply
3. Image Type: **Sliced**

| 그림 | Border L · R · T · B |
|---|---|
| Button_Round_* | 40 · 40 · 40 · 48 |
| Button_Pill_* | 64 · 64 · 40 · 48 |
| Panel_Card_* | 80 · 80 · 80 · 88 |
| Bar_Back · Bar_Fill_* | 24 · 24 · 0 · 0 |
