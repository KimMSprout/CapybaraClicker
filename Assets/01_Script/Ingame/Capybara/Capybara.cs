using DG.Tweening;
using UnityEngine;

public class Capybara : MonoBehaviour
{
    private ScaleFeedback _scaleFeedback;
    private FlashFeedback _flashFeedback;

    private void Awake()
    {
        _scaleFeedback = GetComponent<ScaleFeedback>();
        _flashFeedback = GetComponent<FlashFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");

        GameManager.Instance.AddGold(damage);

        _scaleFeedback.PlayScale();
        _flashFeedback.PlayFlash();
    }
}
