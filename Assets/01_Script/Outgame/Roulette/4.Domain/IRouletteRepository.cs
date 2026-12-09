// 룰렛 상태(남은 횟수, 마지막으로 돌린 날짜)를 저장하고 불러오는 약속. 어디에 저장할지는 구현이 정한다
public interface IRouletteRepository
{
    void Save(Roulette roulette);

    Roulette Load();
}
