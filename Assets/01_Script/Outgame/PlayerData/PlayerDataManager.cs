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
        SetRepository(new PlayerDataRepository());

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
        SetRepository(new PlayerDataRepository());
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

        // 서버에 저장하고 끝나면 저장 중 표시를 끈다     
        await _repository.SaveAsync();
        _isSaving = false;
    }

    private void OnDataChanged(bool immediate)
    {
        // Todo. 즉시 저장이면 바로 저장하고, 아니면 변경 표시 후 3초 타이머를 시작한다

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

        Debug.Log($"데이터 바뀜, 즉시 저장: {immediate}");

    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // 앱이 멈출 때 저장할 변경이 있으면 바로 저장한다
        if (pauseStatus && _isDirty && !_isSaving)
        {
            SaveToServerAsync().Forget();
        }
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