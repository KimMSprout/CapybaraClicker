using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Networking;
using UnityEngine.UI;

// Data Dragon에서 챔피언 목록을 받아 이름 가나다순으로 정렬하고, 스크롤 목록의 Content 아래에 챔피언 칸을 하나씩 만든다.
// 검색창에 글자를 입력하는 동안 이름에 그 글자가 들어 있는 챔피언만 보여 준다. 한글처럼 조합 중인 글자도 포함해 거른다.
public class UI_ChampionList : MonoBehaviour
{
    [SerializeField] private string _version = "16.24.1";

    // 챔피언 칸을 넣을 Scroll View의 Content. Grid Layout Group이 칸을 줄 맞춰 놓는다
    [SerializeField] private Transform _content;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private UI_ChampionItem _itemPrefab;

    // 챔피언 칸을 누르면 여는 상세 화면
    [SerializeField] private UI_ChampionDetailPopup _detailPopup;

    // 검색창과, 맞는 챔피언이 없을 때 보여 줄 문구
    [SerializeField] private TMP_InputField _searchInput;
    [SerializeField] private TextMeshProUGUI _emptyText;

    // 만든 칸과 검색에 쓸 이름(띄어쓰기를 뺀 것)
    private readonly List<(string SearchName, GameObject Item)> _entries = new List<(string SearchName, GameObject Item)>();

    private void OnEnable()
    {
        // PC에서 한글을 조합하는 동안에는 검색창 text가 바뀌지 않으므로, 조합 중인 글자도 알림으로 받는다
        if (Keyboard.current != null)
        {
            Keyboard.current.onIMECompositionChange += OnIMECompositionChange;
        }
    }

    private void OnDisable()
    {
        // 알림 연결을 끊는다
        if (Keyboard.current != null)
        {
            Keyboard.current.onIMECompositionChange -= OnIMECompositionChange;
        }
    }

    private async void Start()
    {
        // 글자가 바뀔 때마다 거른다. 목록을 받기 전에 입력해도 받은 뒤 한 번 더 거른다
        _searchInput.onValueChanged.AddListener(Filter);
        _emptyText.gameObject.SetActive(false);

        // champion.json을 요청하고 응답을 기다린다
        using UnityWebRequest request = UnityWebRequest.Get($"https://ddragon.leagueoflegends.com/cdn/{_version}/data/ko_KR/champion.json");
        await request.SendWebRequest();

        // 받지 못했으면 이유를 남기고 멈춘다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"챔피언 목록을 받지 못했습니다. : {request.result}, {request.error}");
            return;
        }

        // ID를 키로 한 data를 읽어 목록으로 옮긴다
        Dictionary<string, LoLChampionData> championsById = LoLDataJsonParser.ParseData<LoLChampionData>(request.downloadHandler.text);
        List<LoLChampionData> champions = new List<LoLChampionData>(championsById.Values);

        // 한글 이름 가나다순으로 정렬한다. 한글 음절은 유니코드 순서가 가나다순이라 Ordinal로 비교한다
        champions.Sort((a, b) => string.CompareOrdinal(a.name, b.name));

        // 정렬한 순서대로 칸을 만들고, 이름과 초상화 주소, 눌렀을 때 상세 화면을 여는 방법을 넘긴다
        foreach (LoLChampionData champion in champions)
        {
            UI_ChampionItem item = Instantiate(_itemPrefab, _content);
            item.Show(champion.id, champion.name, $"https://ddragon.leagueoflegends.com/cdn/{_version}/img/champion/{champion.image.full}",
                championId => _detailPopup.Open(_version, championId));
            _entries.Add((champion.name.Replace(" ", string.Empty), item.gameObject));
        }

        // 받는 사이 입력한 검색어가 있으면 그것으로 거른다
        Filter(_searchInput.text);
    }

    // 조합 중인 글자(예: "리"를 치는 도중)를 검색창의 확정된 글자 뒤에 붙여 거른다. 조합이 끝나면 onValueChanged가 다시 거른다
    private void OnIMECompositionChange(IMECompositionString composition)
    {
        // 검색창에 입력하는 중일 때만 거른다
        if (!_searchInput.isFocused)
        {
            return;
        }

        Filter(_searchInput.text + composition.ToString());
    }

    // 이름에 검색어가 들어 있는 칸만 켠다. 띄어쓰기는 무시하고, 검색어가 비어 있으면 모두 켠다
    private void Filter(string query)
    {
        // 검색어에서 띄어쓰기를 뺀다
        string keyword = query.Replace(" ", string.Empty);

        // 칸마다 이름에 검색어가 들어 있는지 보고 켜거나 끈다. 꺼진 칸은 Grid Layout Group이 건너뛴다
        int shownCount = 0;
        foreach ((string searchName, GameObject item) in _entries)
        {
            bool isMatch = keyword.Length == 0 || searchName.Contains(keyword, StringComparison.OrdinalIgnoreCase);
            item.SetActive(isMatch);
            if (isMatch)
            {
                shownCount++;
            }
        }

        // 맞는 챔피언이 없으면 문구를 보여 주고, 결과의 맨 위로 올린다
        _emptyText.gameObject.SetActive(_entries.Count > 0 && shownCount == 0);
        _scrollRect.verticalNormalizedPosition = 1f;
    }
}
