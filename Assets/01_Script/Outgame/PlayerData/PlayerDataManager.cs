using Cysharp.Threading.Tasks;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository currencyRepository => _repository;
    public IUpgradeRepository upgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();
        _repository = new PlayerDataRepository();

        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        _repository = new PlayerDataRepository();
        await _repository.LoadAsync();
    }
}