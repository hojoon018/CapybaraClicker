using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. Inspector(SO)나 서버 표(DTO)로 넣고 코드에서는 읽기만 한다.
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [SerializeField] private string _descriptionFormat;
    [SerializeField] private CurrencyType _costCurrencyType;
    [SerializeField] private double _baseCost;
    [SerializeField] private double _costGrowthRate;
    [SerializeField] private double _effectPerLevel;
    [SerializeField] private int _maxLevel;

    // Inspector에서 SO 목록에 새 줄을 만들 때 Unity가 쓰는 빈 생성자다.
    public UpgradeSpec()
    {
    }

    // 서버 표처럼 코드에서 값을 받아 한 줄을 만든다. 값 검사는 Upgrade 생성자가 한다.
    public UpgradeSpec(
        UpgradeType type,
        string name,
        string descriptionFormat,
        CurrencyType costCurrencyType,
        double baseCost,
        double costGrowthRate,
        double effectPerLevel,
        int maxLevel)
    {
        // 받은 값을 그대로 담는다.
        _type = type;
        _name = name;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }

    public UpgradeType Type => _type;

    public string Name => _name;

    public string DescriptionFormat => _descriptionFormat;

    public CurrencyType CostCurrencyType => _costCurrencyType;

    public double BaseCost => _baseCost;

    public double CostGrowthRate => _costGrowthRate;

    public double EffectPerLevel => _effectPerLevel;

    public int MaxLevel => _maxLevel;
}
