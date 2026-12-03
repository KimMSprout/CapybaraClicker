using UnityEngine;

public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");

        GameManager.Instance.AddGold(damage);

        // 붙어 있는 피격 연출을 모두 재생한다
        _feedbackContainer.PlayAll();
    }
}
