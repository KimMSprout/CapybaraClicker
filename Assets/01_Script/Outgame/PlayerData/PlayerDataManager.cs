using System.Threading;
using Cysharp.Threading.Tasks;

// 재화와 업그레이드가 함께 쓰는 플레이어 데이터 저장소를 들고, 마지막 변경 뒤 3초가 지나면 서버에 자동 저장한다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 마지막 변경 뒤 저장하기까지 기다리는 시간(초)
    private const float SaveDelaySeconds = 3f;

    private PlayerDataRepository _repository;
    private bool _isAutoSaving;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 로그인한 계정의 토큰으로 저장소를 만들고 서버에서 불러온다
        string token = AccountManager.Instance.AccessToken;
        _repository = new PlayerDataRepository(token);

        await _repository.LoadAsync();

        // 이미 자동 저장이 돌고 있으면 하나 더 만들지 않는다
        if (_isAutoSaving)
        {
            return;
        }

        // 로드가 끝난 뒤부터 오브젝트가 사라질 때까지 자동 저장을 돌린다
        _isAutoSaving = true;
        AutoSaveLoop(this.GetCancellationTokenOnDestroy()).Forget();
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
