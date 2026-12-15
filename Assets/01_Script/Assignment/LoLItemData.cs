using System;

// Data Dragon item.json의 data 안 아이템 하나. 아이템 이름 맞추기에 필요한 값만 담는다.
// maps의 키는 "11" 같은 숫자라 JsonUtility가 읽지 못하므로, 읽기 전에 "11"을 summonersRift로 바꿔 둔다(SummonersRiftKey).
[Serializable]
public class LoLItemData
{
    // item.json의 맵 키 "11"(소환사의 협곡)을 바꿔 넣을 이름
    public const string SummonersRiftKey = "summonersRift";

    public string name;                 // 아이템 이름. 예: "도란의 검"
    public LoLItemImage image;          // 아이콘 파일
    public LoLItemGold gold;            // 가격 정보
    public LoLItemMaps maps;            // 쓸 수 있는 맵
    public bool inStore = true;         // 상점에 나오는지. JSON에 없으면 나오는 아이템이라 기본값을 true로 둔다
    public bool hideFromAll;            // 모든 곳에서 숨기는지
    public string requiredChampion;     // 특정 챔피언 전용이면 그 챔피언 ID
}

// 아이템 아이콘 파일. 주소는 cdn/{버전}/img/item/{full}
[Serializable]
public class LoLItemImage
{
    public string full;                 // 예: "1055.png"
}

// 아이템 가격 정보 중 살 수 있는지만 담는다
[Serializable]
public class LoLItemGold
{
    public bool purchasable;
}

// 아이템을 쓸 수 있는 맵 중 소환사의 협곡만 담는다
[Serializable]
public class LoLItemMaps
{
    public bool summonersRift;
}
