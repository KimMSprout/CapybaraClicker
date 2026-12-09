using System;

// 마지막으로 돌린 날짜와 그날 쓴 횟수로 오늘 남은 횟수를 계산하고, 난수로 당첨 칸을 고르는 룰렛 엔티티.
// 오늘 날짜는 밖에서 받는다. 날짜 차이가 1 이상이면 3번, 0이면 3 − 쓴 횟수, 0 미만(미래 날짜)이면 0번이다.
public class Roulette : IReadOnlyRoulette
{
    public const int SpinsPerDay = 3;
    public const int SlotCount = 6;

    // 돌린 적이 없으면 null이다. 시각 없이 날짜만 들고 있는다.
    public DateTime? LastSpinDate { get; private set; }

    // 마지막으로 돌린 날에 쓴 횟수(0~3). 돌린 적이 없으면 0이다.
    public int UsedCount { get; private set; }

    public Roulette(DateTime? lastSpinDate, int usedCount)
    {
        // 쓴 횟수는 0~3이어야 한다
        if (usedCount < 0 || usedCount > SpinsPerDay)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, $"쓴 횟수는 0~{SpinsPerDay}이어야 합니다.");
        }

        // 돌린 적이 없으면 쓴 횟수도 0이어야 한다
        if (lastSpinDate == null && usedCount != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, "돌린 날짜가 없으면 쓴 횟수는 0이어야 합니다.");
        }

        // 시각은 버리고 날짜만 남긴다
        LastSpinDate = lastSpinDate?.Date;
        UsedCount = usedCount;
    }

    // 0 이상 1 미만의 난수로 당첨 칸 번호(0~5)를 고른다. 칸마다 1/6씩 같은 폭을 맡는다.
    public static int PickSlot(double randomValue)
    {
        // 0 이상 1 미만이 아니면 고를 수 없다. NaN도 여기서 막힌다
        if (!(randomValue >= 0d && randomValue < 1d))
        {
            throw new ArgumentOutOfRangeException(nameof(randomValue), randomValue, "난수는 0 이상 1 미만이어야 합니다.");
        }

        // 난수를 6등분한 구간의 번호가 칸 번호다
        return (int)(randomValue * SlotCount);
    }

    public int GetRemaining(DateTime today)
    {
        // 돌린 적이 없으면 3번 남았다
        if (LastSpinDate == null)
        {
            return SpinsPerDay;
        }

        // 날짜가 미래면(시계를 되돌림) 오늘은 다 쓴 것으로 본다
        int days = (today.Date - LastSpinDate.Value).Days;
        if (days < 0)
        {
            return 0;
        }

        // 날이 바뀌었으면 3번, 같은 날이면 쓴 만큼 뺀 수가 남았다
        return days >= 1 ? SpinsPerDay : SpinsPerDay - UsedCount;
    }

    public bool CanSpin(DateTime today)
    {
        return GetRemaining(today) > 0;
    }

    // 오늘 한 번 쓴 것으로 기록한다. 날이 바뀌었으면 쓴 횟수를 새로 센다.
    public void Spin(DateTime today)
    {
        // 남은 횟수가 없으면 기록하지 않는다
        if (!CanSpin(today))
        {
            throw new InvalidOperationException("오늘은 룰렛을 더 돌릴 수 없습니다.");
        }

        // 같은 날이면 1을 더하고, 날이 바뀌었으면 1부터 센다
        bool isSameDay = LastSpinDate != null && LastSpinDate.Value == today.Date;
        UsedCount = isSameDay ? UsedCount + 1 : 1;
        LastSpinDate = today.Date;
    }
}
