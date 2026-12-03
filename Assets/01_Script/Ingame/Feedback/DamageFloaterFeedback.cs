using UnityEngine;

// 맞은 자리 근처의 랜덤한 위치에 대미지 숫자 프리팹을 띄운다.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("대미지 숫자")]
    [SerializeField] private DamageFloater _floaterPrefab;

    [Header("랜덤 오프셋 (맞은 자리 기준 ±범위)")]
    [SerializeField] private Vector2 _randomOffsetRange = new Vector2(0.5f, 0.3f);

    private void Awake()
    {
        // 띄울 프리팹 칸이 비어 있으면 알린다
        if (_floaterPrefab == null)
        {
            Debug.LogError($"{nameof(DamageFloaterFeedback)}: Floater Prefab 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 Awake에서 알렸으므로 띄우지 않는다
        if (_floaterPrefab == null)
        {
            return;
        }

        // 맞은 자리에 랜덤한 오프셋을 더한다
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffsetRange.x, _randomOffsetRange.x),
            Random.Range(-_randomOffsetRange.y, _randomOffsetRange.y));
        ClickInfo offsetInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 카피바라 연출에 끌려가지 않도록 부모 없이 만들고 숫자를 띄운다
        DamageFloater floater = Instantiate(_floaterPrefab);
        floater.Show(offsetInfo);
    }
}
