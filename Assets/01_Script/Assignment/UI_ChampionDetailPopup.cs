using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 챔피언 상세 화면. 챔피언 상세 JSON을 받아 대표 그림, 이름, 칭호, 역할군, 배경 이야기, 패시브와 스킬 4개를 그린다.
public class UI_ChampionDetailPopup : MonoBehaviour
{
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private RawImage _splashImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _tagsText;
    [SerializeField] private TextMeshProUGUI _loreText;

    // 0번은 패시브, 1~4번은 Q·W·E·R 순서다
    [SerializeField] private UI_ChampionSkillItem[] _skillItems;
    [SerializeField] private Button _closeButton;

    // 스킬을 누르면 여는 영상 창
    [SerializeField] private UI_SkillVideoPopup _videoPopup;

    private static readonly string[] SpellKeys = { "Q", "W", "E", "R" };

    // 스킬 영상 주소. {0}은 챔피언 key를 4자리로 맞춘 값(예: 0266), {1}은 P·Q·W·E·R이다.
    // Data Dragon이 아니라 공식 홈페이지가 쓰는 주소라 바뀔 수 있고, 영상이 없는 스킬도 있다
    private const string VideoUrlFormat = "https://d28xe8vt774jo5.cloudfront.net/champion-abilities/{0}/ability_{0}_{1}1.mp4";

    // JSON의 역할군은 영어로 오므로 한글로 바꿔 적는다
    private static readonly Dictionary<string, string> TagNames = new Dictionary<string, string>
    {
        { "Assassin", "암살자" },
        { "Fighter", "전사" },
        { "Mage", "마법사" },
        { "Marksman", "원거리 딜러" },
        { "Support", "서포터" },
        { "Tank", "탱커" },
    };

    // 열 때마다 1씩 올린다. 받는 사이 닫거나 다른 챔피언을 열었으면 늦게 온 응답을 버리는 데 쓴다
    private int _openCount;
    private Texture2D _splashTexture;

    private void Awake()
    {
        // 닫기 버튼을 누르면 닫는다
        _closeButton.onClick.AddListener(Close);
    }

    // 상세 화면을 열고 그 챔피언의 상세 JSON을 받아 그린다
    public async void Open(string version, string championId)
    {
        // 이번 열기 번호를 정하고 화면을 켠다
        int openId = ++_openCount;
        gameObject.SetActive(true);

        // 이전 챔피언의 내용을 비우고 맨 위로 올린다
        _nameText.text = "불러오는 중...";
        _titleText.text = string.Empty;
        _tagsText.text = string.Empty;
        _loreText.text = string.Empty;
        ClearSplash();
        foreach (UI_ChampionSkillItem skillItem in _skillItems)
        {
            skillItem.Clear();
        }

        _scrollRect.verticalNormalizedPosition = 1f;

        // 상세 JSON을 요청하고 응답을 기다린다
        using UnityWebRequest request = UnityWebRequest.Get($"https://ddragon.leagueoflegends.com/cdn/{version}/data/ko_KR/champion/{championId}.json");
        await request.SendWebRequest();

        // 기다리는 사이 닫거나 다른 챔피언을 열었으면 그리지 않는다
        if (this == null || openId != _openCount)
        {
            return;
        }

        // 받지 못했으면 화면에 알리고 멈춘다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"챔피언 '{championId}'의 상세 정보를 받지 못했습니다. : {request.result}, {request.error}");
            _nameText.text = "불러오지 못했습니다";
            return;
        }

        // data 안의 챔피언 한 명을 꺼낸다
        Dictionary<string, LoLChampionDetailData> details = LoLDataJsonParser.ParseData<LoLChampionDetailData>(request.downloadHandler.text);
        if (!details.TryGetValue(championId, out LoLChampionDetailData detail))
        {
            Debug.LogError($"받은 상세 JSON에 챔피언 '{championId}'가 없습니다.");
            _nameText.text = "불러오지 못했습니다";
            return;
        }

