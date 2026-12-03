using DG.Tweening;
using UnityEngine;

public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");

        GameManager.Instance.AddGold(damage);

        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play();
        }
    }
}
