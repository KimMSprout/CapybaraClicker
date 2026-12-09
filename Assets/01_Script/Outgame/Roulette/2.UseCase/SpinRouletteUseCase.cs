// 룰렛을 한 번 돌려 기록을 저장하고, 당첨 칸의 보상을 재화로 지급한 뒤 칸 번호를 돌려준다.
public class SpinRouletteUseCase
{
    public bool CanExecute()
    {
        // 오늘 더 돌릴 수 있는지 룰렛 매니저에 묻는다
        return RouletteManager.Instance.CanSpin;
    }

    public bool Execute(out int slotIndex)
    {
        // 돌릴 수 없으면 아무것도 하지 않는다
        slotIndex = -1;
        if (!CanExecute())
        {
            return false;
        }

        // 룰렛 기록을 먼저 저장한다. 중간에 앱이 꺼져도 보상을 두 번 받지 않는다
        if (!RouletteManager.Instance.TrySpin(out slotIndex, out Currency reward))
        {
            return false;
        }

        // 당첨 칸의 보상을 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
