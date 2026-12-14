using System;
using System.Collections.Generic;
using UnityEngine;

// 로그인한 계정의 출석 상태와 일차별 보상을 들고, 오늘 날짜는 IDateProvider에 물어 넘기며, 보상을 받으면 저장한 뒤 이벤트로 알린다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 로딩 단계에서 서버에서 JSON(DTO)으로 받아 기기에 저장해 둔 보상표를 읽는 곳
    private readonly IAttendanceRewardRepository _rewardRepository = new ApiAttendanceRewardRepository();

    // 0번 칸이 1일차 보상이다
    private readonly Currency[] _rewards = new Currency[Attendance.DaysPerCycle];

    private Attendance _attendance;

    // 로그인한 계정의 이메일을 알아야 만들 수 있으므로 Awake에서 만든다
    private IAttendanceRepository _repository;

    // 오늘 날짜를 묻는 곳. 지금은 기기의 현지 날짜를 쓴다
    private readonly IDateProvider _dateProvider = new LocalDateProvider();

    // 출석 상태가 바뀌었거나 날짜가 바뀌었을 수 있으면 알린다. 매니저는 누가 듣는지 모른다.
    public event Action OnAttendanceChanged;

    // 오늘 받을 수 있는 보상이 있는지
    public bool CanClaim => _repository != null && _attendance.CanClaim(_dateProvider.Today);

    // 오늘이 몇 일차인지(1~7)
    public int CurrentDay => _attendance.GetCurrentDay(_dateProvider.Today);

    protected override void Awake()
    {
        base.Awake();

        // 중복이라 지워질 오브젝트면 불러오지 않는다
        if (Instance != this)
        {
            return;
        }

        // 로딩 단계에서 받아 둔 보상표가 없으면 만들 수 없다
        if (!_rewardRepository.TryLoad(out IReadOnlyList<AttendanceReward> rewardTable))
        {
            throw new InvalidOperationException("기기에 저장된 출석 보상표가 없습니다. 로그인 씬에서 시작해 보상표를 받아 주세요.");
        }

        // 보상은 일차마다 한 칸씩, 정확히 7칸이어야 한다
        if (rewardTable.Count != Attendance.DaysPerCycle)
        {
            throw new InvalidOperationException($"출석 보상 테이블에는 {Attendance.DaysPerCycle}칸이 있어야 합니다. (지금 {rewardTable.Count}칸)");
        }

        // 칸마다 재화로 바꾸고, 비어 있거나 0 이하인 보상은 막는다
        for (int i = 0; i < _rewards.Length; i++)
        {
            AttendanceReward reward = rewardTable[i];
            if (reward == null || reward.Amount <= 0)
            {
                throw new InvalidOperationException($"출석 보상 테이블의 {i + 1}일차 보상은 0보다 커야 합니다.");
            }

            _rewards[i] = reward.ToCurrency();
        }

        // 로그인한 계정이 없으면 받은 적 없는 기록으로 두고 저장하지 않는다. 로그인 씬은 CurrencyManager가 연다
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 출석 기록을 불러오지 않습니다.");
            _attendance = new Attendance(null, 0);
            return;
        }

        // 로그인한 이메일로 계정 전용 저장소를 만들고 기록을 불러온다
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);
        _attendance = _repository.Load();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아오면 그 사이 날짜가 바뀌었을 수 있으므로 다시 그리게 알린다
        if (hasFocus)
        {
            OnAttendanceChanged?.Invoke();
        }
    }

    // 그 일차(1~7)의 보상
    public Currency GetReward(int day)
    {
        // 1~7 밖의 일차는 없다
        if (day < 1 || day > Attendance.DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.DaysPerCycle}이어야 합니다.");
        }

        return _rewards[day - 1];
    }

    // 그 일차(1~7) 칸이 오늘 어떤 상태인지
    public AttendanceSlotState GetSlotState(int day)
    {
        return _attendance.GetSlotState(day, _dateProvider.Today);
    }

    // 오늘 일차를 받은 것으로 기록하고 그 보상을 돌려준다. 받을 수 없으면 false를 돌려준다.
    public bool TryClaim(out Currency reward)
    {
        // 받을 수 없으면 기록하지 않는다
        reward = default;
        if (!CanClaim)
        {
            return false;
        }

        // 오늘 일차를 받은 것으로 기록한다
        int day = _attendance.Claim(_dateProvider.Today);

        // 바뀐 기록을 저장한다
        _repository.Save(_attendance);

        // 받은 일차를 로그로 남긴다
        reward = _rewards[day - 1];
        Debug.Log($"출석 {day}일차 보상 : {reward.Type} {reward.ToFormattedString()}");

        // 출석 기록이 바뀌었다고 구독자에게 알린다
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
