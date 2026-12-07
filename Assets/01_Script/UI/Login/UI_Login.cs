using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면. 이메일·비밀번호 입력 칸과 안내 글, 로그인 버튼을 다룬다.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;

    private void Start()
    {
        // 가입·로그인 유스케이스를 만든다
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 처음에는 안내 글을 비워 둔다
        _messageText.text = string.Empty;

        // 로그인 버튼을 연결한다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 연결을 끊는다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 두 칸의 글자로 가입이나 로그인을 한다
        AuthResult result = _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        // 실패하면 이유를 한국어로 보여 준다
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 보여 주고 Console에도 남긴다
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);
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
