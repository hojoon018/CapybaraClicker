using System;
using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다
public class Capybara : MonoBehaviour
{
    private ScaleFeedback _scaleFeedback;
    private FlashFeedback _flashFeedback;

    private void Awake()
    {
        _scaleFeedback = GetComponentInChildren<ScaleFeedback>();
        _flashFeedback = GetComponentInChildren<FlashFeedback>();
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

        _scaleFeedback.PlayScale();
        _flashFeedback.PlayFlash();
        
        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
    }
}
