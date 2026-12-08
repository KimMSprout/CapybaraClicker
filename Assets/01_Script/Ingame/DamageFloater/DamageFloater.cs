using DG.Tweening;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 튀어나오게 띄우고, 위로 올리며 흐리게 한 뒤 풀에 돌려준다.
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("클릭 종류별 모양")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("피버 중 직접 클릭 색 (두 색 사이에서 랜덤)")]
    [SerializeField] private Color _feverColorFrom = new Color(1f, 0.15f, 0.1f);
    [SerializeField] private Color _feverColorTo = new Color(1f, 0.6f, 0.1f);

    [Header("튀어나오기")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _popStartRatio = 0.3f;

    [Header("떠오르기")]
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _riseHeight = 1f;

    [Header("흐려지기")]
    [SerializeField] private float _fadeStartTime = 0.4f;

    private Sequence _sequence;

    public void Show(ClickInfo clickInfo)
    {
        // 글자 칸이 비어 있으면 알리고 풀에 돌려준다
        if (_damageText == null)
        {
            Debug.LogError($"{nameof(DamageFloater)}: DamageText 칸이 비어 있습니다.", this);
            DamageFloaterFactory.Release(this);
            return;
        }

        // 클릭 종류에 맞는 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 피버 중의 직접 클릭은 붉은색과 주황색 사이의 랜덤한 색으로 칠한다
        if (isManual && FeverManager.Instance != null && FeverManager.Instance.IsFever)
        {
            color = Color.Lerp(_feverColorFrom, _feverColorTo, Random.value);
        }

        // 대미지를 줄여 적고 색을 칠한다
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = new Color(color.r, color.g, color.b, 1f);

        // 맞은 자리에서 작은 크기로 시작한다
        transform.position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, transform.position.z);
        transform.localScale = Vector3.one * (targetScale * _popStartRatio);

        // 튀어나오기, 떠오르기, 흐려지기를 한 Sequence로 묶고 끝나면 풀에 돌려준다
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseHeight, _riseDuration));
        _sequence.Insert(_fadeStartTime, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, _riseDuration - _fadeStartTime));
        _sequence.OnComplete(() => DamageFloaterFactory.Release(this));
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 Tween을 끊는다
        if (_sequence != null && _sequence.IsActive())
        {
            _sequence.Kill();
        }
    }
}
