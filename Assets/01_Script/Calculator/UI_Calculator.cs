using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using System.Globalization;
using System.Linq.Expressions;
using UnityEngine.Networking;

public class UI_Calculator : MonoBehaviour
{
    private const int TimeoutSeconds = 10;
    private const string ResultLabel = "result:";

    [SerializeField] private string _url = "http://10.20.0.4:8000/calculate";
    [SerializeField] private string _query = "add";

    [Header("Feild InputFields")]
    [SerializeField] private TMP_InputField _leftInputField;
    [SerializeField] private TMP_InputField _rightInputField;

    [SerializeField] private TextMeshProUGUI _operatorText;
    [SerializeField] private TextMeshProUGUI _resultText;

    [Header("Operator Buttons")]
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subtractButton;
    [SerializeField] private Button _multipleButton;
    [SerializeField] private Button _divideButton;

    private bool Validate()
    {
        if (_leftInputField == null || _rightInputField == null)
        {
            return false;
        }

        if (_leftInputField.text == "" || _rightInputField.text == "")
        {
            return false;
        }

        return true;
    }

    public void OnAddButtonClicked()
    {
        if (!Validate())
        {
            return;
        }

        StartCoroutine(GetText("+"));
    }

    public void OnSubtractButtonClicked()
    {
        if (!Validate())
        {
            return;
        }

        StartCoroutine(GetText("-"));
    }

    public void OnMultipleButtonClicked()
    {
        if (!Validate())
        {
            return;
        }

        StartCoroutine(GetText("*"));
    }

    public void OnDivideButtonClicked()
    {
        if (!Validate())
        {
            return;
        }

        StartCoroutine(GetText("/"));
    }

    private IEnumerator GetText(string oper)
    {
        int number1 = int.Parse(_leftInputField.text);
        int number2 = int.Parse(_rightInputField.text);

        switch (oper)
        {
            case "+":
                _query = "add";
                break;
            case "-":
                _query = "sub";
                break;
            case "*":
                _query = "mul";
                break;
            case "/":
                _query = "div";
                break;
        }

        // 서버 주소에 계산 종류와 두 수를 붙여 요청 주소를 만든다
        string url = $"{_url}/{_query}?number1={number1}&number2={number2}";

        // 요청을 만들고 끝나면 해제되도록 using으로 감싼다
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            // 서버가 응답하지 않아도 요청이 오래 남지 않게 시간 제한을 둔다
            request.timeout = TimeoutSeconds;

            // 요청을 보내고 응답을 기다린다
            yield return request.SendWebRequest();

            // 실패하면 오류를 남기고 멈춘다
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"계산 결과를 받지 못했습니다. : {request.error}");
                yield break;
            }

            // 응답 ["result: 59"]에서 "result:" 뒤의 글자만 잘라 낸다
            string text = request.downloadHandler.text;
            int labelIndex = text.IndexOf(ResultLabel, StringComparison.Ordinal);
            if (labelIndex < 0)
            {
                Debug.LogError($"계산 결과의 형식이 잘못되었습니다. : {text}");
                yield break;
            }

            string valueText = text.Substring(labelIndex + ResultLabel.Length).Trim(' ', '"', ']');

            // 잘라 낸 글자를 숫자로 바꾼다. 나눗셈 결과도 받을 수 있게 소수로 읽는다
            if (!double.TryParse(valueText, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
            {
                Debug.LogError($"계산 결과를 숫자로 바꾸지 못했습니다. : {text}");
                yield break;
            }

            // 숫자만 결과 칸에 보여 준다
            _resultText.text = result.ToString(CultureInfo.InvariantCulture);
        }
    }
}
