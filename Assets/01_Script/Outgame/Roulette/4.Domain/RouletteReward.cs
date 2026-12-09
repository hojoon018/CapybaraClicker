using System;
using UnityEngine;

// 룰렛 한 칸의 기획 값(재화 종류, 양, 확률). Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class RouletteReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // 이 칸이 나올 확률(퍼센트 정수). 모든 칸의 합은 100이어야 한다.
    [SerializeField] private int _weight;

    public CurrencyType CurrencyType => _currencyType;

    public double Amount => _amount;

    public int Weight => _weight;

    public Currency ToCurrency()
    {
        // 재화 종류와 양을 재화 값으로 묶는다. 잘못된 값은 Currency 생성자가 막는다.
        return new Currency(_currencyType, _amount);
    }
}
