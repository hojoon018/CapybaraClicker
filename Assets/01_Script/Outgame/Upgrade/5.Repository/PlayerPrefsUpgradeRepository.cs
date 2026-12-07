using System;
using UnityEngine;

// 업그레이드 레벨을 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 이 저장소가 맡은 계정의 이메일. 모든 키 앞에 붙인다
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 레벨인지 알 수 없으니 막는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("업그레이드 레벨을 저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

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
        // 계정과 업그레이드 종류마다 다른 키를 쓴다. 예: a@b.com_Upgrade_ClickFlat
        return $"{_email}_{KeyPrefix}{type}";
    }
}
