---
name: tdd-auto-loop
description: 이슈 하나(또는 2-5 같은 범위)를 CLAUDE.md의 「TDD 이슈 사이클」 순서(시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋)로, 사람에게 묻지 않고 서브에이전트로 끝까지 돌린다. Play 확인은 하지 않고 사람이 볼 목록으로 남긴다. 모호하거나 실패하면 issue-{N}.md에 STOP을 적고 멈춘다. 사용법: /tdd-auto-loop 2, /tdd-auto-loop 2-5
argument-hint: "[기능] <이슈 번호 또는 범위>"
disable-model-invocation: true
---

# tdd-auto-loop

이슈를 받아 `CLAUDE.md`의 「TDD 이슈 사이클」 순서로 진행하되, **사람에게 묻지 않고 끝까지 간다.** 화면을 보는 Play 확인은 하지 않고, 끝날 때 사람이 볼 목록으로 남긴다.

입력: `$ARGUMENTS`

## 입력 풀기

- 숫자 하나(`2`)면 그 이슈 하나를 돌린다.
- 범위(`2-5`)면 2, 3, 4, 5를 **한 이슈씩 차례로** 돌린다. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 시작하지 않는다.
- 기능은 `docs/features/*/issues.md`에서 그 번호의 이슈가 있는 곳으로 정한다. 여럿이면 `<기능> <번호>`(예: `attendance 2-5`)로 받은 것만 쓰고, 기능 없이 여럿이면 0단계에서 STOP한다.

## 기본 동작

- 순서: **0 사전 점검 → 1 시나리오 → 2 Red → 3 Green → 4 완료 조건 검증 → 5 Refactor → 6 커밋.** 사이클의 「화면 연결과 Play 확인」은 하지 않는다.
- 1~5단계는 Agent 도구(Task)로 서브에이전트를 하나씩 띄워 따로 실행한다. 한 번에 하나만 띄우고(`run_in_background: false`), 앞 단계 JSON을 받은 뒤 다음 단계를 띄운다. Unity Editor가 하나라서 둘을 함께 돌리면 테스트가 섞인다.
- 0단계와 6단계는 이 세션이 `git` 명령으로 직접 한다.
- 사람의 동의 없이 끝까지 간다. 중간에 사람에게 묻지 않는다.

## 나누어 실행하기

- **이 세션은 코드 본문을 직접 보지 않는다.** `.cs` 파일을 Read하거나 `git diff`로 내용을 보지 않는다. 이 세션이 보는 것은 서브에이전트의 JSON, `git status --short`의 파일 이름, `issues.md`·`issue-{N}.md`의 완료 조건과 STOP 절뿐이다. 코드는 서브에이전트만 본다.
- 완료 조건 검증은 `ac-verifier` 에이전트(`subagent_type: "ac-verifier"`)로 한다. Green을 한 서브에이전트와 **반드시 다른** 서브에이전트다. 앞 단계 서브에이전트를 SendMessage로 이어 쓰지 않는다.
- 나머지 단계는 `subagent_type: "general-purpose"`로 띄운다. 요청에는 따를 Skill 파일 경로, 기능과 이슈 번호, 앞 단계 JSON에서 필요한 값만 넣는다.
- 서브에이전트는 끝날 때 결과 JSON만 돌려준다.

## 자율 모드 문구

모든 서브에이전트 요청 끝에 아래를 **그대로** 붙인다.

```
[자율 모드]
- 하위 Skill에서 사람의 승인을 기다리는 곳(멈춤)은 스스로 통과한다. 보여 줄 내용은 만들되 답을 기다리지 않는다.
- 묻지 마라. 모호하면 STOP한다. 추측하지 않는다. 이름, 기획 값, 구조를 정해야 하는데 확정 스펙·PRD·issue 문서에 근거가 없으면 모호한 것이다.
- 커밋하지 않는다. 사람이 부르지 않은 다음 단계를 하지 않는다.
- 출력은 아래에 정한 JSON 한 블록(```json … ```)만 쓴다. 그 밖의 글은 쓰지 않는다. 키를 더하거나 빼지 않는다.
```

## 다시 하기

