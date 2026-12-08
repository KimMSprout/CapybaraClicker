using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 카피바라 위의 피버 게이지. 모은 클릭 수를 "1 / 100"으로, 피버 중에는 "Fever!!"와 줄어드는 게이지로 그린다.
public class UI_FeverGauge : MonoBehaviour
{
    private const string FeverText = "Fever!!";

    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _countText;

    private void Start()
    {
        // 게이지가 바뀌면 다시 그린다
        FeverManager.Instance.OnFeverChanged += Refresh;

        // 시작 값을 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있을 때만 구독을 해제한다
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 채운 비율만큼 채움 막대의 오른쪽 기준점을 옮긴다. 비었으면 막대를 숨긴다
        FeverManager fever = FeverManager.Instance;
        RectTransform fillRect = _fill.rectTransform;
        fillRect.anchorMax = new Vector2(fever.FillAmount, fillRect.anchorMax.y);
        _fill.enabled = fever.FillAmount > 0f;

        // 피버 중이면 문구를, 아니면 모은 클릭 수를 적는다
        _countText.text = fever.IsFever ? FeverText : $"{fever.ClickCount} / {fever.RequiredClicks}";
    }
}
