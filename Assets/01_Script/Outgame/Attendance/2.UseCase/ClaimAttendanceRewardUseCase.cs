// 오늘의 출석을 기록하고 그 일차의 보상을 재화로 지급한다.
public class ClaimAttendanceRewardUseCase
{
    public bool CanExecute()
    {
        // 오늘 받을 보상이 있는지 출석 매니저에 묻는다
        return AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 하지 않는다
        if (!CanExecute())
        {
            return false;
        }

        // 출석을 먼저 기록해 저장한다. 중간에 앱이 꺼져도 보상을 두 번 받지 않는다
        if (!AttendanceManager.Instance.TryClaim(out Currency reward))
        {
            return false;
        }

        // 그 일차의 보상을 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
