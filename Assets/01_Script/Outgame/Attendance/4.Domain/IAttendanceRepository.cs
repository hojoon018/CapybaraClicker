// 출석 상태(받은 칸 수, 마지막으로 받은 날짜)를 저장하고 불러오는 약속. 어디에 저장할지는 구현이 정한다
public interface IAttendanceRepository
{
    void Save(Attendance attendance);

    Attendance Load();
}
