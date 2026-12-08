using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 한 칸. 일차·보상·상태를 받아 글자와 아이콘을 적고, 상태에 맞는 자식을 켜고 끈다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;

    // 프리팹에서 Day 글자는 Amount 글자와 Linked 오버플로로 이어져 있어, 둘째 줄이 Amount 자리에 그려진다
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;

    public Button Button => _button;

    public void Draw(int day, Currency reward, string currencyName, Sprite coinSprite, AttendanceSlotState state)
    {
        // 첫 줄에 일차, 둘째 줄에 보상 금액과 재화 이름을 적고 재화 아이콘을 바꾼다
        _dayText.text = $"{day}일차\n+{reward.ToFormattedString()} {currencyName}";
        _coinImage.sprite = coinSprite;

        // 받을 수 있는 칸은 노란 하이라이트를, 받은 칸은 체크와 회색 덮개를 켠다
        _highlight.SetActive(state == AttendanceSlotState.Ready);
        _check.SetActive(state == AttendanceSlotState.Done);
    }
}
