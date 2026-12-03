using DG.Tweening;
using UnityEngine;

// 카피바라를 직접 클릭했을 때 메인 카메라를 흔든다.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("카메라 흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private Vector2 _shakeStrength = new Vector2(0.15f, 0.15f);
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 흔들 메인 카메라를 한 번 찾아 둔다
        Camera mainCamera = Camera.main;

        // 메인 카메라가 없으면 흔들 수 없다고 알린다
        if (mainCamera == null)
        {
            Debug.LogError($"{nameof(CameraShakeFeedback)}: MainCamera 태그가 붙은 카메라를 찾지 못했습니다.", this);
            return;
        }

        // 카메라와 흔들기 전 기준 위치를 기억한다
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 자동 공격일 때는 흔들지 않는다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 카메라를 못 찾았으면 Awake에서 알렸으므로 흔들지 않는다
        if (_cameraTransform == null)
        {
            return;
        }

        // 이전 흔들기를 끊고 기준 위치로 되돌린다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // z는 그대로 두고 x, y만 흔든다
        Vector3 strength = new Vector3(_shakeStrength.x, _shakeStrength.y, 0f);
        _cameraTransform.DOShakePosition(_shakeDuration, strength, _shakeVibrato, _shakeRandomness);
    }
}
