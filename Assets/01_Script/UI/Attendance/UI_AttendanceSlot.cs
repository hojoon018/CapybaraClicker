using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 칸 하나(Slot1~Slot7)에 붙어 보상·일차·상태를 그리는 UI. 매니저를 모른다.
public class UI_AttendanceSlot : MonoBehaviour
{
    // Day는 넘치는 줄을 Amount로 잇는(Linked) 글자다. Day에 두 줄을 넣으면 둘째 줄이 Amount 칸에 보인다.
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _icon;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;
    [SerializeField] private GameObject[] _claimableObjects;
    [SerializeField] private GameObject[] _claimedObjects;

    private void Awake()
    {
        // 필수 칸이 비어 있으면 어느 오브젝트의 어느 칸인지 알린다.
        if (_dayText == null)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendanceSlot)}의 {nameof(_dayText)}가 비어 있습니다.", this);
        }

        if (_icon == null || _goldSprite == null || _gemSprite == null)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendanceSlot)}의 아이콘 칸({nameof(_icon)}, {nameof(_goldSprite)}, {nameof(_gemSprite)})이 비어 있습니다.", this);
        }
    }

    public void Set(AttendanceReward reward, int day, SlotState state)
    {
        // 보상이 없으면 그릴 수 없다.
        if (reward == null)
        {
            throw new ArgumentNullException(nameof(reward));
        }

        // 1~7일차 밖이면 그릴 수 없다.
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {AttendanceRewardTableSO.DayCount}까지여야 합니다.");
        }

        // "3일차\n+1.00M 골드"처럼 적는다. 첫 줄은 Day 칸에, 둘째 줄은 이어진 Amount 칸에 보인다.
        string amount = reward.ToCurrency().ToFormattedString();
        _dayText.text = $"{day}일차\n+{amount} {GetCurrencyName(reward.CurrencyType)}";

        // 보상 재화에 맞는 아이콘으로 바꾼다.
        _icon.sprite = reward.CurrencyType == CurrencyType.Gold ? _goldSprite : _gemSprite;

        // 상태에 맞는 오브젝트만 켠다.
        SetActiveAll(_claimableObjects, state == SlotState.Claimable);
        SetActiveAll(_claimedObjects, state == SlotState.Claimed);
    }

    private static void SetActiveAll(GameObject[] targets, bool isActive)
    {
        // 연결된 오브젝트를 모두 켜거나 끈다.
        foreach (GameObject target in targets)
        {
            if (target != null)
            {
                target.SetActive(isActive);
            }
        }
    }

    private static string GetCurrencyName(CurrencyType type)
    {
        // 재화 종류마다 화면에 적을 이름을 고른다.
        switch (type)
        {
            case CurrencyType.Gold:
                return "골드";
            case CurrencyType.Gem:
                return "젬";
            default:
                return type.ToString();
        }
    }
}
