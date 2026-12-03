using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 맞은 위치에 대미지 숫자를 띄워 튀어나오고 떠오르며 사라지게 하는 플로터
public class DamageFloater : MonoBehaviour, IPoolable
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("손 클릭 (Manual)")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;

    [Header("오리 공격 (Auto)")]
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기")]
    [SerializeField] private float _popStartScale = 0.3f;
    [SerializeField] private float _popDuration = 0.2f;

    [Header("떠오르기")]
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _riseDuration = 0.8f;

    [Header("흐려지기")]
    [SerializeField] private float _fadeDelay = 0.4f;

    private Sequence _sequence;

    private void Awake()
    {
        // 글자 칸이 비어 있으면 오류를 알린다
        if (_damageText == null)
        {
            Debug.LogError($"{name}의 DamageFloater: _damageText 칸이 비어 있습니다.", this);
        }
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 Tween을 끊는다
        _sequence?.Kill();
    }

    public void OnSpawn()
    {
        // 위치·글자·색·크기는 Show에서 매번 다시 정하므로 할 일이 없다
    }

    public void OnDespawn()
    {
        // 풀로 돌아갈 때 남은 Tween을 끊는다
        _sequence?.Kill();
        _sequence = null;
    }

    public void Show(ClickInfo clickInfo)
    {
        // 글자가 없으면 Awake에서 이미 알렸으므로 풀로 돌려보내고 끝낸다
        if (_damageText == null)
        {
            LeanPool.Despawn(this);
            return;
        }

        // 클릭 종류에 맞는 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 맞은 위치에 대미지 글자를 적는다
        transform.position = clickInfo.HitPosition;
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;

        // 시작 크기에서 출발하도록 맞춘다
        transform.localScale = Vector3.one * (targetScale * _popStartScale);

        // 튀어나오기, 떠오르기, 흐려지기를 한 Sequence로 묶는다
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeDelay);
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeDelay, DOTween.ToAlpha(() => _damageText.color, c => _damageText.color = c, 0f, fadeDuration));

        // 끝나면 풀로 돌려보낸다
        _sequence.OnComplete(() => LeanPool.Despawn(this));
    }
}
