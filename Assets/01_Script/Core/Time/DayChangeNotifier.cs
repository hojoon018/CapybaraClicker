using System;
using System.Collections;
using UnityEngine;

// 다음 자정과 앱이 다시 포그라운드로 돌아온 순간에 날짜가 바뀌었을 수 있음을 한 번 알리는 공용 싱글톤.
public class DayChangeNotifier : SingletonBehaviour<DayChangeNotifier>
{
    private IClock _clock;

    // 예약 중인 자정 알림이다. 하나만 돈다.
    private Coroutine _midnightRoutine;

    public event Action OnDayChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 중복으로 파괴될 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

        // 기기 시계를 쓴다.
        _clock = new SystemClock();
    }

    private void Start()
    {
        // 다음 자정 알림을 예약한다.
        ScheduleMidnight();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱을 떠날 때나 아직 준비되지 않았을 때는 건너뛴다.
        if (!hasFocus || _clock == null)
        {
            return;
        }

        // 떠나 있던 사이에 날짜가 바뀌었을 수 있으니 예약을 다시 하고 한 번 알린다.
        ScheduleMidnight();
        OnDayChanged?.Invoke();
    }

    // now에서 다음 자정(now.Date의 다음 날 00:00:00)까지 남은 시간. now가 정확히 자정이면 0이 아니라 24시간이다.
    public static TimeSpan GetTimeUntilNextMidnight(DateTime now)
    {
        // now의 날짜 다음 날 00:00:00을 다음 자정으로 잡는다(범위 밖이면 AddDays가 ArgumentOutOfRangeException을 던진다)
        DateTime nextMidnight = now.Date.AddDays(1);

        // 다음 자정에서 now를 빼 남은 시간을 돌려준다
        return nextMidnight - now;
    }

    private void ScheduleMidnight()
    {
        // 이미 도는 예약이 있으면 멈춰 예약이 하나만 돌게 한다.
        if (_midnightRoutine != null)
        {
            StopCoroutine(_midnightRoutine);
        }

        // 다음 자정을 기다리는 예약을 새로 시작한다.
        _midnightRoutine = StartCoroutine(NotifyAtMidnight());
    }

    private IEnumerator NotifyAtMidnight()
    {
        while (true)
        {
            // 시계의 지금 시각에서 다음 자정까지 Time.timeScale과 상관없이 기다린다.
            TimeSpan wait = GetTimeUntilNextMidnight(_clock.Now);
            yield return new WaitForSecondsRealtime((float)wait.TotalSeconds);

            // 자정이 지났으니 한 번 알린다. 구독한 매니저가 각자 바뀐 것을 알린다.
            OnDayChanged?.Invoke();
        }
    }
}