| 단계 | 다시 하는 경우 | 한도 |
| --- | --- | --- |
| Green | `status`가 `STOP`이고 `reason_code`가 `tests_failing`일 때 새 서브에이전트로 다시 | **모두 합쳐 최대 3번** |
| 그 밖의 단계 | JSON이 없거나, 파싱되지 않거나, 키·값 종류가 아래 모양과 다름 | 같은 요청으로 **1번** 다시. 또 틀리면 STOP(`reason_code: "bad_json"`) |

Green이 JSON 모양을 틀린 것도 Green 3번 안에 센다. 다시 할 때는 앞 시도의 `reason`을 요청에 넣는다.

## 진행 출력

단계가 끝날 때마다 한 줄만 쓴다. 범위를 돌릴 때는 이슈 번호를 앞에 붙인다.

```
[#2 사전 점검] OK
[#2 시나리오] OK (정상 4, 경계 5, 예외 3, 이미 동작 1)
[#2 Red] OK (새 테스트 12개: 구현 없음 9, 아직 안 함 2, 이미 동작 1)
[#2 Green] OK (2번째 시도)
[#2 검증] OK (EditMode 3/3, Play 목록 2)
[#2 Refactor] OK (고침 2, 되돌림 0)
[#2 커밋] OK a1b2c3d
```

STOP이면 `[#2 Green] STOP(3번 실패)`처럼 쓰고 끝낸다.

## 단계별 JSON 모양

모든 JSON에 공통 키가 있다. 예시값을 함께 적는다. **모양을 바꾸지 않는다.**

| 공통 키 | 값 |
| --- | --- |
| `stage` | `"scenarios"`, `"red"`, `"green"`, `"verify"`, `"refactor"` |
| `feature` | 기능 폴더 이름. 예: `"attendance"` |
| `issue` | 이슈 번호(숫자) |
| `status` | `"OK"` 또는 `"STOP"` |
| `reason_code` | `OK`면 `null`, `STOP`이면 아래 단계별 코드 하나 |
| `reason` | `OK`면 `null`, `STOP`이면 한두 문장 |
| `files_changed` | 이 단계에서 만들거나 고친 파일 경로 목록(저장소 기준 `/` 경로) |

---

## 0. 사전 점검 (이 세션이 직접)

1. `issues.md`에 그 번호의 이슈가 있고, 완료 조건(Given-When-Then)이 하나 이상 있다. 없으면 STOP(`no_issue`).
2. `git status --short -uall`에 커밋하지 않은 변경이 없다. 있으면 STOP(`dirty_tree`). 다른 작업과 섞여 커밋되는 것을 막는다.
   - 무시 목록: Unity가 저절로 바꾸는 파일과, 커밋하지 않기로 한 기획 원본은 변경으로 보지 않는다.
     - `Assets/06_Font/*SDF.asset` (TMP 글꼴 아틀라스)
     - `docs/features/*/spec-original.md`
   - 무시 목록 밖의 변경이 하나라도 있으면 STOP이다.
3. `issue-{N}.md`가 이미 있으면 STOP(`issue_doc_exists`). 덮어쓸지 이어서 할지는 사람이 정한다.

0단계 STOP은 `issue-{N}.md`가 없을 수 있으므로, STOP 절은 `issue-{N}.md`를 만들어 그 안에 적는다(`dirty_tree`는 `issue-{N}.md`를 만들면 또 변경이 생기므로, 이 경우만 파일에 적지 않고 끝날 때 보고에만 적는다).

---

## 1. 시나리오

**서브에이전트 요청**: `.claude/skills/test-scenarios/SKILL.md`를 읽고 `{기능} {N}`으로 따른다. 두 승인 지점은 스스로 통과한다. 덧붙여:

- 이미 있는 코드만으로 참이 되는 시나리오(예: 앞 이슈에서 만든 검사를 다시 확인)는 줄 끝에 ` (이미 동작)`을 붙인다. 붙인 것만 Red에서 처음부터 통과해도 된다.
- EditMode로 확인할 완료 조건이 하나도 없으면 시나리오를 만들지 않고 `editmode_conditions`를 0으로 돌려준다.

**JSON**

```json
{
  "stage": "scenarios",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason_code": null,
  "reason": null,
  "editmode_conditions": 3,
  "scenarios": { "normal": 4, "boundary": 5, "exception": 3, "already_working": 1 },
  "unmatched_conditions": [],
  "spec_differences": ["AttendanceRecord.LastClaimDate: 스펙에 없는 읽기 전용 프로퍼티. 저장 확인에 필요"],
  "play_conditions": ["Given 출석 보상을 받을 수 있을 때, When 게임에 들어오면, Then 팝업이 자동으로 열린다"],
  "files_changed": ["docs/features/attendance/issue-2.md"]
}
```

