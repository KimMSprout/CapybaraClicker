#!/bin/sh
# 커밋 메시지 첫 줄이 "<type>: <설명>" 형식인지 검사한다.
# 허용 type: feat, fix, refactor, asset, docs, test, chore

msg_file="$1"
first_line=$(head -n 1 "$msg_file" | tr -d '\r')

# git이 자동으로 만드는 병합/되돌리기 메시지는 통과시킨다.
case "$first_line" in
  "Merge "*|"Revert "*) exit 0 ;;
esac

if printf '%s\n' "$first_line" | grep -Eq '^(feat|fix|refactor|asset|docs|test|chore): [^ ].*$'; then
  exit 0
fi

echo "커밋 메시지 형식이 올바르지 않습니다: \"$first_line\""
echo "형식: <type>: <설명>   (콜론 뒤 공백 한 칸)"
echo "type: feat | fix | refactor | asset | docs | test | chore"
echo "예:   feat: 카피바라 클릭 구현"
exit 1
