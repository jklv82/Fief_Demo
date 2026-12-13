using UnityEngine;

// 플레이어 위치를 따라 UI 요소를 월드→스크린 좌표 변환으로 추적하는 컴포넌트
public class Follow : MonoBehaviour
{
    #region 필드

    // 이 UI 요소의 RectTransform 참조
    RectTransform rect;

    #endregion

    #region 초기화

    // RectTransform 컴포넌트 참조 획득
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Start()
    {

    }

    void Update()
    {

    }

    #endregion

    #region 위치 추적

    // 플레이어 월드 좌표를 스크린 좌표로 변환해 UI 위치를 고정
    private void FixedUpdate()
    {
        rect.position = Camera.main.WorldToScreenPoint(Game_Mgr.inst.Player.transform.position);

    }

    #endregion
}
