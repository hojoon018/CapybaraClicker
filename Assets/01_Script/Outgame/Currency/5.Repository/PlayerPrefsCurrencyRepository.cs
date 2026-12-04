using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(Currency balance)
    {
        // PlayerPrefs에는 double이 없으므로 금액을 값이 그대로 돌아오는 문자열로 저장한다
        PlayerPrefs.SetString(GetKey(balance.Type), balance.Amount.ToString("R", CultureInfo.InvariantCulture));
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 문자열을 double로 되돌린다. 읽을 수 없으면 0으로 시작한다
        if (!double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount))
        {
            return new Currency(type, 0);
        }

        // 음수·NaN·무한대처럼 재화로 만들 수 없는 값이 저장돼 있으면 0으로 시작한다
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            return new Currency(type, 0);
        }

        return new Currency(type, amount);
    }

    private string GetKey(CurrencyType type)
    {
        // 재화 종류마다 다른 키를 쓴다. 예: Currency_Gold
        return KeyPrefix + type;
    }
}
