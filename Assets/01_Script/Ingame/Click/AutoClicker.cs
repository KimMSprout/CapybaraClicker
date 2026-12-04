using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 시간을 쌓다가 간격이 차면 자동 공격한다
        TickAutoHit();
    }

    // 경과 시간을 더하고, 간격이 지나면 카피바라를 한 번 때린다.
    private void TickAutoHit()
    {
        // 때릴 카피바라가 없으면 아무것도 하지 않는다
        if (_capybara == null)
        {
            return;
        }

        // 경과 시간을 쌓는다
        _elapsed += Time.deltaTime;

        // 아직 간격이 차지 않았으면 기다린다
        if (_elapsed < _interval)
        {
            return;
        }

        // 타이머를 초기화하고 카피바라 위치를 때린다
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}
