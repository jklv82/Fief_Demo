using UnityEngine;

// 타이틀 화면 안내 문구를 사인파로 부드럽게 반짝이게 하는 연출용 컴포넌트
public class TitlePulse : MonoBehaviour
{
    public CanvasGroup target;
    public float minAlpha = 0.45f;
    public float maxAlpha = 1f;
    public float speed = 2f;

    void Update()
    {
        if (target == null) return;
        float t = (Mathf.Sin(Time.unscaledTime * speed) + 1f) * 0.5f;
        target.alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
    }
}
