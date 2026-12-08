#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 4.Domain 변경이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 끝내 Claude가 멈추지 못하게 한다.
# jq 없이 bash·grep·awk만 쓴다.

INSTRUCTION="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 1. 훅 입력(JSON)을 읽는다. 같은 실패로 계속 막히지 않게 stop_hook_active가 true면 바로 끝낸다.
input="$(cat)"
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 2. 프로젝트 폴더로 옮긴다.
cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# 3. 커밋하지 않은 변경(새 파일 포함)에 Assets/01_Script 아래 4.Domain 파일이 없으면 아무것도 하지 않는다.
if ! git status --porcelain -uall 2>/dev/null | grep -Eq 'Assets/01_Script/(.+/)?4\.Domain/'; then
    exit 0
fi

# 4. 실행 중인 Editor의 스크립트를 다시 컴파일한다.
compile_output="$(unity recompile --json --no-banner --no-color --non-interactive 2>&1)"
compile_exit=$?
if [ $compile_exit -ne 0 ] || printf '%s' "$compile_output" | grep -Eq '"failed"[[:space:]]*:[[:space:]]*true|"success"[[:space:]]*:[[:space:]]*false'; then
    {
        echo "4.Domain 변경 뒤 컴파일에 실패했습니다 (unity recompile 종료 코드 $compile_exit)."
        # 오류 메시지 줄만 골라 보여 준다. 고를 줄이 없으면 출력 전체를 보여 준다.
        messages="$(printf '%s\n' "$compile_output" | grep -E '"(message|file|line)"' | grep -v 'CLI_UPDATE_AVAILABLE\|새 버전의 Unity CLI')"
        if [ -n "$messages" ]; then
            printf '%s\n' "$messages"
        else
            printf '%s\n' "$compile_output"
        fi
        echo "$INSTRUCTION"
    } >&2
    exit 2
fi

# 5. EditMode 테스트를 돌린다. test run에는 --no-color가 없으므로 넣지 않는다.
#    실패한 테스트가 있으면 CLI는 이름만 주므로, Unity가 남기는 TestResults.xml에서 이유를 읽는다.
#    결과 파일 자리: %USERPROFILE%/AppData/LocalLow/{companyName}/{productName}/TestResults.xml
company="$(grep -m1 -E '^[[:space:]]*companyName:' ProjectSettings/ProjectSettings.asset | sed 's/^[^:]*:[[:space:]]*//' | tr -d '\r')"
product="$(grep -m1 -E '^[[:space:]]*productName:' ProjectSettings/ProjectSettings.asset | sed 's/^[^:]*:[[:space:]]*//' | tr -d '\r')"
results_xml="${USERPROFILE:-$HOME}/AppData/LocalLow/$company/$product/TestResults.xml"
marker="$(mktemp)"
test_output="$(unity command test run --mode editor --json --no-banner --non-interactive --result-only 2>&1)"
test_exit=$?

# 6. 실패한 테스트의 이름과 메시지를 고른다.
failures=""
test_count=0
if [ -f "$results_xml" ] && [ "$results_xml" -nt "$marker" ]; then
    # 방금 돌린 결과 파일이 있으면 test-case마다 결과와 메시지를 읽는다. 여러 줄 메시지는 한 줄로 잇는다.
    failures="$(awk '
        function flush() {
            gsub(/[[:space:]]+/, " ", message)
            print "- " name " [" result "]: " message
            pending = 0; collecting = 0
        }
        /<test-case / {
            name = $0; sub(/.*fullname="/, "", name); sub(/".*/, "", name)
            result = $0; sub(/.* result="/, "", result); sub(/".*/, "", result)
            pending = (result != "Passed" && result != "Skipped" && result != "Inconclusive")
            collecting = 0
        }
        collecting {
            line = $0
            if (line ~ /\]\]>/) { sub(/\]\]>.*/, "", line); message = message " " line; flush() }
            else { message = message " " line }
            next
        }
        /<message><!\[CDATA\[/ && pending {
            message = $0; sub(/.*<!\[CDATA\[/, "", message)
            if (message ~ /\]\]>/) { sub(/\]\]>.*/, "", message); flush() }
            else { collecting = 1 }
        }
        /<\/test-case>/ { pending = 0; collecting = 0 }
    ' "$results_xml")"
    test_count="$(grep -c '<test-case ' "$results_xml")"
else
    # 결과 파일이 없으면 CLI 결과(JSON 배열)에서 Passed가 아닌 테스트를 고른다.
    failures="$(printf '%s\n' "$test_output" | awk '
        /"fullName"[[:space:]]*:/ { name = $0; sub(/^[^:]*:[[:space:]]*"/, "", name); sub(/",?[[:space:]]*$/, "", name) }
        /"status"[[:space:]]*:/   { status = $0; sub(/^[^:]*:[[:space:]]*"/, "", status); sub(/",?[[:space:]]*$/, "", status) }
        /"message"[[:space:]]*:/  {
            message = $0; sub(/^[^:]*:[[:space:]]*/, "", message); sub(/,?[[:space:]]*$/, "", message)
            if (name != "" && status != "Passed" && status != "Skipped" && status != "Inconclusive") {
                print "- " name " [" status "]: " message
            }
            name = ""; status = ""
        }
    ')"
    test_count="$(printf '%s\n' "$test_output" | grep -c '"fullName"')"
fi
rm -f "$marker"

# 7. 실패한 테스트가 있으면 이름과 메시지를 stderr에 적고 2로 끝낸다.
if [ -n "$failures" ]; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트가 실패했습니다."
        printf '%s\n' "$failures"
        echo "$INSTRUCTION"
    } >&2
    exit 2
fi

# 8. 테스트를 돌리지 못했으면(명령 실패, 결과 없음) 통과를 확인할 수 없으니 2로 끝낸다.
if [ $test_exit -ne 0 ] || [ "$test_count" -eq 0 ]; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트를 돌리지 못했습니다 (종료 코드 $test_exit, 결과 $test_count개). Unity Editor가 켜져 있는지 확인하세요."
        printf '%s\n' "$test_output" | head -n 20
        echo "$INSTRUCTION"
    } >&2
    exit 2
fi

exit 0
