using System;
using UnityEngine;

// 출석 한 칸의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
    public CurrencyType CurrencyType => throw new NotImplementedException();

    // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
    public double Amount => throw new NotImplementedException();

    public Currency ToCurrency()
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }
}
