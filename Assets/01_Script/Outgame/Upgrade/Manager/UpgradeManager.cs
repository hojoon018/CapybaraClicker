using System;
using System.Collections.Generic;
using UnityEngine;

// 기획 테이블로 업그레이드 다섯 종류를 만들어 들고, 레벨이 오르면 구독자에게 알리는 매니저
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 업그레이드 레벨이 바뀌었을 때 바뀐 종류를 알린다. 구독자가 누구인지는 모른다
    public event Action<UpgradeType> OnUpgradeChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 파괴될 인스턴스면 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // 테이블이 연결되지 않았으면 만들 수 없다
        if (_specTable == null)
        {
            throw new InvalidOperationException($"{nameof(UpgradeManager)}에 {nameof(UpgradeSpecTableSO)}가 연결되지 않았습니다.");
        }

        // 종류마다 몇 줄 있는지 센다
        var counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException("업그레이드 테이블에 비어 있는 줄이 있습니다.");
            }

            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다
        var missing = new List<UpgradeType>();
        var duplicated = new List<string>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0)
            {
                missing.Add(type);
            }
            else if (count > 1)
            {
                duplicated.Add($"{type}({count}개)");
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 문제인지 적어 예외를 던진다
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 다섯 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }

        // 줄마다 레벨 0의 업그레이드를 만든다
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            _upgrades[spec.Type] = new Upgrade(spec, 0);
        }
    }

    public Upgrade Get(UpgradeType type)
    {
        // 종류에 맞는 업그레이드를 돌려준다
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이라 오르지 않았으면 실패로 돌려준다
        if (!_upgrades[type].TryLevelUp())
        {
            return false;
        }

        // 레벨이 바뀌었음을 알린다
        OnUpgradeChanged?.Invoke(type);
        return true;
    }
}
