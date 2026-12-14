using System;
using System.Collections.Generic;

// 서버가 주는 출석 보상 테이블 JSON을 그대로 받는 그릇. 검사와 변환은 AttendanceRewardTable이 한다.
// JsonUtility는 필드 이름이 JSON 키와 같아야 읽으므로, 이 파일만 public 소문자 필드를 쓴다.
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}

// 서버가 주는 출석 보상 한 칸. type은 재화 이름 문자열이다(예: "Gem").
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public double amount;
}
