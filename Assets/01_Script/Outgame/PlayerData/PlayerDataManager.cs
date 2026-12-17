using System.Threading;
using Cysharp.Threading.Tasks;

// 재화와 업그레이드가 함께 쓰는 플레이어 데이터 저장소를 들고, 마지막 변경 뒤 3초가 지나면 서버에 자동 저장한다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 마지막 변경 뒤 저장하기까지 기다리는 시간(초)
    private const float SaveDelaySeconds = 3f;

    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();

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
        string token = AccountManager.Instance.AccessToken;
        _repository = new PlayerDataRepository(token);

        await _repository.LoadAsync();
    }

    private async UniTaskVoid AutoSaveLoop(CancellationToken token)
    {
        while (true)
        {
            // 한 프레임 기다린다. 오브젝트가 사라지면 멈춘다
            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();
            if (isCanceled)
            {
                return;
            }

            // 마지막 변경 뒤 정한 시간이 지났으면 저장한다. 저장이 끝난 뒤에 다시 살핀다
            await _repository.SaveIfIdleAsync(SaveDelaySeconds);
        }
    }
}
