using System;
using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage)
    {
        // 대미지가 0 이하면 무시한다
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 얻는다
        GameManager.Instance.AddGold(damage);

        // 연출을 재생한다
        _feedbackContainer.Play();

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
    }
}
