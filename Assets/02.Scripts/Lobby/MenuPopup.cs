using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 마스크 컨테이너 높이를 애니메이션으로 조정하여 메뉴를 열고 닫는 팝업 컨트롤러
public class MenuPopup : MonoBehaviour
{
    #region 필드

    [Header("Mask")]
    // 높이 애니메이션으로 열림/닫힘을 표현할 마스크 컨테이너
    public RectTransform maskContainer;

    // 현재 메뉴 열림 여부
    bool isOpen;
    // 완전히 펼쳐진 상태의 높이
    float fullHeight;
    // 진행 중인 애니메이션 코루틴 참조
    Coroutine animRoutine;

    #endregion

    #region 초기화

    // 초기 높이를 저장하고 컨테이너를 닫힌 상태(높이 0)로 설정
    void Awake()
    {
        fullHeight = maskContainer.sizeDelta.y;
        var size = maskContainer.sizeDelta;
        size.y = 0f;
        maskContainer.sizeDelta = size;
    }

    #endregion

    #region 메뉴 토글

    // 현재 상태에 따라 메뉴를 열거나 닫음
    public void Toggle()
    {
        if (isOpen) CloseMenu();
        else OpenMenu();
    }

    // 메뉴를 열린 상태로 전환하며 높이 증가 애니메이션 시작
    public void OpenMenu()
    {
        isOpen = true;
        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(Animate(fullHeight));
    }

    // 메뉴를 닫힌 상태로 전환하며 높이 감소 애니메이션 시작
    public void CloseMenu()
    {
        isOpen = false;
        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(Animate(0f));
    }

    #endregion

    #region 애니메이션

    // 0.18초 동안 이즈아웃으로 목표 높이까지 마스크 컨테이너 높이를 보간
    IEnumerator Animate(float targetH)
    {
        Vector2 size = maskContainer.sizeDelta;
        float from = size.y;
        float elapsed = 0f;
        const float duration = 0.18f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            // ease-out
            t = 1f - (1f - t) * (1f - t);
            size.y = Mathf.Lerp(from, targetH, t);
            maskContainer.sizeDelta = size;
            yield return null;
        }

        size.y = targetH;
        maskContainer.sizeDelta = size;
    }

    #endregion
}
