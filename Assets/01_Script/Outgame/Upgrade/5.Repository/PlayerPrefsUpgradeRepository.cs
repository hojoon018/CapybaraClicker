using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void Save(Upgrade upgrade)
    {
        // 기획 값은 테이블에 있으므로 지금 레벨만 저장한다
        PlayerPrefs.SetInt(GetKey(upgrade.Type), upgrade.Level);
    }

    public int Load(UpgradeType type)
    {
        // 저장된 값이 없으면 레벨 0으로 시작한다
        int level = PlayerPrefs.GetInt(GetKey(type), 0);

        // 음수처럼 레벨로 쓸 수 없는 값이 저장돼 있으면 레벨 0으로 시작한다
        if (level < 0)
        {
            return 0;
        }

        return level;
    }

    private string GetKey(UpgradeType type)
    {
        // 업그레이드 종류마다 다른 키를 쓴다. 예: Upgrade_ClickFlat
        return KeyPrefix + type;
    }
}
