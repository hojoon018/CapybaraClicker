// 재화 종류에 대한 규칙을 묻는 확장 메서드 모음
public static class CurrencyTypeExtensions
{
    // 하드 커런시(바뀌면 기다리지 않고 바로 저장해야 하는 재화)인지 답한다
    public static bool IsHard(this CurrencyType type)
    {
        return type == CurrencyType.Gem;
    }
}
