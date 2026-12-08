// 출석 칸 하나의 화면 상태.
public enum SlotState
{
    // 아직 받을 수 없음: 기본 모습
    Locked,

    // 오늘 받을 수 있음: ReadyBg, Highlight, ReadyGlow, Sparkle
    Claimable,

    // 받음: DoneCover, Check
    Claimed,
}
