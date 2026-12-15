using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Data Dragon에서 챔피언 한 명의 상세 JSON(champion/{ID}.json)을 받아 LoLChampionDetailData로 읽어 들고 있는다.
public class LoLChampionDetailLoader : MonoBehaviour
{
    [SerializeField] private string _version = "16.24.1";

    // 받을 챔피언의 영문 ID. champion.json의 id와 같다. 예: "Aatrox"
    [SerializeField] private string _championId = "Aatrox";

    // 받은 챔피언 상세 정보. 받기 전이나 받지 못했으면 null이다
    private LoLChampionDetailData _detail;

    private async void Start()
    {
        // 상세 JSON을 요청하고 응답을 기다린다
        using UnityWebRequest request = UnityWebRequest.Get($"https://ddragon.leagueoflegends.com/cdn/{_version}/data/ko_KR/champion/{_championId}.json");
        await request.SendWebRequest();

        // 받지 못했으면 이유를 남기고 멈춘다. 없는 ID면 서버가 403을 돌려준다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"챔피언 '{_championId}'의 상세 정보를 받지 못했습니다. : {request.result}, {request.error}");
            return;
        }

        // 상세 JSON도 data 안에 ID를 키로 감싸져 있어 LoLDataJsonParser로 읽고, 그중 요청한 ID의 챔피언을 꺼낸다
        string jsonText = request.downloadHandler.text;
        Dictionary<string, LoLChampionDetailData> details = LoLDataJsonParser.ParseData<LoLChampionDetailData>(jsonText);
        if (!details.TryGetValue(_championId, out _detail))
        {
            Debug.LogError($"받은 상세 JSON에 챔피언 '{_championId}'가 없습니다.");
            return;
        }

        // 받은 챔피언의 이름과 스킬·스킨 수를 남긴다
        Debug.Log($"{_detail.name}({_detail.title}): 스킬 {_detail.spells.Count}개, 패시브 '{_detail.passive.name}', 스킨 {_detail.skins.Count}개");
    }
}