**STOP 조건**

| `reason_code` | 조건 |
| --- | --- |
| `too_few_scenarios` | `editmode_conditions`가 1 이상인데 시나리오가 모두 합쳐 5개보다 적다 |
| `unmatched_condition` | EditMode 완료 조건 중 시나리오와 짝이 없는 것이 있다(`unmatched_conditions`가 비어 있지 않다) |
| `ambiguous` | 시그니처의 이름·모양·기획 값을 스펙·PRD·앞 이슈 문서로 정할 수 없다 |
| `bad_json` | JSON 모양이 두 번 틀렸다 |

`spec_differences`는 STOP이 아니다. 근거가 issue·PRD에 있으면 적고 넘어간다. 근거 없이 새로 만든 이름이면 `ambiguous`다.

`editmode_conditions`가 0이면 **2·3단계를 건너뛰고** 4단계로 간다. 모든 완료 조건은 「Play로 확인」 목록에 남긴다.

---

## 2. Red

**서브에이전트 요청**: `.claude/skills/tdd-red/SKILL.md`를 읽고 `{기능} {N}`으로 따른다. 실패 이유는 `TestResults.xml`의 `failure/message`로 하나씩 나눈다.

**실패 이유 나누기**

| 분류 | 키 | 예 | 판단 |
| --- | --- | --- | --- |
| 구현이 없어서 | `not_implemented` | `NotImplementedException`, `Assert.Throws<T>`에서 "기대한 T가 아니라 NotImplementedException" | 정상 |
| 있는 코드가 아직 그 일을 하지 않아서 | `not_yet_behaving` | 이미 있는 메서드가 다른 값을 돌려줘 `Expected: X But was: Y`, 기대한 예외가 나지 않음 | 정상 |
| 그 밖 | `other` | 컴파일 오류, 테스트 준비 코드의 예외(`NullReferenceException`, 잘못된 JSON), 잘못된 Assert(늘 참·늘 거짓, 시나리오와 다른 값을 확인) | **STOP** |

**JSON**

```json
{
  "stage": "red",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason_code": null,
  "reason": null,
  "tests_added": 12,
  "failures": { "not_implemented": 9, "not_yet_behaving": 2, "other": 0 },
  "other_details": [],
  "passed_from_start": ["Validate_확정_보상_7칸이면_예외_없이_통과한다"],
  "passed_from_start_unmarked": [],
  "existing_tests": { "passed": 51, "failed": 0 },
  "files_changed": [
    "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs",
    "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"
  ]
}
```

`other_details`는 `["테스트 이름: 이유"]` 꼴이다. `passed_from_start`는 처음부터 통과한 테스트 중 시나리오에 `(이미 동작)`이 있는 것, `passed_from_start_unmarked`는 없는 것이다.

**STOP 조건**

| `reason_code` | 조건 |
| --- | --- |
| `other_failure` | `failures.other`가 1 이상 |
| `unmarked_pass` | `passed_from_start_unmarked`가 비어 있지 않다 |
| `existing_broken` | 기존 테스트가 하나라도 실패한다 |
| `count_mismatch` | `tests_added`가 시나리오 수와 다르다 |
| `cannot_run` | 서식 검사·컴파일·테스트 실행을 하지 못했다 |
| `ambiguous` / `bad_json` | 위와 같다 |

이 세션은 `tests_added`와 1단계의 시나리오 합계를 비교해 다르면 서브에이전트가 OK라고 해도 STOP(`count_mismatch`)한다.

---

## 3. Green

**서브에이전트 요청**: `.claude/skills/tdd-green/SKILL.md`를 읽고 `{기능} {N}`으로 따른다. 테스트 파일은 고치지 않는다. 테스트를 고쳐야만 통과한다고 판단되면 고치지 말고 STOP(`test_change_needed`)한다. 두 번째 시도부터는 앞 시도의 `reason`을 함께 준다.

**JSON**

