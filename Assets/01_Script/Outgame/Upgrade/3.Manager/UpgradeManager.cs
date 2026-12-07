using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 기획 테이블과 로그인한 계정의 저장 레벨로 업그레이드를 만들어 들고, 레벨이 오르면 이벤트로 알린다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 로그인한 계정의 이메일을 알아야 만들 수 있으므로 Awake에서 만든다
    private IUpgradeRepository _repository;

    // 업그레이드 레벨이 바뀌면 알린다. 매니저는 누가 듣는지 모른다.
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복이라 지워질 오브젝트면 테이블을 읽지 않는다
        if (Instance != this)
        {
            return;
        }

        // 테이블이 연결되지 않았으면 만들 수 없다
        if (_specTable == null)
        {
            throw new InvalidOperationException($"{nameof(UpgradeManager)}에 업그레이드 테이블이 연결되지 않았습니다.");
        }

        // 종류마다 몇 줄씩 있는지 센다
        int typeCount = Enum.GetValues(typeof(UpgradeType)).Length;
        int[] counts = new int[typeCount];
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException("업그레이드 테이블에 비어 있는 줄이 있습니다.");
            }

            if ((int)spec.Type < 0 || (int)spec.Type >= typeCount)
            {
                throw new InvalidOperationException($"업그레이드 테이블에 정의되지 않은 종류가 있습니다. (Type = {(int)spec.Type})");
            }

            counts[(int)spec.Type]++;
        }

        // 빠진 종류와 겹친 종류를 모은다
        List<string> missing = new List<string>();
        List<string> duplicated = new List<string>();
        for (int i = 0; i < typeCount; i++)
        {
            if (counts[i] == 0)
            {
                missing.Add(((UpgradeType)i).ToString());
            }
            else if (counts[i] > 1)
            {
                duplicated.Add($"{(UpgradeType)i}({counts[i]}줄)");
            }
        }

        // 종류마다 한 줄씩이 아니면 무엇이 문제인지 적어 막는다
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 종류마다 한 줄씩 있어야 합니다. 빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}]");
        }

        // 로그인한 계정이 없으면 모두 0레벨로 만들어 두고 로그인 씬을 연다
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning($"로그인한 계정이 없어 {LoginSceneName}을 엽니다.");
            foreach (UpgradeSpec spec in _specTable.Specs)
            {
                _upgrades.Add(spec.Type, new Upgrade(spec, 0));
            }

            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 계정 전용 저장소를 만든다
        _repository = new PlayerPrefsUpgradeRepository(AccountManager.Instance.Email);

        // 줄마다 저장된 레벨로 업그레이드를 만든다. 기획에서 최대 레벨이 줄었으면 그 안으로 맞춘다
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int level = Mathf.Clamp(_repository.Load(spec.Type), 0, spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }
    }

    // 직접 클릭 한 번의 대미지. 읽을 때마다 지금 레벨로 계산한다.
    public double ClickPower =>
        (1 + _upgrades[UpgradeType.ClickFlat].Effect)
        * (1 + _upgrades[UpgradeType.ClickPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 오리 자동 공격 한 번의 대미지. 읽을 때마다 지금 레벨로 계산한다.
    public double AutoPower =>
        (1 + _upgrades[UpgradeType.AutoFlat].Effect)
        * (1 + _upgrades[UpgradeType.AutoPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 밖에는 읽기 전용으로만 내준다. 레벨은 TryLevelUp으로만 올린다.
    public IReadOnlyUpgrade Get(UpgradeType type) => _upgrades[type];

    // 그 종류의 레벨을 하나 올린다. 최대 레벨이면 올리지 않고 false를 돌려준다.
    public bool TryLevelUp(UpgradeType type)
    {
        // 레벨을 올리지 못했으면 알리지 않는다
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 레벨을 저장한다
        _repository.Save(upgrade);

        // 레벨이 올랐다고 구독자에게 알린다
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
