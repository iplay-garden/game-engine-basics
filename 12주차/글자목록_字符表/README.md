# 글자 목록 · 字符表 (TextMeshPro Font Asset Creator용)

**대부분은 이 파일이 필요 없습니다.** 실습 슬라이드의 기본 방법(폰트 우클릭 → Create → TextMeshPro → Font Asset → SDF)은 **Dynamic** 방식이라 쓰는 글자가 그때그때 자동으로 들어갑니다.

이 파일은 **도전 코스**에서 글자를 미리 구워 넣는(Static) 폰트 에셋을 만들 때 씁니다.

| 파일 | 들어 있는 글자 |
|---|---|
| `한글2350_영문_기호.txt` | 영문 · 숫자 · 기호(ASCII 95자) + 자주 쓰는 한글 2,350자(KS X 1001) + 게임용 기호 몇 개 |
| `简体常用3755_英文_标点.txt` | 英文 · 数字 · 符号（ASCII 95 个）+ 常用简体字 3,755 个（GB2312 一级字）+ 常用中文标点 |

## 쓰는 법 (Unity 6.3 · 영문 에디터)

1. 이 `.txt` 파일을 Project 창으로 끌어 넣기
2. **Window → TextMeshPro → Font Asset Creator**
3. Source Font File = 내 폰트 · Character Set = **Characters from File** · Character File = 이 txt
4. Atlas Resolution **4096 × 4096** (한글 2350자 기준 · 중국어 3755자도 같은 크기에서 시작) · Sampling Point Size는 **Auto Sizing**
5. **Generate Font Atlas** → **Save** (폰트 옆에 `… SDF.asset` 생성)

> 2,350자에 없는 글자(예: 똠, 햏)는 네모(□)로 나옵니다. 그런 글자가 필요하면 Dynamic 방식을 쓰세요.
> 2,350字/3,755字之外的字会显示成方块（□）。需要的话请用 Dynamic 方式。

## 使用方法（简体中文）

1. 把 `.txt` 拖进 Project 窗口
2. **Window → TextMeshPro → Font Asset Creator**
3. Source Font File = 自己的字体 · Character Set = **Characters from File** · Character File = 这个 txt
4. Atlas Resolution **4096 × 4096** · Sampling Point Size 选 **Auto Sizing**
5. **Generate Font Atlas** → **Save**
