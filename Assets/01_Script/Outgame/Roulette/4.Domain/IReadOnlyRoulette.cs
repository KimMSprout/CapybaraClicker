using System;

// 룰렛 엔티티를 읽기만 하는 창구. 저장소와 밖의 코드는 이것으로만 본다.
public interface IReadOnlyRoulette
{
    DateTime? LastSpinDate { get; }
    int UsedCount { get; }
}
