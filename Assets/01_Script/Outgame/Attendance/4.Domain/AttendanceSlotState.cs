// 출석 칸 하나가 화면에 어떤 모습으로 보일지 나타내는 상태.
public enum AttendanceSlotState
{
    // 앞으로 받을 칸
    Wait,

    // 오늘 받을 수 있는 칸
    Ready,

    // 이번 주기에서 이미 받은 칸
    Done,
}