```json
{
  "stage": "green",
  "feature": "attendance",
  "issue": 2,
  "attempt": 1,
  "status": "OK",
  "reason_code": null,
  "reason": null,
  "start_failures": 11,
  "end_failures": 0,
  "still_failing": [],
  "tests": { "passed": 63, "failed": 0 },
  "test_files_modified": false,
  "scenarios_checked": 12,
  "files_changed": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs", "docs/features/attendance/issue-2.md"]
}
```

**STOP 조건**

| `reason_code` | 조건 | 다시 하기 |
| --- | --- | --- |
| `tests_failing` | `end_failures`가 1 이상 | 새 서브에이전트로 다시. 3번째도 이러면 최종 STOP, 진행 줄은 `STOP(3번 실패)` |
| `test_change_needed` | 테스트를 고쳐야 통과한다 | 다시 하지 않고 바로 STOP |
| `test_files_modified` | `test_files_modified`가 `true`이거나, `files_changed`에 `Assets/01_Script/Tests/` 경로가 있다 | 바로 STOP |
| `cannot_run` / `ambiguous` | 위와 같다 | 바로 STOP |

---

## 4. 완료 조건 검증

**서브에이전트 요청** (`subagent_type: "ac-verifier"`): `{기능} {N}`의 완료 조건을 검증한다. 출력은 에이전트 정의의 글 형식 대신 아래 JSON으로 한다. 이번 루프는 화면 연결을 하지 않았으므로 Play 조건은 코드가 없어도 STOP 사유가 아니며, 사람이 볼 것을 적기만 한다.

**JSON**

```json
{
  "stage": "verify",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason_code": null,
  "reason": null,
  "editmode": [
    {
      "condition": "Given 마지막 출석이 어제일 때, When 오늘 받으면, Then 칸이 하나 늘어난다",
      "result": "met",
      "evidence": "AttendanceTests.마지막_출석이_어제면_칸이_1_늘어난다, Attendance.cs:42",
      "missing": null
    }
  ],
  "play": [
    {
      "condition": "Given 출석 보상을 받을 수 있을 때, When 게임에 들어오면, Then 팝업이 자동으로 열린다",
      "result": "missing",
      "what_to_see": "로그인 후 GameScene에 들어오자마자 팝업이 열리는지, Console에 오류가 없는지"
    }
  ],
  "suggested_scenarios": [],
  "files_changed": []
}
```

- `editmode[].result`: `"met"`(✅), `"partial"`(⚠️), `"unmet"`(❌)
- `play[].result`: `"code_present"`, `"partial"`, `"missing"`

**STOP 조건**

| `reason_code` | 조건 |
| --- | --- |
| `ac_not_met` | `editmode` 중 하나라도 `partial`이나 `unmet`이다. `suggested_scenarios`를 STOP 절에 함께 옮긴다(사람이 2단계로 돌아갈지 정한다) |
| `bad_json` | 위와 같다 |

`play`의 결과는 STOP 사유가 아니다. 모두 「Play로 확인」 목록으로 간다.

---

## 5. Refactor

**서브에이전트 요청**: `.claude/skills/tdd-refactor/SKILL.md`를 읽고 `{기능} {N}`으로 따른다. 고칠 목록 승인은 스스로 통과하되, 위험이 「테스트 없음 — Play로 다시 봐야 함」인 항목은 고치지 않고 `skipped`에 넣는다. 사람이 Play로 보지 않는 루프라서다.

**JSON**

```json
{
  "stage": "refactor",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason_code": null,
  "reason": null,
  "baseline_tests": { "passed": 63, "failed": 0 },
  "planned": 3,
  "applied": [{ "item": "Attendance.TryClaim의 매직 넘버 7을 DayCount로", "file": "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs" }],
  "reverted": [{ "item": "…", "why": "예외 메시지가 바뀌어 테스트가 깨짐" }],
  "skipped": [{ "item": "UI_AttendancePopup.Refresh 정리", "why": "테스트 없음 — Play로 다시 봐야 함" }],
  "tests": { "passed": 63, "failed": 0 },
  "files_changed": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"]
}
```

**STOP 조건**

| `reason_code` | 조건 |
| --- | --- |
| `baseline_failing` | 시작할 때 테스트가 하나라도 실패한다 |
| `broken_after_refactor` | 끝났을 때 `tests.failed`가 1 이상이거나, `tests.passed`가 `baseline_tests.passed`보다 적다 |
| `test_files_modified` | `files_changed`에 `Assets/01_Script/Tests/` 경로가 있다 |
| `cannot_run` / `bad_json` | 위와 같다 |

