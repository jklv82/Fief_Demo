using UnityEngine;

// 가장 먼저 실행되어 Inst 프로퍼티로 접근 가능한 싱글톤 기반 Awake 설정
[DefaultExecutionOrder(-100)]
// Scene을 넘어도 파괴되지 않는 싱글톤 매니저 기반 클래스
public class G_Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    #region 필드

    // 싱글톤 인스턴스 (내부 참조)
    private static T m_Instance;
    // 앱 종료 중 여부 플래그 (종료 시 null 반환 방지)
    private static bool appIsClosing = false;

    #endregion

    #region 싱글톤 접근

    // 싱글톤 인스턴스 접근 프로퍼티
    public static T Inst
    {
        get
        {
            // 앱 종료 중이면 null 반환 (재생성 방지, 이벤트 루프 중 오브젝트 생성 방지)
            if (appIsClosing)
                return null;

            // Unity null 검사 (Destroy된 객체 처리)
            if (m_Instance == null)
            {
                // 1. 씬에 이미 인스턴스가 존재하는지 검사
                m_Instance = FindFirstObjectByType<T>();

                // 2. 없다면 새로 생성
                if (m_Instance == null)
                {
                    GameObject go = new GameObject(typeof(T).Name);
                    m_Instance = go.AddComponent<T>();
                }
            }

            return m_Instance;
        }
    }

    #endregion

    #region 초기화

    // 싱글톤 초기화 및 중복 방지 처리
    protected virtual void Awake()
    {
        // 인스턴스가 자신이 아니라면 중복 오브젝트이므로 파괴
        if (m_Instance != null && m_Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 현재 자신을 인스턴스로 등록
        m_Instance = this as T;

        // DontDestroyOnLoad는 루트 오브젝트에서만 작동하므로 부모 해제
        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        DontDestroyOnLoad(gameObject);
    }

    #endregion

    #region 앱 종료 처리

    // 앱 종료 시 하위 클래스에서 재정의 가능한 처리
    protected virtual void OnMyAppQuit() { }

    // 앱 종료 시 appIsClosing 플래그 설정
    private void OnApplicationQuit()
    {
        OnMyAppQuit();
        appIsClosing = true;
    }

    #endregion
}
