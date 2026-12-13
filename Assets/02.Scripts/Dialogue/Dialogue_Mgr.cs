using UnityEngine;

// 대화 UI 메뉴 애니메이션 열기/닫기를 관리하는 매니저
public class Dialogue_Mgr : MonoBehaviour
{
    #region 필드

    // 메뉴 애니메이션을 제어하는 Animator 컴포넌트
    [SerializeField] private Animator Anim;
    // 메뉴가 열려 있는지 여부
    bool isMenuOpen = true;

    #endregion

    #region 초기화

    // MaskAnim 오브젝트에서 Animator 컴포넌트를 찾아 참조
    private void Awake()
    {
        GameObject maskObj = GameObject.Find("MaskAnim");

        if (maskObj != null)
        {
            Anim = maskObj.GetComponent<Animator>();
        }
    }

    // 시작 시 메뉴 초기 상태를 Hide 파라미터에 반영
    private void Start()
    {
        if (Anim != null)
        {
            Anim.SetBool("Hide", isMenuOpen);
        }
    }

    #endregion

    #region 메뉴 제어

    // 메뉴 버튼 클릭 시 열기/닫기 토글
    public void MenuClick()
    {
        if (Anim == null)
        {
            Debug.LogWarning("[Dialogue_Mgr] Animator가 연결되지 않았습니다.");
            return;
        }

        isMenuOpen = !isMenuOpen;
        Anim.SetBool("Hide", isMenuOpen);
    }

    #endregion
}
