using System;
using System.Collections;
using System.Collections.Generic;

// 게임 씬에 들어가기 전에 출석 보상표를 서버에서 받아 둔다. 출석 매니저는 게임 씬에 있으므로 로딩 단계에서 저장소를 바로 쓴다.
public class DownloadAttendanceRewardsUseCase
{
    private readonly IAttendanceRewardRepository _repository = new ApiAttendanceRewardRepository();

    // 보상표를 받고, 게임에 쓸 보상표가 준비됐는지 알린다. 받지 못해도 전에 받아 둔 표가 있으면 준비된 것이다.
    public IEnumerator Execute(Action<bool> onComplete)
    {
        // 서버에서 받아 저장한다
        bool isDownloaded = false;
        yield return _repository.Download(success => isDownloaded = success);

        // 받았거나, 받지 못했어도 전에 받아 둔 표를 읽을 수 있으면 준비된 것이다
        bool isReady = isDownloaded || _repository.TryLoad(out IReadOnlyList<AttendanceReward> _);
        onComplete?.Invoke(isReady);
    }
}
