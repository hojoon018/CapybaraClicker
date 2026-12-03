using DG.Tweening;
using UnityEngine;

// 카피바라를 수동으로 클릭했을 때 카메라를 짧게 흔드는 피드백
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("흔들 카메라 (비우면 Main Camera)")]
    [SerializeField] private Camera _camera;

    [Header("흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.1f;
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 칸이 비어 있으면 Main Camera를 쓴다
        if (_camera == null)
        {
            _camera = Camera.main;
        }

        // 그래도 카메라가 없으면 오류를 알린다
        if (_camera == null)
        {
            Debug.LogError($"{name}의 CameraShakeFeedback: _camera 칸이 비어 있고 Main Camera도 없습니다.", this);
            return;
        }

        // 카메라 Transform과 원래 위치를 저장해 둔다
        _cameraTransform = _camera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 수동 클릭일 때만 흔든다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 카메라가 없으면 Awake에서 이미 알렸으므로 멈춘다
        if (_cameraTransform == null)
        {
            return;
        }

        // 이전 흔들기를 끊고 원래 위치로 되돌린다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 원래 위치를 기준으로 카메라를 흔든다
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness);
    }
}