고칠 것이 없으면 `planned: 0`으로 OK다.

---

## 6. 커밋 (이 세션이 직접)

1. 1~5단계 JSON의 `files_changed`를 모두 모은다. Unity가 만든 `.meta`는 같은 자리의 파일이 목록에 있으면 함께 넣는다.
2. `git status --short -uall`의 파일 이름과 비교한다. 목록 밖의 변경이 있으면(무시 목록 제외) STOP(`unexpected_change`). 서브에이전트가 알리지 않은 파일을 고쳤다는 뜻이다.
3. 목록의 파일만 `git add`한다. `git add -A`나 `git add .`는 쓰지 않는다.
4. 메시지는 `feat({기능}): {기능 이름} 이슈 {N} {이슈 제목}` 꼴로 쓴다. 예: `feat(attendance): 출석 이슈 2 하루 한 번 보상 받기`. 끝에는 이 세션의 커밋 attribution 줄을 붙인다.
5. 커밋 검사(Husky)가 막으면 STOP(`commit_rejected`). 훅을 건너뛰지 않는다.
6. 푸시는 하지 않는다. 사람이 결과를 보고 푸시한다.

## STOP

STOP이면 그 자리에서 끝낸다. 사람에게 묻지 않는다.

1. `docs/features/{기능}/issue-{N}.md` 끝에 아래 절을 더한다(이미 있으면 그 아래에 이어 쓴다). 이 세션이 직접 쓴다.

   ```markdown
   ## 자율 루프 STOP

   - 시각: 2026-12-08 14:30
   - 단계: Green (3번째 시도)
   - 코드: tests_failing
   - 이유: AttendanceTests.하루_지나_다시_받으면_2일차다 가 아직 실패한다. 날짜 비교가 시각까지 본다.
   - 지금 상태: 커밋하지 않음. Red 테스트와 Green 일부 구현이 작업 폴더에 남아 있다.
   - 앞 단계 결과: 시나리오 OK, Red OK
   - 더할 시나리오(검증 단계일 때): …
   ```

2. 작업 폴더의 변경은 되돌리지 않는다. 사람이 보고 정한다.
3. 범위를 돌리던 중이면 뒤 이슈는 시작하지 않는다.
4. 멈출 때 Stop 훅(`.claude/hooks/domain-tests.sh`)이 실패한 테스트를 알리며 멈춤을 막을 수 있다. 커밋하지 않은 `4.Domain` 변경과 실패하는 테스트가 남아 있으면 그렇다. 이때 테스트나 코드를 고치지 않는다. 훅이 알린 실패가 STOP 이유와 같은지만 보고, 같다는 한 줄과 STOP 절 위치를 다시 적고 끝낸다.

## 끝날 때

이슈마다 아래를 남긴다. 범위면 이슈 순서대로 이어 쓴다.

```
## 이슈 2 결과: OK (커밋 a1b2c3d)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | |
| 시나리오 | OK | 정상 4, 경계 5, 예외 3, 이미 동작 1 |
| Red | OK | 구현 없음 9, 아직 안 함 2, 이미 동작 1 |
| Green | OK | 2번째 시도, 63개 통과 |
| 검증 | OK | EditMode 3/3 충족 |
| Refactor | OK | 고침 1, 되돌림 0, 건너뜀 1 |
| 커밋 | OK | a1b2c3d, 파일 5개 |

### 사람이 Play로 볼 것
- [ ] Given 출석 보상을 받을 수 있을 때, When 게임에 들어오면, Then 팝업이 자동으로 열린다
  - 코드: 없음(화면 연결 전) / 볼 것: 로그인 후 GameScene에 들어오자마자 팝업이 열리는지
- [ ] (Refactor에서 건너뛴 것) UI_AttendancePopup.Refresh 정리 — Play로 확인한 뒤 /tdd-refactor로 다시

### 사람이 할 일
- 화면 연결(사이클 4단계): Play 목록에서 코드가 「없음」·「부분」인 것
- 푸시
```

STOP으로 끝난 이슈는 표의 그 단계에 `STOP({reason_code})`를 쓰고 뒤 단계는 `-`로 둔다. 「사람이 Play로 볼 것」은 STOP이어도 1단계에서 받은 `play_conditions`로 남긴다.
