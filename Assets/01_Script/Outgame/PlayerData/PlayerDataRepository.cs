using System.Collections.Generic;

// 플레이어 데이터들(재화, 업그레이드) 통합으로 저장하는
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 재화 저장/불러오기
    // 업그레이드 레벨 저장/불러오기

    public void Save(Currency balance)
    {
        _data.currencies[balance.Type] = balance.Amount;
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Upgrade upgrade)
    {
        _data.upgrades[upgrade.Type] = upgrade.Level;
    }

    public int Load(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }

}
