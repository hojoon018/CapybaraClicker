using UnityEngine;

// 자식의 IFeedback을 모아 한 번에 재생하는 컨테이너
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자식 오브젝트의 피드백을 모두 찾아둔다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Play(ClickInfo clickInfo)
    {
        // 모은 피드백을 차례로 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
