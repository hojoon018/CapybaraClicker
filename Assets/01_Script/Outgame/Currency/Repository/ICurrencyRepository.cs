// 재화 잔액을 저장하고 불러오는 약속. 어디에 저장할지는 구현이 정한다
public interface ICurrencyRepository
{
    void Save(Currency balance);
    Currency Load(CurrencyType type);
}
