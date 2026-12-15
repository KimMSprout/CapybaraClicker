using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.Video;

// 스킬 영상 창. 영상 주소를 VideoPlayer로 받아 RenderTexture에 그리고, RawImage로 보여 준다. 영상이 없으면 그렇다고 적는다.
public class UI_SkillVideoPopup : MonoBehaviour
{
    [SerializeField] private VideoPlayer _videoPlayer;
    [SerializeField] private RawImage _videoImage;

    // 영상 크기의 가로세로 비율에 맞춰 RawImage 크기를 맞춘다
    [SerializeField] private AspectRatioFitter _aspectRatioFitter;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _statusText;
    [SerializeField] private Button _closeButton;

    // 영상이 그려지는 텍스처. 영상 크기가 바뀌면 다시 만든다
    private RenderTexture _renderTexture;

    // 열 때마다 1씩 올린다. 영상이 있는지 묻는 사이 닫거나 다른 스킬을 열었으면 늦게 온 응답을 버리는 데 쓴다
    private int _openCount;

    private void Awake()
    {
        // 영상이 준비되거나 받지 못했을 때 알림을 받고, 닫기 버튼을 연결한다
        _videoPlayer.prepareCompleted += OnPrepareCompleted;
        _videoPlayer.errorReceived += OnErrorReceived;
        _closeButton.onClick.AddListener(Close);
    }

    // 창을 열고, 영상이 있으면 준비한다. 준비가 끝나면 OnPrepareCompleted에서 재생한다
    public async void Open(string title, string videoUrl)
    {
        // 이번 열기 번호를 정하고, 창을 켜고 제목과 불러오는 중 문구를 적는다
        int openId = ++_openCount;
        gameObject.SetActive(true);
        _titleText.text = title;
        _statusText.text = "영상을 불러오는 중...";
        _statusText.enabled = true;

        // 전에 보던 영상의 마지막 장면이 보이지 않게 숨기고 멈춘다
        _videoImage.enabled = false;
        _videoPlayer.Stop();

        // 영상이 있는지 먼저 묻는다. 없는 주소를 VideoPlayer에 넘기면 Unity가 Console에 오류를 찍기 때문이다
        using UnityWebRequest request = UnityWebRequest.Head(videoUrl);
        await request.SendWebRequest();

        // 기다리는 사이 닫거나 다른 스킬을 열었으면 멈춘다
        if (this == null || openId != _openCount)
        {
            return;
        }

        // 영상이 없으면(서버가 403을 돌려준다) 화면에 알리고 멈춘다
        if (request.result != UnityWebRequest.Result.Success)
        {
            _statusText.text = "이 스킬은 영상이 없습니다";
            return;
        }

        // 영상이 있으면 새 주소를 준비한다
        _videoPlayer.url = videoUrl;
        _videoPlayer.Prepare();
    }

    // 영상을 멈추고 창을 닫는다. 확인 중인 응답은 버려진다
    public void Close()
    {
        _openCount++;
        _videoPlayer.Stop();
        gameObject.SetActive(false);
    }

    private void OnPrepareCompleted(VideoPlayer videoPlayer)
    {
        // 영상 크기에 맞는 RenderTexture가 없으면 새로 만든다
        int width = (int)videoPlayer.width;
        int height = (int)videoPlayer.height;
        if (_renderTexture == null || _renderTexture.width != width || _renderTexture.height != height)
        {
            if (_renderTexture != null)
            {
                _renderTexture.Release();
                Destroy(_renderTexture);
            }

            _renderTexture = new RenderTexture(width, height, 0);
            videoPlayer.targetTexture = _renderTexture;
            _videoImage.texture = _renderTexture;
        }

        // 화면 비율을 영상에 맞추고, 문구를 숨기고 영상을 보여 주며 재생한다
        _aspectRatioFitter.aspectRatio = (float)width / height;
        _statusText.enabled = false;
        _videoImage.enabled = true;
        videoPlayer.Play();
    }

    private void OnErrorReceived(VideoPlayer videoPlayer, string message)
    {
        // 영상이 있다고 확인했는데도 재생하지 못했으면(형식이나 연결 문제) 이유를 남기고 화면에 알린다
        Debug.LogWarning($"스킬 영상을 재생하지 못했습니다. ({videoPlayer.url}) : {message}");
        _videoImage.enabled = false;
        _statusText.text = "영상을 재생하지 못했습니다";
        _statusText.enabled = true;
    }

    private void OnDestroy()
    {
        // 알림 연결을 끊고, 만든 RenderTexture를 지운다
        _videoPlayer.prepareCompleted -= OnPrepareCompleted;
        _videoPlayer.errorReceived -= OnErrorReceived;
        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
        }
    }
}
