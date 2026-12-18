using System;
using System.Collections.Generic;

// 업그레이드 다섯 종류의 기획 값을 검사해 들고 있는 표. SO(인스펙터 값)와 DTO(서버 값) 어느 쪽으로도 만든다.
public class UpgradeSpecTable
{
    private readonly List<UpgradeSpec> _specs;

    public UpgradeSpecTable(UpgradeSpecTableSO table)
    {
        // SO가 없으면 만들 수 없다.
        if (table == null)
        {
            throw new ArgumentNullException(nameof(table));
        }

        // SO의 스펙 목록을 복사해 공통 규칙으로 검사한다.
        _specs = new List<UpgradeSpec>(table.Specs);
        Validate(_specs);
    }

    public UpgradeSpecTable(UpgradeSpecTableDTO table)
    {
        // DTO나 스펙 목록이 없으면 만들 수 없다.
        if (table == null)
        {
            throw new ArgumentNullException(nameof(table));
        }

        if (table.upgrades == null)
        {
            throw new InvalidOperationException("서버 업그레이드 테이블에 upgrades가 없습니다.");
        }

        // 줄마다 enum 이름을 확인하고 스펙으로 바꾼다.
        _specs = new List<UpgradeSpec>(table.upgrades.Count);
        for (int i = 0; i < table.upgrades.Count; i++)
        {
            int row = i + 1;
            UpgradeSpecDTO spec = table.upgrades[i];

            // 비어 있는 줄이면 몇 번째 줄인지 알린다.
            if (spec == null)
            {
                throw new InvalidOperationException($"{row}번째 줄이 비어 있습니다.");
            }

            // 업그레이드 이름을 종류로 바꾸고, 모르는 이름이면 몇 번째 줄인지와 그 이름을 알린다.
            if (!Enum.TryParse(spec.type, out UpgradeType type) || !Enum.IsDefined(typeof(UpgradeType), type))
            {
                throw new InvalidOperationException($"{row}번째 줄의 업그레이드 종류가 올바르지 않습니다: {spec.type}");
            }

            // 재화 이름을 재화 종류로 바꾸고, 모르는 이름이면 몇 번째 줄인지와 그 이름을 알린다.
            if (!Enum.TryParse(spec.cost_currency_type, out CurrencyType currencyType) || !Enum.IsDefined(typeof(CurrencyType), currencyType) || currencyType == CurrencyType.Count)
            {
                throw new InvalidOperationException($"{row}번째 줄({spec.type})의 비용 재화 종류가 올바르지 않습니다: {spec.cost_currency_type}");
            }

            _specs.Add(new UpgradeSpec(
                type,
                spec.name,
                spec.description_format,
                currencyType,
                spec.base_cost,
                spec.cost_growth_rate,
                spec.effect_per_level,
                spec.max_level));
        }

        // 바꾼 스펙 목록을 공통 규칙으로 검사한다.
        Validate(_specs);
    }

    public IReadOnlyList<UpgradeSpec> Specs => _specs;

    private static void Validate(List<UpgradeSpec> specs)
    {
        // 종류마다 몇 줄 있는지 센다.
        var counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException("업그레이드 테이블에 비어 있는 줄이 있습니다.");
            }

            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다.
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

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 문제인지 적어 예외를 던진다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 다섯 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }
    }
}
