using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 챔피언 목록의 한 칸. 초상화를 내려받아 그리고, 그 아래에 이름을 적으며, 누르면 챔피언 ID를 알린다.
public class UI_ChampionItem : MonoBehaviour
{
    [SerializeField] private RawImage _portraitImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Button _button;

    // 이 칸의 챔피언 ID와, 눌렀을 때 그 ID를 넘길 곳
    private string _championId;
    private Action<string> _onClick;

    // 내려받은 초상화. 칸이 사라질 때 함께 지운다
    private Texture2D _portraitTexture;

    private void Awake()
    {
        // 누르면 이 칸의 챔피언 ID를 넘긴다
        _button.onClick.AddListener(() => _onClick?.Invoke(_championId));
    }

    // 이름을 바로 적고, 초상화는 내려받는 대로 그린다
    public async void Show(string championId, string championName, string portraitUrl, Action<string> onClick)
    {
        // 누를 때 쓸 ID와 넘길 곳을 기억하고 이름을 적는다
        _championId = championId;
        _onClick = onClick;
        _nameText.text = championName;

        // 받기 전에는 빈 RawImage가 흰 네모로 보이므로 숨긴다
        _portraitImage.enabled = false;

        // 초상화를 내려받는다
        Texture2D texture = await LoLTextureDownloader.DownloadAsync(portraitUrl);

        // 받는 사이 칸이 지워졌으면 받은 텍스처를 버린다
        if (this == null)
        {
            if (texture != null)
            {
                Destroy(texture);
            }

            return;
        }

        // 받은 이미지를 초상화에 그린다
        _portraitTexture = texture;
        _portraitImage.texture = texture;
        _portraitImage.enabled = texture != null;
    }

    private void OnDestroy()
    {
        // 내려받아 만든 텍스처는 Unity가 저절로 지우지 않으므로 직접 지운다
        if (_portraitTexture != null)
        {
            Destroy(_portraitTexture);
        }
    }
}
