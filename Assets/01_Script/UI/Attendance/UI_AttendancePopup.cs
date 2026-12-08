using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석체크 팝업. 7칸과 안내 글을 출석 매니저 값으로 그리고, 오늘 칸이나 수령 버튼을 누르면 보상을 받는다.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ReadyMessage = "오늘 출석 보상을 받으세요.";
    private const string DoneMessage = "내일 또 만나요!";
    private const string GoldName = "골드";
    private const string GemName = "젬";

    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;

    private ClaimAttendanceRewardUseCase _claimUseCase;

    // Start가 끝나 구독을 마쳤는지. 처음 켜질 때는 Start가 그린다
    private bool _isStarted;

    private void Start()
    {
        _claimUseCase = new ClaimAttendanceRewardUseCase();

        // 수령 버튼, 닫기 버튼, 칸마다의 버튼을 연결한다
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            _slots[i].Button.onClick.AddListener(() => OnSlotClicked(day));
        }

        // 출석 기록이 바뀌면 다시 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;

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
        // 버튼 연결을 끊는다
        _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
        foreach (UI_AttendanceSlot slot in _slots)
        {
            slot.Button.onClick.RemoveAllListeners();
        }

        // 매니저가 남아 있을 때만 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnClaimButtonClicked()
    {
        // 오늘 보상을 받는다. 받을 수 없으면 유스케이스가 막는다
        _claimUseCase.Execute();
    }

    private void OnSlotClicked(int day)
    {
        // 오늘 받을 수 있는 칸을 눌렀을 때만 보상을 받는다
        if (AttendanceManager.Instance.GetSlotState(day) != AttendanceSlotState.Ready)
        {
            return;
        }

        _claimUseCase.Execute();
    }

    private void OnCloseButtonClicked()
    {
        // 팝업을 닫는다
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 칸마다 일차, 보상, 오늘의 상태를 그린다
        AttendanceManager manager = AttendanceManager.Instance;
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = manager.GetReward(day);
            bool isGem = reward.Type == CurrencyType.Gem;
            _slots[i].Draw(day, reward, isGem ? GemName : GoldName, isGem ? _gemSprite : _goldSprite, manager.GetSlotState(day));
        }

        // 받을 수 있을 때만 수령 버튼을 켜고, 안내 글을 바꾼다
        bool canClaim = _claimUseCase.CanExecute();
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? ReadyMessage : DoneMessage;
    }
}
