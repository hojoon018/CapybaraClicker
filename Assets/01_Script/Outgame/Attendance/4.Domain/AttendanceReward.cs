using System;
using UnityEngine;

// 출석 한 칸의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => _currencyType;

    public double Amount => _amount;

    public Currency ToCurrency()
    {
        // 재화 종류와 양을 재화 값으로 묶는다. 잘못된 값은 Currency 생성자가 막는다.
        return new Currency(_currencyType, _amount);
    }
}
