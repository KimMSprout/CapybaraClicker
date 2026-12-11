using System;
using System.Collections;
using System.Collections.Generic;

// 출석 보상표를 서버에서 받아 기기에 저장해 두고, 저장해 둔 표를 불러오는 약속.
public interface IAttendanceRewardRepository
{
    // 서버에서 보상표를 받아 검사한 뒤 기기에 저장한다. 끝나면 받아서 저장했는지 알린다.
    IEnumerator Download(Action<bool> onComplete);

    // 기기에 저장해 둔 보상표를 불러온다. 없거나 잘못됐으면 false를 돌려준다.
    bool TryLoad(out IReadOnlyList<AttendanceReward> rewards);
}
