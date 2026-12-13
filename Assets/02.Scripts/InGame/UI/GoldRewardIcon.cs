using System;
using System.Collections;
using UnityEngine;

// 결과 화면에서 골드 아이콘이 목표 UI 위치로 베지어 곡선을 따라 날아가는 연출 컴포넌트
public class GoldRewardIcon : MonoBehaviour
{
    #region 필드

    // 이 아이콘의 RectTransform 참조
    RectTransform rect;

    #endregion

    #region 초기화

    // RectTransform 컴포넌트 참조 획득
    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    #endregion

    #region 이동 연출

    // 목표 위치까지 베지어 곡선으로 이동하고 도착 시 콜백 호출
    public void Play(RectTransform target, float duration, Action onArrive)
    {
        StartCoroutine(MoveRoutine(target, duration, onArrive));
    }

    // 시작→중간점→목표 베지어 곡선 이동 코루틴
    IEnumerator MoveRoutine(RectTransform target, float duration, Action onArrive)
    {
        Vector3 startPos = rect.position;

        // 시작 위치에 랜덤 오프셋 추가
        Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * 120f;

        startPos += (Vector3)randomOffset;

        // 위로 솟는 곡선 중간 포인트
        Vector3 midPoint =
            (startPos + target.position) * 0.5f +
            Vector3.up * UnityEngine.Random.Range(50f, 120f);

        Vector3 endPos = target.position;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float t = timer / duration;

            // 역제곱 이즈아웃 곡선 적용
            float curveT = 1f - Mathf.Pow(1f - t, 3f);

            // 2단계 선형 보간으로 베지어 근사
            Vector3 a = Vector3.Lerp(startPos, midPoint, curveT);
            Vector3 b = Vector3.Lerp(midPoint, endPos, curveT);

            rect.position = Vector3.Lerp(a, b, curveT);

            yield return null;
        }

        rect.position = endPos;

        onArrive?.Invoke();

        Destroy(gameObject);
    }

    #endregion
}
