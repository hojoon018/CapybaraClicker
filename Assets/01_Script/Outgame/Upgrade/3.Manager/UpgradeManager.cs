using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 기획 테이블로 업그레이드 다섯 종류를 만들어 들고, 레벨이 오르면 구독자에게 알리며, 클릭·자동 파워를 계산하는 매니저
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    // 서버에서 업그레이드 표를 받아 오는 경로다
    private const string SpecTablePath = "/tables/upgrade_spec";

    // 지금 쓰는 기획 표. SO로 시작하고 서버에서 받으면 바뀐다
    private UpgradeSpecTable _table;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 레벨을 어디에 저장할지는 저장소가 정한다. 매니저는 약속(IUpgradeRepository)만 안다
    private IUpgradeRepository _repository;

    // 업그레이드 레벨이 바뀌었을 때 바뀐 업그레이드를 알린다. 구독자가 누구인지는 모른다
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워 = (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 저장하지 않고 읽을 때마다 계산한다
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워 = (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 저장하지 않고 읽을 때마다 계산한다
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 파괴될 인스턴스면 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // 테이블이 연결되지 않았으면 만들 수 없다
        if (_specTable == null)
        {
            throw new InvalidOperationException($"{nameof(UpgradeManager)}에 {nameof(UpgradeSpecTableSO)}가 연결되지 않았습니다.");
        }

        // SO로 표를 만든다. 다섯 종류가 한 번씩 있지 않으면 표가 무엇이 문제인지 예외로 알린다
        _table = new UpgradeSpecTable(_specTable);

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 연다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");

            // 씬이 바뀌기 전까지 다른 곳에서 읽어도 괜찮게 모든 업그레이드를 레벨 0으로 만든다
            foreach (UpgradeSpec spec in _table.Specs)
            {
                _upgrades[spec.Type] = new Upgrade(spec, 0);
            }

            return;
        }

        // 통합 저장소를 쓴다
        _repository = PlayerDataManager.Instance.upgradeRepository;

        // 줄마다 저장된 레벨을 불러와 업그레이드를 만든다
        foreach (UpgradeSpec spec in _table.Specs)
        {
            // 기획에서 최대 레벨이 줄었을 수 있으니 저장된 레벨을 최대 레벨까지로 자른다
            int level = Mathf.Min(_repository.Load(spec.Type), spec.MaxLevel);
            _upgrades[spec.Type] = new Upgrade(spec, level);
        }

        // 서버 표를 받아 오면 SO 표 대신 쓴다
        LoadServerTableAsync();
    }

    private async void LoadServerTableAsync()
    {
        // 서버에 업그레이드 표를 요청하고 끝날 때까지 기다린다
        ServerResponse response = await ServerApi.GetAsync(SpecTablePath);

        // 기다리는 동안 매니저가 파괴됐으면 아무것도 하지 않는다
        if (this == null)
        {
            return;
        }

        // 요청이 실패하면 경고만 남기고 SO 표를 계속 쓴다
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"서버 업그레이드 표를 받지 못해 SO 표를 씁니다: {response.StatusCode} {response.Body}");
            return;
        }

        // 받은 JSON을 표로 바꾸고, 지금 레벨을 유지한 채 새 스펙으로 업그레이드를 다시 만든다. 하나라도 틀리면 경고만 남기고 SO 표를 계속 쓴다
        UpgradeSpecTable serverTable;
        var serverUpgrades = new Dictionary<UpgradeType, Upgrade>();
        try
        {
            UpgradeSpecTableDTO dto = JsonUtility.FromJson<UpgradeSpecTableDTO>(response.Body);
            serverTable = new UpgradeSpecTable(dto);

            foreach (UpgradeSpec spec in serverTable.Specs)
            {
                // 기다리는 동안 레벨이 올랐을 수 있으니 저장소가 아니라 지금 레벨을 쓰고, 새 최대 레벨까지로 자른다
                int level = Mathf.Min(_upgrades[spec.Type].Level, spec.MaxLevel);
                serverUpgrades[spec.Type] = new Upgrade(spec, level);
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"서버 업그레이드 표가 올바르지 않아 SO 표를 씁니다: {exception.Message}");
            return;
        }

        // 모두 만들어졌을 때만 한꺼번에 바꿔 끼운다
        _table = serverTable;
        foreach (KeyValuePair<UpgradeType, Upgrade> pair in serverUpgrades)
        {
            _upgrades[pair.Key] = pair.Value;
        }

        // 구독한 UI가 새 이름·비용·효과로 다시 그리도록 업그레이드마다 알린다
        foreach (Upgrade upgrade in serverUpgrades.Values)
        {
            OnUpgradeChanged?.Invoke(upgrade);
        }
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 종류에 맞는 업그레이드를 돌려준다
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이라 오르지 않았으면 실패로 돌려준다
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 바뀐 레벨을 저장한다
        _repository.Save(upgrade);

        // 레벨이 바뀌었음을 알린다
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
