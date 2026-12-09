using System;
using UnityEngine;

// 로그인한 계정의 룰렛 기록과 칸별 보상을 들고, 돌리면 당첨 칸을 고르고 기록을 저장한 뒤 이벤트로 알린다.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteRewardTableSO _rewardTable;

    // 0번 칸이 프리팹의 Amount0이다
    private readonly Currency[] _rewards = new Currency[Roulette.SlotCount];

    private Roulette _roulette;

    // 로그인한 계정의 이메일을 알아야 만들 수 있으므로 Awake에서 만든다
    private IRouletteRepository _repository;

    // 오늘 날짜를 묻는 곳. 출석과 같은 기기 현지 날짜를 쓴다
    private readonly IDateProvider _dateProvider = new LocalDateProvider();

    // 룰렛 기록이 바뀌면 알린다. 매니저는 누가 듣는지 모른다.
    public event Action OnRouletteChanged;

    // 오늘 더 돌릴 수 있는지. 로그인한 계정이 없으면 돌릴 수 없다
    public bool CanSpin => _repository != null && _roulette.CanSpin(_dateProvider.Today);

    // 오늘 남은 횟수(0~3). 로그인한 계정이 없으면 0이다
    public int RemainingSpins => _repository != null ? _roulette.GetRemaining(_dateProvider.Today) : 0;

    protected override void Awake()
    {
        base.Awake();

        // 중복이라 지워질 오브젝트면 불러오지 않는다
        if (Instance != this)
        {
            return;
        }

        // 보상 테이블이 연결되지 않았으면 만들 수 없다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException($"{nameof(RouletteManager)}에 룰렛 보상 테이블이 연결되지 않았습니다.");
        }

        // 보상은 칸마다 하나씩, 정확히 6칸이어야 한다
        if (_rewardTable.Rewards.Count != Roulette.SlotCount)
        {
            throw new InvalidOperationException($"룰렛 보상 테이블에는 {Roulette.SlotCount}칸이 있어야 합니다. (지금 {_rewardTable.Rewards.Count}칸)");
        }

        // 칸마다 재화로 바꾸고, 비어 있거나 0 이하인 보상은 막는다
        for (int i = 0; i < _rewards.Length; i++)
        {
            RouletteReward reward = _rewardTable.Rewards[i];
            if (reward == null || reward.Amount <= 0)
            {
                throw new InvalidOperationException($"룰렛 보상 테이블의 {i}번 칸 보상은 0보다 커야 합니다.");
            }

            _rewards[i] = reward.ToCurrency();
        }

        // 로그인한 계정이 없으면 돌릴 수 없는 상태로 두고 저장하지 않는다. 로그인 씬은 CurrencyManager가 연다
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 룰렛 기록을 불러오지 않습니다.");
            _roulette = new Roulette(null, 0);
            return;
        }

        // 로그인한 이메일로 계정 전용 저장소를 만들고 기록을 불러온다
        _repository = new PlayerPrefsRouletteRepository(AccountManager.Instance.Email);
        _roulette = _repository.Load();
    }

    // 그 칸(0~5)의 보상
    public Currency GetReward(int slotIndex)
    {
        // 0~5 밖의 칸은 없다
        if (slotIndex < 0 || slotIndex >= Roulette.SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex), slotIndex, $"칸 번호는 0~{Roulette.SlotCount - 1}이어야 합니다.");
        }

        return _rewards[slotIndex];
    }

    // 당첨 칸을 고르고 오늘 한 번 쓴 것으로 저장한 뒤, 칸 번호와 보상을 돌려준다. 돌릴 수 없으면 false를 돌려준다.
    public bool TrySpin(out int slotIndex, out Currency reward)
    {
        // 돌릴 수 없으면 기록하지 않는다
        slotIndex = -1;
        reward = default;
        if (!CanSpin)
        {
            return false;
        }

        // 누르는 순간 당첨 칸을 고른다. Random.value는 1이 나올 수 있으므로 1 미만으로 맞춘다
        double randomValue = Math.Min(UnityEngine.Random.value, 0.9999999d);
        slotIndex = Roulette.PickSlot(randomValue);

        // 오늘 한 번 쓴 것으로 기록하고 바로 저장한다
        _roulette.Spin(_dateProvider.Today);
        _repository.Save(_roulette);

        // 당첨 칸을 로그로 남긴다
        reward = _rewards[slotIndex];
        Debug.Log($"룰렛 {slotIndex}번 칸 당첨 : {reward.Type} {reward.ToFormattedString()} (남은 횟수 {RemainingSpins}/{Roulette.SpinsPerDay})");

        // 룰렛 기록이 바뀌었다고 구독자에게 알린다
        OnRouletteChanged?.Invoke();
        return true;
    }
}
