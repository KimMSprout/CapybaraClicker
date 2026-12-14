using System;
using System.Collections.Generic;

// 서버가 주는 출석 보상표 JSON({"rewards":[...]})을 그대로 담는 DTO. JsonUtility가 JSON 키와 같은 이름의 public 필드를 채운다.
[Serializable]
public class AttendanceRewardTableDto
{
    public List<AttendanceRewardDto> rewards;
}

// 보상표 JSON의 한 칸({"day":1,"type":"Gem","amount":999})을 그대로 담는 DTO.
[Serializable]
public class AttendanceRewardDto
{
    public int day;
    public string type;
    public double amount;
}
