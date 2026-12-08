using System;

// 기기 로컬 시간(DateTime.Now)을 알려 주는 시계.
public class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}
