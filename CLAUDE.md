# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

CapybaraClicker는 Unity 6(`6000.3.22f1`), URP 2D 기반의 클리커 게임입니다. 아직 초기 단계라 씬은 `Assets/00_Scene/GameScene.unity` 하나뿐이고 게임 스크립트도 아직 없습니다.

## 폴더 규칙

`Assets/` 아래 폴더는 번호 접두사로 정렬합니다: `00_Scene`, `01_Script`, `02_Prefab`, `03_Sprite`, `04_Animation`, `05_Audio`, `06_Font`.

- 게임 C# 코드는 반드시 `Assets/01_Script/` 아래에 둡니다. 코드 스타일 검사는 이 경로만 대상으로 합니다.
- 폴더나 에셋 이름을 바꾸거나 옮길 때는 `.meta` 파일도 같이 옮겨야 GUID 참조가 유지됩니다. 가능하면 Unity 에디터에서 처리합니다.
- 루트의 `*.csproj`, `*.sln`은 Unity가 생성하는 파일이고 git에서 무시됩니다. 커밋되는 csproj는 `Tools/Lint/Lint.csproj` 하나뿐입니다.

## 개발 환경 설정

```sh
dotnet tool restore        # Husky.Net 설치 (dotnet-tools.json)
dotnet husky install       # git core.hooksPath를 .husky로 설정
```

## 커밋 검사 (Husky.Net)

**pre-commit**: 코드 스타일을 검사합니다.

```sh
dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn   # 검사만
dotnet format Tools/Lint/Lint.csproj --severity warn                       # 자동 수정
```

- `Tools/Lint/Lint.csproj`는 검사 전용 프로젝트입니다(빌드에 쓰지 않음). `../../Assets/01_Script/**/*.cs`를 Compile 항목으로 포함하고, Unity 어셈블리는 참조하지 않습니다.
- **주의:** 이 경로에 맞는 파일이 하나도 없으면 검사가 에러 없이 통과합니다. 스크립트 폴더 이름을 바꾸면 `Lint.csproj`, `.editorconfig`의 `[Assets/01_Script/**.cs]` 섹션, `.gitignore`도 함께 수정해야 합니다.

**commit-msg**: 커밋 메시지는 Conventional Commits 형식을 따라야 합니다.

```
<type>(<scope>)?!?: <설명>
type: asset | build | chore | ci | docs | feat | fix | perf | refactor | revert | style | test
```

에셋 변경에는 `asset` 타입을 씁니다. 예: `feat: 클릭 시 재화 증가`, `asset(sprite): 카피바라 스프라이트 추가`

## 코드 스타일 (`.editorconfig`, `Assets/01_Script/**.cs`에만 적용)

- 들여쓰기는 공백 4칸이고, 여는 중괄호는 항상 새 줄에 둡니다(Allman).
- 인터페이스 멤버가 아니면 접근 제한자를 명시합니다(IDE0040).
- 이름 규칙(IDE1006):
  - private 필드: `_camelCase`
  - private const, private static readonly: `PascalCase`
- 이 규칙들은 `warning` 수준이라 pre-commit에서 커밋을 막습니다.

## 기타

- `.husky/*` 파일은 LF 줄바꿈을 강제합니다(`.gitattributes`). Windows에서 CRLF로 저장되면 훅이 실행되지 않습니다.
- Unity Test Framework 패키지는 설치되어 있지만 아직 테스트 어셈블리는 없습니다.
