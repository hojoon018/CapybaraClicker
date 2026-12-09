using NUnit.Framework;

// 룰렛 바퀴가 멈출 각도가 결과 칸 가운데를 맨 위(Pin)에 맞추는지 확인하는 테스트.
public class RoulettePopupAngleTests
{
    [TestCase(0, 30f)]
    [TestCase(1, 90f)]
    [TestCase(2, 150f)]
    [TestCase(3, 210f)]
    [TestCase(4, 270f)]
    [TestCase(5, 330f)]
    public void 칸_6개_5바퀴일_때_멈출_각도는_1800도_이상이고_나머지는_그_칸_가운데다(int slotIndex, float expectedRemainder)
    {
        // 실행: 멈출 각도를 계산한다.
        float angle = UI_RoulettePopup.GetStopAngle(slotIndex, 6, 5);

        // 확인: 5바퀴(1800도) 이상이고, 360으로 나눈 나머지가 그 칸 가운데 각도여야 한다.
        Assert.That(angle, Is.GreaterThanOrEqualTo(1800f));
        Assert.That(angle % 360f, Is.EqualTo(expectedRemainder).Within(0.001f));
    }
}
