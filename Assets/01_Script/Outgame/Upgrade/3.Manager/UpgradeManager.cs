using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 기획 테이블로 업그레이드 다섯 종류를 만들어 들고, 레벨이 오르면 구독자에게 알리며, 클릭·자동 파워를 계산하는 매니저
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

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

        // 종류마다 몇 줄 있는지 센다
        var counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException("업그레이드 테이블에 비어 있는 줄이 있습니다.");
            }

            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다
        var missing = new List<UpgradeType>();
        var duplicated = new List<string>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0)
            {
                missing.Add(type);
            }
            else if (count > 1)
            {
                duplicated.Add($"{type}({count}개)");
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 문제인지 적어 예외를 던진다
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 다섯 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 연다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");

            // 씬이 바뀌기 전까지 다른 곳에서 읽어도 괜찮게 모든 업그레이드를 레벨 0으로 만든다
            foreach (UpgradeSpec spec in _specTable.Specs)
            {
                _upgrades[spec.Type] = new Upgrade(spec, 0);
            }

            return;
        }

        // 로그인한 계정의 PlayerPrefs 저장소를 쓴다
        _repository = new PlayerPrefsUpgradeRepository(email);

        // 줄마다 저장된 레벨을 불러와 업그레이드를 만든다
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            // 기획에서 최대 레벨이 줄었을 수 있으니 저장된 레벨을 최대 레벨까지로 자른다
            int level = Mathf.Min(_repository.Load(spec.Type), spec.MaxLevel);
            _upgrades[spec.Type] = new Upgrade(spec, level);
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
