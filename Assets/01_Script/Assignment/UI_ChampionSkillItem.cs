using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 챔피언 상세 화면의 스킬 한 줄. 아이콘, "Q  스킬 이름", 재사용 대기시간·소모값·사거리, 설명을 그리고, 누르면 스킬 이름과 영상 주소를 알린다.
public class UI_ChampionSkillItem : MonoBehaviour
{
    [SerializeField] private RawImage _iconImage;
    [SerializeField] private TextMeshProUGUI _nameText;

    // 재사용 대기시간·소모값·사거리 한 줄. 적을 것이 없으면(패시브) 숨긴다
    [SerializeField] private TextMeshProUGUI _statsText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private Button _button;

    // 눌렀을 때 넘길 스킬 이름과 영상 주소, 그리고 넘길 곳
    private string _skillName;
    private string _videoUrl;
    private Action<string, string> _onClick;

    // 지금 그려야 하는 아이콘 주소. 받는 사이 다른 챔피언으로 바뀌었는지 확인하는 데 쓴다
    private string _iconUrl;
    private Texture2D _iconTexture;

    private void Awake()
    {
        // 누르면 이 스킬의 이름과 영상 주소를 넘긴다. 아직 내용이 없으면 넘기지 않는다
        _button.onClick.AddListener(() =>
        {
            if (_videoUrl != null)
            {
                _onClick?.Invoke(_skillName, _videoUrl);
            }
        });
    }

    // 글자와 아이콘을 비운다. 다른 챔피언을 열 때 이전 내용이 잠깐 보이지 않게 한다
    public void Clear()
    {
        _iconUrl = null;
        _videoUrl = null;
        _nameText.text = string.Empty;
        _statsText.text = string.Empty;
        _statsText.gameObject.SetActive(false);
        _descriptionText.text = string.Empty;
        _iconImage.texture = null;
        _iconImage.enabled = false;
        if (_iconTexture != null)
        {
            Destroy(_iconTexture);
            _iconTexture = null;
        }
    }

    // 글자는 바로 적고, 아이콘은 내려받는 대로 그린다. stats가 비어 있으면 수치 줄을 숨긴다. 누르면 onClick에 스킬 이름과 영상 주소를 넘긴다
    public async void Show(string keyLabel, string skillName, string stats, string description, string iconUrl, string videoUrl, Action<string, string> onClick)
    {
        // 이전 내용을 비우고 이번 아이콘 주소와 누를 때 넘길 값을 기억한다
        Clear();
        _iconUrl = iconUrl;
        _skillName = $"{keyLabel}  {skillName}";
        _videoUrl = videoUrl;
        _onClick = onClick;

        // 설명의 <br>은 줄바꿈으로 바꾸고, <magicDamage> 같은 게임 전용 태그는 TMP가 글자 그대로 찍으므로 지운다
        string plainDescription = Regex.Replace(description.Replace("<br>", "\n"), "<[^>]+>", string.Empty);
        _nameText.text = $"<color=#C8962D>{keyLabel}</color>  {skillName}";
        _statsText.text = stats;
        _statsText.gameObject.SetActive(!string.IsNullOrEmpty(stats));
        _descriptionText.text = plainDescription;

        // 아이콘을 내려받는다
        Texture2D texture = await LoLTextureDownloader.DownloadAsync(iconUrl);

        // 받는 사이 줄이 지워졌거나 다른 스킬로 바뀌었으면 받은 텍스처를 버린다
        if (this == null || _iconUrl != iconUrl)
        {
            if (texture != null)
            {
                Destroy(texture);
            }

            return;
        }

        // 받은 아이콘을 그린다
        _iconTexture = texture;
        _iconImage.texture = texture;
        _iconImage.enabled = texture != null;
    }

    private void OnDestroy()
    {
        // 내려받아 만든 텍스처는 Unity가 저절로 지우지 않으므로 직접 지운다
        if (_iconTexture != null)
        {
            Destroy(_iconTexture);
        }
    }
}
