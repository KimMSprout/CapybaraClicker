using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업. 6칸의 보상과 남은 횟수를 그리고, 돌리기를 누르면 정해진 당첨 칸에 멈추도록 판을 돌린다.
public class UI_RoulettePopup : MonoBehaviour
{
    private const string NoSpinMessage = "내일 다시 돌릴 수 있어요";
    private const string GemName = "젬";
    private const string GoldName = "골드";

    [SerializeField] private RectTransform _wheel;
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private float _spinDuration = 3f;
    [SerializeField] private int _extraTurns = 4;
    [SerializeField] private Color _highlightColor = new Color(1f, 0.85f, 0.1f);

    private SpinRouletteUseCase _spinUseCase;

    // 판이 지금 몇 도 돌아가 있는지. 다음 회전은 여기서 이어서 돈다
    private float _wheelAngle;

    // 판이 도는 동안에는 돌리기와 닫기를 막는다
    private bool _isSpinning;

    // 강조한 칸과 그 칸의 원래 색. 강조한 칸이 없으면 -1이다
    private int _highlightedSlot = -1;
    private Color _amountColor;

    // Start가 끝나 구독을 마쳤는지. 처음 켜질 때는 Start가 그린다
    private bool _isStarted;

    private void Start()
    {
        _spinUseCase = new SpinRouletteUseCase();
        _wheelAngle = _wheel.localEulerAngles.z;
        _amountColor = _amountTexts[0].color;

        // 돌리기 버튼과 닫기 버튼을 연결한다
        _spinButton.onClick.AddListener(OnSpinButtonClicked);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);

        // 칸마다 보상 글자를 그린다. 보상은 플레이 중에 바뀌지 않으므로 한 번만 그린다
        for (int i = 0; i < _amountTexts.Length; i++)
        {
            _amountTexts[i].text = RouletteManager.Instance.GetReward(i).ToFormattedString();
        }

        // 룰렛 기록이 바뀌면 다시 그린다
        RouletteManager.Instance.OnRouletteChanged += Refresh;

        // 시작 값을 한 번 그린다
        Refresh();
        _isStarted = true;
    }

    private void OnEnable()
    {
        // 닫혀 있는 동안 날짜가 바뀌었을 수 있으므로 다시 열 때 오늘 날짜로 그린다
        if (_isStarted)
        {
            Refresh();
        }
    }

    private void OnDestroy()
    {
        // 트윈과 버튼 연결을 끊는다
        _wheel.DOKill();
        _spinButton.onClick.RemoveListener(OnSpinButtonClicked);
        _closeButton.onClick.RemoveListener(OnCloseButtonClicked);

        // 매니저가 남아 있을 때만 구독을 해제한다
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= Refresh;
        }
    }

    private void OnSpinButtonClicked()
    {
        // 도는 중이거나 더 돌릴 수 없으면 누르지 않은 것으로 본다
        if (_isSpinning || !_spinUseCase.CanExecute())
        {
            return;
        }

        // 지난 결과를 먼저 지운다. 실행 중 이벤트로 그리는 안내 글은 지우지 않도록 실행 앞에서 지운다
        ClearHighlight();
        _messageText.text = string.Empty;

        // 누르는 순간 당첨 칸이 정해지고 기록과 지급이 끝난다
        if (!_spinUseCase.Execute(out int slotIndex))
        {
            return;
        }

        // 도는 동안 두 버튼을 막는다
        _isSpinning = true;
        _spinButton.interactable = false;
        _closeButton.interactable = false;

        // 당첨 칸이 화살표(맨 위)에 오도록, 지금 각도에서 시계 방향으로 4바퀴 더 돈 자리를 목표로 잡는다
        float slotAngle = GetSlotAngle(slotIndex);
        float remainToTop = Mathf.Repeat(slotAngle + _wheelAngle, 360f);
        float targetAngle = _wheelAngle - 360f * _extraTurns - remainToTop;

        // 점점 느려지며 목표 각도까지 돌린다
        _wheel.DOLocalRotate(new Vector3(0f, 0f, targetAngle), _spinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.OutCubic)
            .OnComplete(() => OnSpinCompleted(slotIndex, targetAngle));
    }

    private void OnSpinCompleted(int slotIndex, float targetAngle)
    {
        // 멈춘 각도를 360도 안으로 맞춰 기억한다
        _wheelAngle = Mathf.Repeat(targetAngle, 360f);
        _wheel.localEulerAngles = new Vector3(0f, 0f, _wheelAngle);
        _isSpinning = false;

        // 당첨 칸을 강조하고 받은 보상을 알린다
        Currency reward = RouletteManager.Instance.GetReward(slotIndex);
        _highlightedSlot = slotIndex;
        _amountTexts[slotIndex].color = _highlightColor;
        _amountTexts[slotIndex].transform.DOPunchScale(Vector3.one * 0.3f, 0.4f);
        string currencyName = reward.Type == CurrencyType.Gem ? GemName : GoldName;
        _messageText.text = $"{currencyName} {reward.ToFormattedString()}개 획득!";

        // 남은 횟수에 맞게 버튼을 다시 켠다
        _spinButton.interactable = _spinUseCase.CanExecute();
        _closeButton.interactable = true;
    }

    private void OnCloseButtonClicked()
    {
        // 도는 중에는 닫지 않는다
        if (_isSpinning)
        {
            return;
        }

        // 팝업을 닫는다
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 남은 횟수를 그린다
        int remaining = RouletteManager.Instance.RemainingSpins;
        _remainingText.text = $"남은 횟수: {remaining}/{Roulette.SpinsPerDay}";

        // 다 썼으면 안내 글을 띄운다. 결과 글은 판이 멈출 때 따로 띄운다
        if (remaining == 0)
        {
            _messageText.text = NoSpinMessage;
        }

        // 도는 중에는 버튼을 켜지 않는다. 멈출 때 다시 켠다
        if (!_isSpinning)
        {
            _spinButton.interactable = remaining > 0 && _spinUseCase.CanExecute();
            _closeButton.interactable = true;
        }
    }

    // 그 칸이 판 가운데에서 맨 위로부터 반시계 방향으로 몇 도에 놓였는지. 프리팹의 Amount 위치로 계산한다
    private float GetSlotAngle(int slotIndex)
    {
        Vector2 position = _amountTexts[slotIndex].rectTransform.anchoredPosition;
        return Mathf.Atan2(-position.x, position.y) * Mathf.Rad2Deg;
    }

    private void ClearHighlight()
    {
        // 강조한 칸의 색을 되돌린다
        if (_highlightedSlot < 0)
        {
            return;
        }

        _amountTexts[_highlightedSlot].color = _amountColor;
        _amountTexts[_highlightedSlot].transform.localScale = Vector3.one;
        _highlightedSlot = -1;
    }
}
