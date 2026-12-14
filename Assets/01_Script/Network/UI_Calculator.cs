using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

// Calculate/Add 가 변환해주는 JSON <-> Class 직렬화 객체
[System.Serializable]
public class CalculateResult
{
    public float result;
}

public class UI_Calculator : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }
    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";


    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private TextMeshProUGUI _operatorText;


    private void Start()
    {
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    private async void OnOperationButtonClick(OperationType type)
    {
        // 누른 연산자를 두 입력 칸 사이에 보여 준다
        _operatorText.text = type switch
        {
            OperationType.Add => "+",
            OperationType.Sub => "-",
            OperationType.Mul => "*",
            OperationType.Div => "/",
            _ => string.Empty,
        };

        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        // 1. 결과값을 네트워크로 받아오고
        string result = await GetCalculateAsync(number1, number2, type);

        // 요청이 실패하면 결과 칸에 실패를 알리고 멈춘다
        if (result == null)
        {
            _resultText.text = "Error";
            return;
        }

        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);

        // 2. 그 결과값을 UI에 적용하고싶다.
        _resultText.text = calculateResult.result.ToString();
    }


    private async Task<string> GetCalculateAsync(int number1, int number2, OperationType type)
    {
        // 매개변수 파라미터
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 1.  주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다.
        await request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인하다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            return null;
        }

        return request.downloadHandler.text;
    }

}