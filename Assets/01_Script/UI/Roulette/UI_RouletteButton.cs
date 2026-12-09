using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼. 누르면 룰렛 팝업을 연다.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _popup;

    private void Start()
    {
        // 버튼을 연결한다
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 끊는다
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        // 룰렛 팝업을 연다
        _popup.SetActive(true);
    }
}
