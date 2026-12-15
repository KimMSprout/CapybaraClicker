using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 주소의 이미지를 내려받아 Texture2D로 돌려준다. 챔피언 초상화, 스킬 아이콘, 대표 그림이 함께 쓴다.
public static class LoLTextureDownloader
{
    // 받지 못하면 이유를 남기고 null을 돌려준다. 받은 텍스처는 쓰는 쪽이 다 쓰면 Destroy해야 한다
    public static async Task<Texture2D> DownloadAsync(string url)
    {
        // 이미지를 요청하고 응답을 기다린다
        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        await request.SendWebRequest();

        // 받지 못했으면 이유를 남긴다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"이미지를 받지 못했습니다. ({url}) : {request.error}");
            return null;
        }

        // 받은 이미지를 텍스처로 돌려준다
        return DownloadHandlerTexture.GetContent(request);
    }
}
