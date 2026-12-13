using UnityEngine;

// 플레이어 손의 위치·회전·스프라이트 순서를 좌우 반전에 맞게 갱신하는 컨트롤러
public class Hand_Ctrl : MonoBehaviour
{
    #region 필드

    // 왼손 여부 (true=왼손, false=오른손)
    public bool isLeft;
    // 이 손에 장착된 무기 스프라이트 렌더러
    public SpriteRenderer spriter;

    // 플레이어 본체 SpriteRenderer 참조
    SpriteRenderer player;

    // 오른손 기본 로컬 위치
    Vector3 rightPos = new Vector3(0.35f, -0.15f, 0);
    // 오른손 반전 시 로컬 위치
    Vector3 rightPosReverse = new Vector3(-0.15f, -0.15f, 0);
    // 왼손 기본 회전값
    Quaternion leftRot = Quaternion.Euler(0, 0, -35);
    // 왼손 반전 시 회전값
    Quaternion leftRotReverse = Quaternion.Euler(0, 0, -135);

    #endregion

    #region 초기화

    // 부모 오브젝트에서 플레이어 SpriteRenderer를 가져옴
    private void Awake()
    {
        player = GetComponentsInParent<SpriteRenderer>()[1];
    }

    #endregion

    #region 손 위치 갱신

    // 플레이어 반전 여부에 따라 손의 위치·회전·스프라이트 순서를 갱신
    private void LateUpdate()
    {
        bool isReverse = player.flipX;

        if (isLeft) // 왼손
        {
            transform.localRotation = isReverse ? leftRotReverse : leftRot;
            spriter.flipY = isReverse;
            spriter.sortingOrder = isReverse ? 4 : 6;
        }
        else // 오른손
        {
            transform.localPosition = isReverse ? rightPosReverse : rightPos;
            spriter.flipX = isReverse;
            spriter.sortingOrder = isReverse ? 6 : 4;
        }
    }

    #endregion
}
