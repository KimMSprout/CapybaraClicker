using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

// 웹 요청으로 주소의 텍스트를 받아 와 Console에 출력하는 테스트 클래스
public class TextRequestTest : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("url")] private string _url = "https://yuchan1203.github.io/YuchanWiki/";

    private void Start()
    {
        // 텍스트 요청 코루틴을 시작한다
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        // 요청을 만들고 끝나면 해제되도록 using으로 감싼다
        using (UnityWebRequest request = UnityWebRequest.Get(_url))
        {
            // 요청을 보내고 응답을 기다린다
            yield return request.SendWebRequest();

            // 실패하면 오류를 남기고 멈춘다
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"텍스트를 받지 못했습니다. : {request.error}");
                yield break;
            }

            // 받은 텍스트를 출력한다
            Debug.Log(request.downloadHandler.text);
        }
    }
}
