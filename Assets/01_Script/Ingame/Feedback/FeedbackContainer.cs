using UnityEngine;

// 자신과 자식에 붙은 IFeedback들을 모아 한 번에 재생한다.
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자신과 자식에 붙은 피드백을 모두 찾아 둔다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        // 모아 둔 피드백에 타격 정보를 넘겨 차례로 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
