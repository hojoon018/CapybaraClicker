using UnityEngine;

// 씬에 하나만 존재하는 MonoBehaviour를 T.Instance로 접근하게 해 주는 싱글톤 베이스 클래스
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 중복된 자신을 파괴한다
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        // 자신을 유일한 인스턴스로 등록한다
        _instance = (T)this;
    }

    protected virtual void OnDestroy()
    {
        // 등록된 인스턴스가 자신이면 참조를 비운다
        if (_instance == this)
        {
            _instance = null;
        }
    }
}
