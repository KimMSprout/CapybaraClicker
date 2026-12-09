using System.Collections.Generic;
using UnityEngine;

// 룰렛 6칸의 보상 목록을 담는 에셋. Create 메뉴로 만들어 07_Data에 둔다.
[CreateAssetMenu(fileName = "RouletteRewardTable", menuName = "CapybaraClicker/Roulette Reward Table")]
public class RouletteRewardTableSO : ScriptableObject
{
    // 0번 칸이 프리팹의 Amount0이다
    [SerializeField] private List<RouletteReward> _rewards = new List<RouletteReward>();

    public IReadOnlyList<RouletteReward> Rewards => _rewards;
}
