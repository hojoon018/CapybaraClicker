using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 플레이어 데이터들(재화, 업그레이드)을 통합 저장/로드하는 클래스
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    private string _token;

    public PlayerDataRepository(string token)
    {
        _token = token;
    }

    // 데이터가 바뀌었음을 알린다. 인자는 기다리지 않고 바로 저장해야 하는지(true)다
    public event Action<bool> OnDataChanged;

    // 서버 로드/저장
    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player", _token);

        if (response.IsSuccess)
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }

        else
        {
            // 실패 한다면
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    public async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json, _token);
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료");
        }
        else
        {
            Debug.LogError("서버 저장 실패");
        }
    }

    public void Save(Currency balance)
    {
        // 값을 기록하고, 하드 커런시면 바로 저장하라고 알린다
        _data.currencies[balance.Type] = balance.Amount;
        OnDataChanged?.Invoke(balance.Type.IsHard());
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Upgrade upgrade)
    {
        // 값을 기록하고, 업그레이드는 기다렸다 저장해도 되니 false로 알린다
        _data.upgrades[upgrade.Type] = upgrade.Level;
        OnDataChanged?.Invoke(false);
    }

    public int Load(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }
}