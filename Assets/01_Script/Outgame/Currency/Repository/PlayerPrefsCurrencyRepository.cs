using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(CurrencyType type, double balance)
    {
        // PlayerPrefs에는 double이 없으므로 값이 그대로 돌아오는 문자열로 저장한다
        PlayerPrefs.SetString(GetKey(type), balance.ToString("R", CultureInfo.InvariantCulture));
    }

    public double Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 문자열을 double로 되돌리고, 읽을 수 없는 값이면 0을 돌려준다
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return balance;
        }

        return 0;
    }

    private string GetKey(CurrencyType type)
    {
        // 재화 종류마다 다른 키를 쓴다. 예: Currency_Gold
        return KeyPrefix + type;
    }
}