        // 이름, 칭호, 역할군, 배경 이야기를 적는다
        _nameText.text = detail.name;
        _titleText.text = detail.title;
        List<string> tagNames = new List<string>();
        foreach (string tag in detail.tags)
        {
            tagNames.Add(TagNames.TryGetValue(tag, out string tagName) ? tagName : tag);
        }

        _tagsText.text = string.Join(" · ", tagNames);
        _loreText.text = detail.lore;

        // 패시브와 Q·W·E·R을 차례로 그린다. 아이콘은 각 줄이 내려받고, 누르면 그 스킬 영상 창을 연다
        string videoKey = detail.key.PadLeft(4, '0');
        _skillItems[0].Show("패시브", detail.passive.name, string.Empty, detail.passive.description,
            $"https://ddragon.leagueoflegends.com/cdn/{version}/img/passive/{detail.passive.image.full}",
            string.Format(VideoUrlFormat, videoKey, "P"), _videoPopup.Open);
        for (int i = 0; i < SpellKeys.Length && i < detail.spells.Count; i++)
        {
            LoLChampionSpell spell = detail.spells[i];
            _skillItems[i + 1].Show(SpellKeys[i], spell.name, BuildSpellStats(spell, detail.partype), spell.description,
                $"https://ddragon.leagueoflegends.com/cdn/{version}/img/spell/{spell.image.full}",
                string.Format(VideoUrlFormat, videoKey, SpellKeys[i]), _videoPopup.Open);
        }

        // 대표 그림(기본 스킨)을 내려받는다. 대표 그림 주소에는 버전이 들어가지 않는다
        Texture2D splash = await LoLTextureDownloader.DownloadAsync($"https://ddragon.leagueoflegends.com/cdn/img/champion/splash/{championId}_0.jpg");

        // 받는 사이 닫거나 다른 챔피언을 열었으면 받은 텍스처를 버린다
        if (this == null || openId != _openCount)
        {
            if (splash != null)
            {
                Destroy(splash);
            }

            return;
        }

        // 받은 대표 그림을 그린다
        _splashTexture = splash;
        _splashImage.texture = splash;
        _splashImage.enabled = splash != null;
    }

    // 스킬의 재사용 대기시간·소모값·사거리를 "재사용 대기시간 10초 · 마나 50 · 사거리 600"처럼 한 줄로 만든다
    private static string BuildSpellStats(LoLChampionSpell spell, string resourceName)
    {
        List<string> parts = new List<string>();

        // 1. 재사용 대기시간. 0이면 적지 않는다
        if (spell.cooldownBurn != "0")
        {
            parts.Add($"재사용 대기시간 {spell.cooldownBurn}초");
        }

        // 2. 소모값. 문구의 자원 이름과 소모값 자리를 채우고, 체력 비율처럼 채울 수 없는 자리가 남으면 적지 않는다
        string cost = spell.resource
            .Replace("{{ abilityresourcename }}", resourceName)
            .Replace("{{ cost }}", spell.costBurn);
        if (!cost.Contains("{{"))
        {
            parts.Add(cost);
        }

        // 3. 사거리. 25000은 자신에게 쓰거나 사거리 제한이 없는 스킬이라 적지 않는다
        if (spell.rangeBurn != "0" && spell.rangeBurn != "25000")
        {
            parts.Add($"사거리 {spell.rangeBurn}");
        }

        return string.Join(" · ", parts);
    }

    // 상세 화면을 닫는다. 받는 중인 응답은 버려진다
    public void Close()
    {
        _openCount++;
        _videoPopup.Close();
        ClearSplash();
        gameObject.SetActive(false);
    }

    // 대표 그림을 비우고, 내려받아 만든 텍스처를 지운다. 빈 RawImage는 흰 네모로 보이므로 숨긴다
    private void ClearSplash()
    {
        _splashImage.texture = null;
        _splashImage.enabled = false;
        if (_splashTexture != null)
        {
            Destroy(_splashTexture);
            _splashTexture = null;
        }
    }

    private void OnDestroy()
    {
        // 내려받아 만든 텍스처는 Unity가 저절로 지우지 않으므로 직접 지운다
        if (_splashTexture != null)
        {
            Destroy(_splashTexture);
        }
    }
}
