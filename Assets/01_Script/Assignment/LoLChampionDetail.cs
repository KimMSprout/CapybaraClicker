using System;
using System.Collections.Generic;

// 챔피언 상세 JSON(champion/{ID}.json)의 data 안에 있는 챔피언 한 명의 모든 정보.
// JsonUtility가 JSON 키와 같은 이름의 public 필드를 채우므로 필드 이름을 JSON 키와 똑같이 둔다.
// info, image, stats는 champion.json과 같은 모양이라 LoLChampionInfo, LoLChampionImage, LoLChampionStats를 함께 쓴다.
// recommended는 모든 챔피언이 빈 목록이라 두지 않는다.
[Serializable]
public class LoLChampionDetailData
{
    public string id;                       // 영문 ID. 예: "Aatrox"
    public string key;                      // 숫자 키(문자열). 예: "266"
    public string name;                     // 이름. 예: "아트록스"
    public string title;                    // 칭호. 예: "다르킨의 검"
    public LoLChampionImage image;          // 초상화와 스프라이트 정보
    public List<LoLChampionSkin> skins;     // 스킨 목록. 0번은 기본 스킨("default")이다
    public string lore;                     // 전체 배경 이야기
    public string blurb;                    // 짧은 배경 이야기
    public List<string> allytips;           // 이 챔피언으로 플레이할 때의 팁
    public List<string> enemytips;          // 이 챔피언을 상대할 때의 팁
    public List<string> tags;               // 역할군. 예: ["Fighter"]
    public string partype;                  // 자원 이름. 예: "피의 샘", "마나"
    public LoLChampionInfo info;            // 공격·방어·마법·난이도 점수
    public LoLChampionStats stats;          // 기본 능력치와 레벨당 성장치
    public List<LoLChampionSpell> spells;   // Q, W, E, R 순서의 스킬 4개
    public LoLChampionPassive passive;      // 패시브
}

// 챔피언 스킨 한 개.
[Serializable]
public class LoLChampionSkin
{
    public string id;       // 스킨 ID. 예: "266001"
    public int num;         // 챔피언 안에서의 스킨 번호. 스킨 이미지 주소에 쓴다. 예: 1
    public string name;     // 스킨 이름. 예: "정의의 아트록스"
    public bool chromas;    // 크로마가 있는지
    public int parentSkin;  // 바탕이 되는 스킨 번호. JSON에 없는 스킨은 0으로 채워진다
}

// 챔피언 스킬 한 개(Q, W, E, R).
// effect(배열 안의 배열)는 JsonUtility가 읽지 못하고 같은 값이 effectBurn에 문자열로 있어서 두지 않는다.
// datavalues와 vars는 모든 챔피언이 비어 있어서 두지 않는다.
[Serializable]
public class LoLChampionSpell
{
    public string id;                   // 스킬 ID. 예: "AatroxQ"
    public string name;                 // 스킬 이름. 예: "다르킨의 검"
    public string description;          // 짧은 설명
    public string tooltip;              // 자세한 설명. <physicalDamage> 같은 태그와 {{ qdamage }} 같은 자리 표시가 들어 있다
    public LoLChampionLevelTip leveltip; // 레벨을 올릴 때 바뀌는 항목. JSON에 없는 스킬도 있다
    public int maxrank;                 // 최대 레벨. 보통 Q·W·E는 5, R은 3
    public List<float> cooldown;        // 레벨별 재사용 대기시간(초)
    public string cooldownBurn;         // 재사용 대기시간을 한 줄로 적은 것. 예: "14/12/10/8/6"
    public List<float> cost;            // 레벨별 소모값
    public string costBurn;             // 소모값을 한 줄로 적은 것. 예: "0"
    public List<string> effectBurn;     // 효과 값을 한 줄씩 적은 것. 0번 칸은 비어 있다
    public string costType;             // 소모 자원 설명. 예: "소모값 없음"
    public string maxammo;              // 최대 충전 횟수. 충전식이 아니면 "-1"
    public List<float> range;           // 레벨별 사거리
    public string rangeBurn;            // 사거리를 한 줄로 적은 것. 예: "25000"
    public LoLChampionImage image;      // 스킬 아이콘 정보
    public string resource;             // 소모 자원 표시 문구
}

// 스킬 레벨을 올릴 때 바뀌는 항목의 이름(label)과 바뀌는 값(effect). 두 목록은 같은 순서다.
[Serializable]
public class LoLChampionLevelTip
{
    public List<string> label;   // 예: ["재사용 대기시간", "피해량"]
    public List<string> effect;  // 예: ["{{ cooldown }} -> {{ cooldownNL }}", ...]
}

// 챔피언 패시브.
[Serializable]
public class LoLChampionPassive
{
    public string name;             // 패시브 이름. 예: "사신 태세"
    public string description;      // 설명
    public LoLChampionImage image;  // 패시브 아이콘 정보
}
