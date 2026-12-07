#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 변경에 4.Domain 파일이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 끝내고, 실패 내용을 stderr로 알린다.
# 외부 도구(jq 등) 없이 bash, git, grep, sed, awk와 unity CLI만 쓴다.

input=$(cat)

# 1. 이미 이 훅 때문에 다시 이어진 응답이면 같은 실패로 계속 막지 않도록 바로 끝낸다
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 2. 프로젝트 루트로 옮긴다
cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# 3. 커밋하지 않은 변경(스테이징, 작업 트리, 새 파일)에 4.Domain 파일이 없으면 끝낸다
changed=$( { git diff --name-only HEAD; git ls-files --others --exclude-standard; } 2>/dev/null \
    | grep -E '^Assets/01_Script/.*/4\.Domain/' )
if [ -z "$changed" ]; then
    exit 0
fi

guide="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# Unity에 연결하지 못한 것처럼 검사 자체를 못 했을 때는 막지 않고 사용자에게만 알린다
notify_skip() {
    printf '{"systemMessage": "4.Domain 테스트 훅: %s 테스트를 돌리지 못했습니다."}\n' "$1"
    exit 0
}

# 4. 컴파일한다
compile_out=$(unity recompile --no-banner --non-interactive --json 2>&1)
if ! printf '%s' "$compile_out" | grep -Eq '"success"[[:space:]]*:[[:space:]]*true'; then
    notify_skip "unity recompile에 실패해(Editor 연결 확인 필요)"
fi
if printf '%s' "$compile_out" | grep -Eq '"(failed|compilationFailed)"[[:space:]]*:[[:space:]]*true'; then
    {
        echo "컴파일 오류가 있어 EditMode 테스트를 돌리지 못했습니다."
        printf '%s\n' "$compile_out" | grep -E '"(message|file|line)"' | sed 's/^[[:space:]]*/  /'
        echo "$guide"
    } >&2
    exit 2
fi

# 5. 결과 XML 위치를 정한다. Unity는 테스트가 끝나면 persistentDataPath/TestResults.xml에 결과를 쓴다
company=$(sed -n 's/^[[:space:]]*companyName:[[:space:]]*//p' ProjectSettings/ProjectSettings.asset | head -n 1 | tr -d '\r')
product=$(sed -n 's/^[[:space:]]*productName:[[:space:]]*//p' ProjectSettings/ProjectSettings.asset | head -n 1 | tr -d '\r')
if [ -d "$HOME/AppData/LocalLow" ]; then
    results="$HOME/AppData/LocalLow/$company/$product/TestResults.xml"
else
    results="$HOME/Library/Application Support/$company/$product/TestResults.xml"
fi
marker=$(mktemp)

# 6. EditMode 테스트를 돌린다
test_out=$(unity command test run --mode editor --no-banner --non-interactive --json 2>&1)
test_rc=$?
if [ "$test_rc" -eq 0 ]; then
    rm -f "$marker"
    exit 0
fi

# 7. 테스트 실패가 아닌 오류(연결 끊김 등)면 막지 않는다
if ! printf '%s' "$test_out" | grep -q 'Tests Failed'; then
    rm -f "$marker"
    notify_skip "unity command test run이 테스트 실패가 아닌 오류로 끝나"
fi

# 8. 실패한 테스트 이름과 메시지를 적고 종료 코드 2로 끝낸다
{
    echo "EditMode 테스트가 실패했습니다."
    if [ -f "$results" ] && [ "$results" -nt "$marker" ]; then
        # 이번 실행의 결과 XML에서 실패한 test-case의 이름과 메시지를 뽑는다
        awk '
            /<test-case / && /result="Failed"/ {
                match($0, /fullname="[^"]*"/)
                name = substr($0, RSTART + 10, RLENGTH - 11)
                infail = 1
                next
            }
            infail && /<message><!\[CDATA\[/ {
                inmsg = 1
                msg = ""
                sub(/.*<message><!\[CDATA\[/, "")
            }
            inmsg {
                line = $0
                done = index(line, "]]>")
                if (done) {
                    line = substr(line, 1, done - 1)
                }
                gsub(/^[ \t]+|[ \t\r]+$/, "", line)
                if (line != "") {
                    msg = (msg == "" ? line : msg " / " line)
                }
                if (done) {
                    print "- " name ": " msg
                    inmsg = 0
                    infail = 0
                }
            }
        ' "$results"
    else
        # 결과 XML을 찾지 못하면 CLI가 알려 준 실패 이름만 적는다
        printf '%s\n' "$test_out" | grep -o 'Tests Failed:[^"]*' | sed 's/^/- /'
    fi
    echo "$guide"
} >&2
rm -f "$marker"
exit 2
