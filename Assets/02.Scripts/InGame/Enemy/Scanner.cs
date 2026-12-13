using UnityEngine;

// 지정 반경 내 적을 탐지하고 가장 가까운 타겟을 추적하는 스캐너
public class Scanner : MonoBehaviour
{
    #region 필드

    // 탐지 반경
    public float scanRange;
    // 탐지 대상 레이어 마스크
    public LayerMask targetLayer;
    // 이번 프레임에 탐지된 모든 적 Raycast 결과 배열
    public RaycastHit2D[] targets;
    // 탐지된 적 중 가장 가까운 타겟의 Transform
    public Transform nearestTarget;

    #endregion

    #region 탐지 처리

    void Start()
    {

    }

    void Update()
    {

    }

    // FixedUpdate마다 원형 캐스트로 주변 적을 탐지하고 최근접 타겟을 갱신
    private void FixedUpdate()
    {
        targets = Physics2D.CircleCastAll(transform.position, scanRange, Vector2.zero, 0, targetLayer);
        nearestTarget = GetNearest();
    }

    #endregion

    #region 최근접 타겟 계산

    // 탐지된 적 중 거리가 가장 짧은 Transform을 반환
    Transform GetNearest()
    {
        Transform result = null;
        float diff = 100;

        foreach (RaycastHit2D target in targets)
        {
            Vector3 myPos = transform.position;
            Vector3 targetPos = target.transform.position;
            // Vector3.Distance: 두 벡터 사이의 거리를 반환하는 함수
            float curDiff = Vector3.Distance(myPos, targetPos);

            if (curDiff < diff)
            {
                diff = curDiff;
                result = target.transform;
            }
        }
        return result;
    }

    #endregion
}
