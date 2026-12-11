using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

// 웹 요청으로 주소의 이미지를 받아 와 RawImage에 보여 주는 테스트 클래스
public class TextureRequestTest : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("url")] private string _url;
    [SerializeField] private RawImage _rawImage;

    private void Start()
    {
        // 이미지 요청 코루틴을 시작한다
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        // 텍스처 전용 요청을 만들고 끝나면 해제되도록 using으로 감싼다
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url))
        {
            // 요청을 보내고 응답을 기다린다
            yield return request.SendWebRequest();

            // 실패하면 오류를 남기고 멈춘다
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"이미지를 받지 못했습니다. : {request.error}");
                yield break;
            }

            // 받은 텍스처를 RawImage에 넣는다
            _rawImage.texture = DownloadHandlerTexture.GetContent(request);

            Debug.Log(_rawImage.texture.width + "x" + _rawImage.texture.height);

            _rawImage.SetNativeSize();
        }
    }
}
