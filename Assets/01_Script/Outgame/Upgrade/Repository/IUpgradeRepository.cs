// 업그레이드 레벨을 저장하고 불러오는 약속. 어디에 저장할지는 구현이 정한다
public interface IUpgradeRepository
{
    void Save(Upgrade upgrade);
    int Load(UpgradeType type);
}
