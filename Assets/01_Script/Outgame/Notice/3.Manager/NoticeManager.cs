using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버에서 공지 목록을 정해진 분마다 다시 읽어 들고, 바뀌면 구독자에게 알리는 매니저
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    // 공지를 다시 읽어 오는 간격(분)이다
    [SerializeField, Min(0.1f)] private float _refreshIntervalMinutes = 5f;

    // 공지를 어디서 읽을지는 저장소가 정한다. 매니저는 약속(INoticeRepository)만 안다
    private INoticeRepository _repository;

    private List<Notice> _notices = new List<Notice>();

    // 공지 목록을 다시 읽었을 때(성공·실패 모두) 알린다
    public event Action OnNoticesChanged;

    // 마지막으로 읽기에 실패했으면 true다
    public bool HasLoadError { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 파괴될 인스턴스면 시작하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 수파베이스 저장소를 만들고, 오브젝트가 사라질 때까지 주기적으로 읽는다
        _repository = new SupabaseNoticeRepository();
        RefreshLoopAsync(this.GetCancellationTokenOnDestroy()).Forget();
    }

    public IReadOnlyList<Notice> Get()
    {
        // 지금 들고 있는 공지 목록을 읽기 전용으로 돌려준다
        return _notices;
    }

    private async UniTaskVoid RefreshLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 1. 공지를 읽는다. 실패하면 이전 목록을 그대로 두고 실패를 기록한다
            try
            {
                _notices = await _repository.LoadAllAsync();
                HasLoadError = false;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                HasLoadError = true;
            }

            // 2. 그 사이 오브젝트가 사라졌으면 끝낸다
            if (token.IsCancellationRequested)
            {
                return;
            }

            // 3. 구독자에게 알린다
            OnNoticesChanged?.Invoke();

            // 4. 정한 간격만큼 기다린다. 팝업이 열려 있어도 계속 돈다
            bool isCanceled = await UniTask.Delay(TimeSpan.FromMinutes(_refreshIntervalMinutes), cancellationToken: token).SuppressCancellationThrow();
            if (isCanceled)
            {
                return;
            }
        }
    }
}
