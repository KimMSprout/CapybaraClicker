using UnityEngine;
using UnityEngine.UI;

// HUD의 달력 버튼. 누르면 출석체크 팝업을 열고, 오늘 받을 보상이 있을 때만 빨간 점을 켠다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private GameObject _popup;

    private void Start()
    {
        // 버튼을 연결한다
        _button.onClick.AddListener(OnButtonClicked);

        // 출석 기록이 바뀌면 빨간 점을 다시 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;

        // 시작 값을 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 연결을 끊는다
        _button.onClick.RemoveListener(OnButtonClicked);

        // 매니저가 남아 있을 때만 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnButtonClicked()
    {
        // 출석체크 팝업을 연다
        _popup.SetActive(true);
    }

    private void Refresh()
    {
        // 오늘 받을 보상이 있을 때만 빨간 점을 켠다
        _redDot.SetActive(AttendanceManager.Instance.CanClaim);
    }
}
