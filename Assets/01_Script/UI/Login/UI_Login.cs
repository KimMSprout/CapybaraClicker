using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면. 이메일·비밀번호로 로그인하고, 성공하면 로딩 화면을 보이며 출석 보상표를 받은 뒤 게임 씬을 연다.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "SampleScene";

    // 비동기 로딩의 progress는 0.9에서 멈추고 나머지는 씬을 켜는 단계이다
    private const float LoadProgressMax = 0.9f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly EmailSpecification _emailSpec = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpec = new PasswordSpecification();

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private DownloadAttendanceRewardsUseCase _downloadAttendanceRewardsUseCase;
    private bool _isLoading;

    private void Start()
    {
        // 가입·로그인 유스케이스와 출석 보상표 받기 유스케이스를 만든다
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();
        _downloadAttendanceRewardsUseCase = new DownloadAttendanceRewardsUseCase();

        // 처음에는 안내 글을 비우고, 아직 입력이 없으므로 로그인 버튼을 막아 둔다
        _messageText.text = string.Empty;
        _loginButton.interactable = false;

        // 로그인 버튼과 두 입력 칸을 연결한다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);
    }

    private void OnDestroy()
    {
        // 로그인 버튼과 두 입력 칸의 연결을 끊는다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
    }

    private void OnInputChanged(string text)
    {
        // 이메일 명세를 지키지 않으면 이유를 보여 주고 버튼을 막는다
        if (!_emailSpec.IsSatisfiedBy(_emailInput.text))
        {
            _messageText.text = _emailSpec.ErrorMessage;
            _loginButton.interactable = false;
            return;
        }

        // 비밀번호 명세를 지키지 않으면 이유를 보여 주고 버튼을 막는다
        if (!_passwordSpec.IsSatisfiedBy(_passwordInput.text))
        {
            _messageText.text = _passwordSpec.ErrorMessage;
            _loginButton.interactable = false;
            return;
        }

        // 둘 다 지키면 안내 글을 비우고 버튼을 켠다
        _messageText.text = string.Empty;
        _loginButton.interactable = true;
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 요청 중이거나 게임 씬을 불러오는 중이면 다시 하지 않는다
        if (_isLoading)
        {
            return;
        }

        // 서버를 기다리는 동안 버튼과 입력 칸을 막는다
        SetInteractable(false);
        _messageText.text = "로그인 중...";

        // 두 칸의 글자로 가입이나 로그인을 한다
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        // 실패하면 이유를 한국어로 보여 주고 다시 누를 수 있게 푼다
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            SetInteractable(true);
            return;
        }

        // 성공하면 로그인한 이메일을 보여 주고 Console에도 남긴다
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // 플레이어 데이터를 불러온다. 실패하면 이유를 보여 주고 다시 누를 수 있게 푼다
        try
        {
            await PlayerDataManager.Instance.LoadAsync();
        }
        catch (Exception e)
        {
            // Todo. 여러 문제로 데이터 불러오기에 실패한다면??
            // 1. 3번 정도 재시도를 한다.
            // 2. 그래도 실패하면 안내 팝업과 함께 게임 재시작을 유도한다.
            Debug.LogError(e);
            _messageText.text = "데이터를 불러오지 못했습니다. 다시 시도해 주세요.";
            SetInteractable(true);
            return;
        }

        // 게임 씬을 불러오기 시작한다
        StartCoroutine(LoadGameScene());
    }

    private void SetInteractable(bool value)
    {
        // 요청 중 표시와 버튼·입력 칸의 잠금을 함께 바꾼다
        _isLoading = !value;
        _loginButton.interactable = value;
        _emailInput.interactable = value;
        _passwordInput.interactable = value;
    }

    private IEnumerator LoadGameScene()
    {
        // 로그인 화면을 끄고 로딩 화면을 켠다
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        _progressSlider.value = 0f;
        _progressText.text = "0%";

        // 게임 씬의 출석 매니저가 쓸 보상표를 먼저 받아 둔다
        bool isRewardReady = false;
        yield return _downloadAttendanceRewardsUseCase.Execute(isReady => isRewardReady = isReady);

        // 쓸 보상표가 없으면 로그인 화면으로 돌아가 다시 누르게 한다
        if (!isRewardReady)
        {
            _loadingPanel.SetActive(false);
            _loginPanel.SetActive(true);
            _messageText.text = "출석 보상 정보를 받지 못했습니다. 네트워크를 확인하고 다시 시도해 주세요.";
            SetInteractable(true);
            yield break;
        }

        // 게임 씬을 비동기로 불러온다
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 진행률을 슬라이더와 글자로 보인다
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / LoadProgressMax);
            _progressSlider.value = progress;
            _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
            yield return null;
        }
    }

    private static string GetFailMessage(AuthFailReason? failReason)
    {
        // 실패 이유마다 안내 글을 고른다
        switch (failReason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입한 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입하지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
