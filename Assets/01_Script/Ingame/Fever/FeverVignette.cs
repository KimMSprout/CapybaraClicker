using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

// 피버 동안 화면 가장자리에 주황색 비네팅을 켠다. 비네팅 값은 Volume Profile에 두고, 여기서는 Volume의 무게만 바꾼다.
public class FeverVignette : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    [SerializeField] private float _fadeDuration = 0.3f;

    private bool _isShown;

    private void Start()
    {
        // 처음에는 비네팅을 끈 채로 시작한다
        _volume.weight = 0f;

        // 피버 상태가 바뀌면 다시 맞춘다
        FeverManager.Instance.OnFeverChanged += Refresh;
    }

    private void OnDestroy()
    {
        // 남은 트윈을 끊는다
        DOTween.Kill(this);

        // 매니저가 남아 있을 때만 구독을 해제한다
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 피버 여부가 그대로면 할 일이 없다
        bool isFever = FeverManager.Instance.IsFever;
        if (isFever == _isShown)
        {
            return;
        }

        // 피버에 들어가면 서서히 켜고, 끝나면 서서히 끈다
        _isShown = isFever;
        DOTween.Kill(this);
        DOTween.To(() => _volume.weight, weight => _volume.weight = weight, isFever ? 1f : 0f, _fadeDuration).SetTarget(this);
    }
}
