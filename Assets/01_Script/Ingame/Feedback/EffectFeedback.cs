using UnityEngine;

// 맞은 자리에 지정한 파티클 이펙트를 팩토리에서 꺼내 재생한다.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트")]
    [SerializeField] private ParticleSystem _effectPrefab;

    private void Awake()
    {
        // 이펙트 프리팹 칸이 비어 있으면 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{nameof(EffectFeedback)}: Effect Prefab 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 Awake에서 알렸으므로 만들지 않는다
        if (_effectPrefab == null)
        {
            return;
        }

        // 맞은 자리에 프리팹의 z와 회전을 그대로 써서 팩토리에서 이펙트를 꺼내 재생한다
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, _effectPrefab.transform.position.z);
        EffectFactory.Create(_effectPrefab, position, _effectPrefab.transform.rotation);
    }
}
