using Lean.Pool;
using UnityEngine;

// 맞은 자리에 지정한 파티클 이펙트를 만들어 재생하는 피드백
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("띄울 파티클 프리팹 (루트에 ParticleSystem)")]
    [SerializeField] private ParticleSystem _effectPrefab;

    [Header("이 시간(초)이 지나면 이펙트를 풀로 돌려보낸다")]
    [SerializeField] private float _lifeTime = 2f;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류를 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{name}의 EffectFeedback: _effectPrefab 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 Awake에서 이미 알렸으므로 멈춘다
        if (_effectPrefab == null)
        {
            return;
        }

        // 카피바라를 따라가지 않도록 부모 없이 맞은 자리에 풀에서 꺼낸다
        ParticleSystem effect = LeanPool.Spawn(_effectPrefab, clickInfo.HitPosition, Quaternion.identity);

        // 재사용한 이펙트에 남은 파티클을 지우고 자식 파티클까지 처음부터 재생한다
        effect.Clear(true);
        effect.Play(true);

        // 반복 재생 이펙트도 남지 않도록 정해진 시간 뒤에 풀로 돌려보낸다
        LeanPool.Despawn(effect, _lifeTime);
    }
}
