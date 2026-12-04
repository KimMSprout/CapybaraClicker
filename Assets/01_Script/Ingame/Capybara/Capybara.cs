using UnityEngine;

public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 이번 타격의 정보를 하나로 묶는다
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);

        Debug.Log($"카피바라를 때렸다! 데미지 {clickInfo.Damage}");

        // 대미지만큼 골드를 얻는다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, clickInfo.Damage));

        // 붙어 있는 피격 연출에 타격 정보를 넘겨 모두 재생한다
        _feedbackContainer.PlayAll(clickInfo);
    }
}
