using TMPro;
using UnityEngine;

// GameManager의 재화가 바뀔 때마다 골드와 젬 텍스트를 다시 그린다.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 시작 값을 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 이미 사라졌으면 해제할 것이 없다
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 재화 변경 이벤트 구독을 해제한다
        CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
    }

    private void Refresh()
    {
        // 현재 골드와 젬을 텍스트에 적는다
        _goldText.text = CurrencyManager.Instance.Get(CurrencyType.Gold).ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Get(CurrencyType.Gem).ToFormattedString();
    }
}
