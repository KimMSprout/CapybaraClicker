using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Data Dragon에서 champion.json을 받아 전체 챔피언을 영문 ID로 찾는 Dictionary로 들고 있는다.
public class LoLChamphion : MonoBehaviour
{
    [SerializeField] private string _version = "16.24.1";

    // 영문 ID(예: "Aatrox")로 찾는 전체 챔피언. 받기 전이나 받지 못했으면 null이다
    private Dictionary<string, LoLChampionData> _champions;

    private async void Start()
    {
        // champion.json을 요청하고 응답을 기다린다
        using UnityWebRequest request = UnityWebRequest.Get($"https://ddragon.leagueoflegends.com/cdn/{_version}/data/ko_KR/champion.json");
        await request.SendWebRequest();

        // 받지 못했으면 이유를 남기고 멈춘다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"챔피언 목록을 받지 못했습니다. : {request.result}, {request.error}");
            return;
        }

        // 바깥 정보(type, format, version)는 JsonUtility로 바로 읽는다. 클래스에 없는 data는 JsonUtility가 건너뛴다
        string jsonText = request.downloadHandler.text;
        LoLChampionTable table = JsonUtility.FromJson<LoLChampionTable>(jsonText);

        // data는 ID를 키로 한 객체라 JsonUtility가 읽지 못하므로, 챔피언 한 명씩 잘라 읽어 Dictionary에 담는다
        _champions = LoLDataJsonParser.ParseData<LoLChampionData>(jsonText);

        // 받은 챔피언 수를 남긴다
        Debug.Log($"챔피언 {_champions.Count}명을 받았습니다. (버전 {table.version})");
    }
}

// champion.json의 바깥 정보. data는 영문 ID를 키로 한 객체라 JsonUtility로 읽을 수 없어 여기에 두지 않고 LoLDataJsonParser가 따로 읽는다.
[Serializable]
public class LoLChampionTable
{
    public string type;     // 예: "champion"
    public string format;   // 예: "standAloneComplex"
    public string version;  // 데이터 버전. 예: "16.24.1"
}

// 챔피언 한 명의 모든 정보. champion.json의 data 안에 있는 챔피언 한 칸({"version":..., "id":"Aatrox", ...})을 그대로 담는다.
// JsonUtility가 JSON 키와 같은 이름의 public 필드를 채우므로 필드 이름을 JSON 키와 똑같이 둔다.
[Serializable]
public class LoLChampionData
{
    public string version;          // 데이터 버전. 예: "16.24.1"
    public string id;               // 영문 ID. 이미지 파일 이름에도 쓴다. 예: "Aatrox"
    public string key;              // 숫자 키(문자열). 예: "266"
    public string name;             // 이름. 예: "아트록스"
    public string title;            // 칭호. 예: "다르킨의 검"
    public string blurb;            // 짧은 배경 이야기
    public LoLChampionInfo info;    // 공격·방어·마법·난이도 점수
    public LoLChampionImage image;  // 초상화와 스프라이트 정보
    public List<string> tags;       // 역할군. 예: ["Fighter"]
    public string partype;          // 자원 이름. 예: "피의 샘", "마나"
    public LoLChampionStats stats;  // 기본 능력치와 레벨당 성장치
}

// 챔피언의 공격·방어·마법·난이도 점수(0~10).
[Serializable]
public class LoLChampionInfo
{
    public int attack;
    public int defense;
    public int magic;
    public int difficulty;
}

// 챔피언 초상화 파일 이름과, 묶음 스프라이트(sprite) 안에서의 위치와 크기.
[Serializable]
public class LoLChampionImage
{
    public string full;     // 초상화 파일 이름. 예: "Aatrox.png"
    public string sprite;   // 묶음 스프라이트 파일 이름. 예: "champion0.png"
    public string group;    // 이미지 묶음 이름. 예: "champion"
    public int x;           // 묶음 스프라이트 안의 x 위치
    public int y;           // 묶음 스프라이트 안의 y 위치
    public int w;           // 너비
    public int h;           // 높이
}

// 챔피언의 1레벨 기본 능력치와 레벨당 오르는 값.
[Serializable]
public class LoLChampionStats
{
    public float hp;
    public float hpperlevel;
    public float mp;
    public float mpperlevel;
    public float movespeed;
    public float armor;
    public float armorperlevel;
    public float spellblock;            // 마법 저항력
    public float spellblockperlevel;
    public float attackrange;
    public float hpregen;
    public float hpregenperlevel;
    public float mpregen;
    public float mpregenperlevel;
    public float crit;
    public float critperlevel;
    public float attackdamage;
    public float attackdamageperlevel;
    public float attackspeedperlevel;   // 레벨당 공격 속도 증가율(%)
    public float attackspeed;
}
