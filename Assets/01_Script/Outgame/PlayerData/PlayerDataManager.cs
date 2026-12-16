using System;
using System.Threading;
using Cysharp.Threading.Tasks;

// 재화와 업그레이드가 함께 쓰는 플레이어 데이터 저장소를 들고, 바뀐 데이터를 3초마다 서버에 자동 저장한다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 자동 저장 간격(초)
    private const float AutoSaveIntervalSeconds = 3f;

    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();

        _repository = new PlayerDataRepository();

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // 중복이라 지워질 오브젝트면 자동 저장을 돌리지 않는다
        if (Instance != this)
        {
            return;
        }

        // 오브젝트가 사라질 때까지 자동 저장을 돌린다
        AutoSaveLoop(this.GetCancellationTokenOnDestroy()).Forget();
    }

    public async UniTask LoadAsync()
    {
        _repository = new PlayerDataRepository();

        await _repository.LoadAsync();
    }

    private async UniTaskVoid AutoSaveLoop(CancellationToken token)
    {
        while (true)
        {
            // 정한 간격만큼 기다린다. 오브젝트가 사라지면 멈춘다
            bool isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(AutoSaveIntervalSeconds), cancellationToken: token)
                .SuppressCancellationThrow();
            if (isCanceled)
            {
                return;
            }

            // 바뀐 것이 있으면 저장한다. 저장이 끝난 뒤에 다음 간격을 센다
            await _repository.SaveIfDirtyAsync();
        }
    }
}
