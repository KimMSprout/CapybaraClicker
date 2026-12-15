using UnityEngine;
using UnityEngine.UI;

// 롤 백과사전의 홈 화면. 버튼으로 각 화면을 열고, 각 화면의 홈 버튼을 누르면 홈 화면으로 돌아온다.
public class UI_LoLHome : MonoBehaviour
{
    [SerializeField] private Button _championListButton;
    [SerializeField] private Button _championQuizButton;
    [SerializeField] private Button _skinQuizButton;
    [SerializeField] private Button _itemQuizButton;

    // 챔피언 목록 화면과, 그 화면에서 홈으로 돌아오는 버튼
    [SerializeField] private GameObject _championListScreen;
    [SerializeField] private Button _championListHomeButton;

    // 챔피언 이름 맞추기 화면과, 그 화면에서 홈으로 돌아오는 버튼들(단계마다 하나씩)
    [SerializeField] private GameObject _championQuizScreen;
    [SerializeField] private Button[] _championQuizHomeButtons;

    // 스킨 보고 챔피언 맞추기 화면과, 그 화면에서 홈으로 돌아오는 버튼들
    [SerializeField] private GameObject _skinQuizScreen;
    [SerializeField] private Button[] _skinQuizHomeButtons;

    // 아이템 이름 맞추기 화면과, 그 화면에서 홈으로 돌아오는 버튼들
    [SerializeField] private GameObject _itemQuizScreen;
    [SerializeField] private Button[] _itemQuizHomeButtons;

    private void Awake()
    {
        // 챔피언 목록 버튼은 목록 화면을 열고, 목록 화면의 홈 버튼은 홈으로 돌아온다
        _championListButton.onClick.AddListener(() => OpenScreen(_championListScreen));
        _championListHomeButton.onClick.AddListener(() => CloseScreen(_championListScreen));

        // 퀴즈 화면도 같은 방식으로 열고 닫는다. 홈 버튼은 단계마다 하나씩 있다
        _championQuizButton.onClick.AddListener(() => OpenScreen(_championQuizScreen));
        foreach (Button homeButton in _championQuizHomeButtons)
        {
            homeButton.onClick.AddListener(() => CloseScreen(_championQuizScreen));
        }

        _skinQuizButton.onClick.AddListener(() => OpenScreen(_skinQuizScreen));
        foreach (Button homeButton in _skinQuizHomeButtons)
        {
            homeButton.onClick.AddListener(() => CloseScreen(_skinQuizScreen));
        }

        _itemQuizButton.onClick.AddListener(() => OpenScreen(_itemQuizScreen));
        foreach (Button homeButton in _itemQuizHomeButtons)
        {
            homeButton.onClick.AddListener(() => CloseScreen(_itemQuizScreen));
        }

        // 처음에는 홈 화면만 보인다
        _championListScreen.SetActive(false);
        _championQuizScreen.SetActive(false);
        _skinQuizScreen.SetActive(false);
        _itemQuizScreen.SetActive(false);
        gameObject.SetActive(true);
    }

    // 홈 화면을 숨기고 그 화면을 연다
    private void OpenScreen(GameObject screen)
    {
        screen.SetActive(true);
        gameObject.SetActive(false);
    }

    // 그 화면을 닫고 홈 화면으로 돌아온다
    private void CloseScreen(GameObject screen)
    {
        screen.SetActive(false);
        gameObject.SetActive(true);
    }
}
