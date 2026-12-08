using System;

// 직접 클릭 수를 모아 피버에 들어가고, 피버 시간이 다 줄면 끝내는 게이지 규칙. 씬과 시간을 모르고 받은 값으로만 계산한다.
public class FeverGauge
{
    // 피버에 들어가는 데 필요한 클릭 수
    public int RequiredClicks { get; }

    // 피버가 이어지는 시간(초)
    public float Duration { get; }

    // 지금까지 모은 클릭 수. 피버 중에는 RequiredClicks에 머문다
    public int ClickCount { get; private set; }

    public bool IsFever { get; private set; }

    // 피버가 끝나기까지 남은 시간(초). 피버가 아니면 0이다
    public float RemainingTime { get; private set; }

    // 게이지가 찬 비율(0~1). 모으는 중에는 클릭 수, 피버 중에는 남은 시간으로 정한다
    public float FillAmount => IsFever ? RemainingTime / Duration : (float)ClickCount / RequiredClicks;

    public FeverGauge(int requiredClicks, float duration)
    {
        // 필요한 클릭 수는 1 이상이어야 한다
        if (requiredClicks < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(requiredClicks), requiredClicks, "피버에 필요한 클릭 수는 1 이상이어야 합니다.");
        }

        // 피버 시간은 0보다 길어야 한다
        if (duration <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), duration, "피버 시간은 0초보다 길어야 합니다.");
        }

        RequiredClicks = requiredClicks;
        Duration = duration;
    }

    // 클릭 하나를 센다. 센 클릭이면 true, 피버 중이라 세지 않았으면 false다
    public bool AddClick()
    {
        // 피버 중의 클릭은 세지 않는다
        if (IsFever)
        {
            return false;
        }

        // 클릭을 세고, 다 모았으면 피버에 들어간다
        ClickCount++;
        if (ClickCount >= RequiredClicks)
        {
            IsFever = true;
            RemainingTime = Duration;
        }

        return true;
    }

    // 흐른 시간만큼 피버 시간을 줄이고, 다 줄면 피버를 끝내고 게이지를 비운다
    public void Tick(float deltaTime)
    {
        // 시간은 거꾸로 흐르지 않는다
        if (deltaTime < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, "흐른 시간은 0 이상이어야 합니다.");
        }

        // 피버가 아니면 줄일 시간이 없다
        if (!IsFever)
        {
            return;
        }

        // 남은 시간을 줄이고, 다 줄었으면 처음 상태로 돌아간다
        RemainingTime -= deltaTime;
        if (RemainingTime <= 0f)
        {
            IsFever = false;
            RemainingTime = 0f;
            ClickCount = 0;
        }
    }
}
