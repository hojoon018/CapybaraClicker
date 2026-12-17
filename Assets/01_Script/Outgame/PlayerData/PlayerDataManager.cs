using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private const float SaveDelaySeconds = 3f;

    private PlayerDataRepository _repository;

    public ICurrencyRepository currencyRepository => _repository;
    public IUpgradeRepository upgradeRepository => _repository;

    private float _timer;
    private bool _isSaving;
    private bool _isDirty;

    protected override void Awake()
    {
        base.Awake();
        // 로그인 전에는 토큰이 없으므로 null로 만든다
        SetRepository(new PlayerDataRepository(null));

        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!_isDirty)
        {
            return;
        }

        _timer -= Time.deltaTime;
        if (_timer > 0f || _isSaving)
        {
            return;
        }

        SaveToServerAsync().Forget();
    }

    public async UniTask LoadAsync()
    {
        // 이전 저장소에서 남은 저장 예약을 지운다
        _isDirty = false;
        _timer = 0f;

        // 로그인한 계정의 토큰으로 새 저장소를 만들어 불러온다
        string token = AccountManager.Instance.AccessToken;
        SetRepository(new PlayerDataRepository(token));
        await _repository.LoadAsync();
    }

    private void SetRepository(PlayerDataRepository repository)
    {
        // 이전 저장소가 있으면 구독을 풀고, 새 저장소로 바꾼 뒤 구독한다
        if (_repository != null)
        {
            _repository.OnDataChanged -= OnDataChanged;
        }

        _repository = repository;
        _repository.OnDataChanged += OnDataChanged;
    }

    private async UniTask SaveToServerAsync()
    {
        // 저장 시작 전에 표시를 끈다. 저장 중에 새 변경이 오면 다시 켜져서 다음 저장이 예약된다                 
        _isSaving = true;
        _isDirty = false;

        // 서버에 저장한다. 예외가 나도 저장 중 표시는 반드시 끈다
        try
        {
            await _repository.SaveAsync();
        }
        finally
        {
            _isSaving = false;
        }
    }

    private void OnDataChanged(bool immediate)
    {
        if (immediate)
        {
            _isDirty = true;
            _timer = 0f;
            return;
        }

        if (_isDirty)
        {
            return;
        }

        _isDirty = true;
        _timer = SaveDelaySeconds;
    }

    private void OnApplicationQuit()
    {
        // 앱이 꺼질 때도 같다                            
        if (_isDirty && !_isSaving)
        {
            SaveToServerAsync().Forget();
        }
    }
}