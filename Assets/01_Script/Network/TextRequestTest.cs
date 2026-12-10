using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

public class TextRequestTest : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("url")] private string _url = "https://yuchan1203.github.io/YuchanWiki/";

    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        UnityWebRequest request = UnityWebRequest.Get(_url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못해습니다. : {request.error}");
        }

        Debug.Log(request.downloadHandler.text);
    }
}
