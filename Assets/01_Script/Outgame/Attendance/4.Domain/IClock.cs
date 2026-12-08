using System;

// 지금 시각을 알려 주는 약속. 게임 서버 시간으로 바꿀 때는 구현만 바꾼다.
public interface IClock
{
    DateTime Now { get; }
}
