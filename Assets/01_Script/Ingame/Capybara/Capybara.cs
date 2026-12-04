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

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 대미지가 0 이하면 무시한다
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 얻는다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 클릭 정보를 만들어 연출에 전달한다
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);
        _feedbackContainer.Play(clickInfo);

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
    }
}
