
using UnityEngine;

// 경험치 젬 아이템: 데이터 초기화, 플레이어 충돌 시 경험치 부여, 자석 흡인 이동 처리
public class ExpGem : MonoBehaviour
{
    #region 필드

    // 이 젬이 참조하는 ScriptableObject 데이터 (자동화 활용)
    public ExpGemData gemData;
    // 이 젬이 제공하는 경험치 양
    public float expAmount;
    // 자석 아이템에 의해 흡인 중 여부
    bool isAttracted;
    // 흡인 목표 Transform
    Transform attractTarget;
    // 흡인 이동 속도
    const float attractSpeed = 10f;

    #endregion

    #region 초기화

    // 젬 데이터로 경험치 수치를 초기화
    public void Init(ExpGemData newData)
    {
        gemData = newData;
        expAmount = gemData.expAmount;

        // 여기서 젬에 따라 스프라이트나 크기를 바꿀 수 있습니다.
        // 예: GetComponent<SpriteRenderer>().color = Color.green;
    }

    #endregion

    #region 충돌 처리

    // 플레이어와 충돌 시 경험치를 Game_Mgr에 추가하고 오브젝트 제거
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 경험치 추가 (젬에 저장된 수치만큼)
            Game_Mgr.inst.GetExp(gemData.expAmount);

            Destroy(gameObject);
        }
    }

    #endregion

    #region 자석 흡인

    // 자석 효과로 이 젬을 지정 목표 방향으로 흡인 시작
    public void Attract(Transform target)
    {
        isAttracted = true;
        attractTarget = target;
    }

    // 흡인 중일 때 목표 위치로 이동하고, 도착 시 경험치 부여 후 제거
    void Update()
    {
        if (!isAttracted || attractTarget == null) return;
        transform.position = Vector3.MoveTowards(transform.position, attractTarget.position, attractSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, attractTarget.position) < 0.15f)
        {
            Game_Mgr.inst.GetExp(expAmount);
            Destroy(gameObject);
        }
    }

    #endregion
}
