using Lean.Pool;
using UnityEngine;

// 맞은 자리 근처에 랜덤한 오프셋을 더해 대미지 숫자(DamageFloater)를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("띄울 프리팹")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (±X, ±Y, 월드 단위)")]
    [SerializeField] private Vector2 _randomOffsetRange = new Vector2(0.4f, 0.2f);

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류를 알린다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError($"{name}의 DamageFloaterFeedback: _damageFloaterPrefab 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 Awake에서 이미 알렸으므로 멈춘다
        if (_damageFloaterPrefab == null)
        {
            return;
        }

        // 맞은 자리에 더할 랜덤 오프셋을 정한다
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffsetRange.x, _randomOffsetRange.x),
            Random.Range(-_randomOffsetRange.y, _randomOffsetRange.y));

        // 오프셋을 더한 위치로 클릭 정보를 새로 만든다
        ClickInfo offsetInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 카피바라 크기·움직임을 따라가지 않도록 부모 없이 풀에서 꺼내고 숫자를 띄운다
        DamageFloater floater = LeanPool.Spawn(_damageFloaterPrefab, offsetInfo.HitPosition, Quaternion.identity);
        floater.Show(offsetInfo);
    }
}
