using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때린다
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 매 프레임 자동 공격을 처리한다
        HandleAutoHit();
    }

    // 간격이 지날 때마다 카피바라를 한 번 때린다
    private void HandleAutoHit()
    {
        // 때릴 카피바라가 없으면 멈춘다
        if (_capybara == null)
        {
            return;
        }

        // 지난 시간을 쌓는다
        _elapsed += Time.deltaTime;

        // 간격이 아직 안 지났으면 기다린다
        if (_elapsed < _interval)
        {
            return;
        }

        // 타이머를 되돌리고 카피바라를 때린다
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}
