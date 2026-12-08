using System;
using UnityEngine;

// 피버 게이지를 들고 직접 클릭을 세며, 피버 중에는 시간을 줄이고 대미지 배율을 내준다. 바뀌면 이벤트로 알린다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [Header("기획 값")]
    [SerializeField] private int _requiredClicks = 100;
    [SerializeField] private float _duration = 5f;
    [SerializeField] private double _damageMultiplier = 2;

    private FeverGauge _gauge;

    // 클릭 수, 피버 여부, 남은 시간이 바뀌면 알린다. 피버 중에는 매 프레임 알린다
    public event Action OnFeverChanged;

    public bool IsFever => _gauge.IsFever;
    public int ClickCount => _gauge.ClickCount;
    public int RequiredClicks => _gauge.RequiredClicks;
    public float FillAmount => _gauge.FillAmount;

    // 직접 클릭 대미지에 곱할 배율. 피버가 아니면 1이다
    public double DamageMultiplier => _gauge.IsFever ? _damageMultiplier : 1;

    protected override void Awake()
    {
        base.Awake();

        // Inspector의 기획 값으로 게이지를 만든다. 잘못된 값이면 FeverGauge가 예외를 던진다
        _gauge = new FeverGauge(_requiredClicks, _duration);
    }

    private void Update()
    {
        // 피버가 아니면 할 일이 없다
        if (!_gauge.IsFever)
        {
            return;
        }

        // 피버 시간을 줄이고 게이지가 바뀌었다고 알린다
        _gauge.Tick(Time.deltaTime);
        OnFeverChanged?.Invoke();
    }

    // 카피바라를 직접 클릭한 뒤 부른다. 피버 중의 클릭은 세지 않는다
    public void AddClick()
    {
        // 센 클릭일 때만 알린다
        if (_gauge.AddClick())
        {
            OnFeverChanged?.Invoke();
        }
    }
}
