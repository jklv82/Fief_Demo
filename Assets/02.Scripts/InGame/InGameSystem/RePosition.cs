using UnityEngine;

// Area 트리거를 벗어난 오브젝트(Ground, Enemy)를 플레이어 주변으로 재배치하는 컴포넌트
public class RePosition : MonoBehaviour
{
    #region 필드

    // 오브젝트의 Collider2D 참조
    Collider2D coll2D;

    #endregion

    #region 초기화

    // Collider2D 컴포넌트 참조 획득
    private void Awake()
    {
        coll2D = GetComponent<Collider2D>();
    }

    #endregion

    #region 재배치 처리

    // Area 트리거를 벗어날 때 태그에 따라 Ground나 Enemy를 재배치
    private void OnTriggerExit2D(Collider2D coll)
    {
        if (!coll.CompareTag("Area")) return;

        Vector3 playerPos = Game_Mgr.inst.Player.transform.position;
        Vector3 myPos = transform.position;


        switch (transform.tag)
        {
            case "Ground":
                float diffX = playerPos.x - myPos.x;
                float diffY = playerPos.y - myPos.y;
                float dirX = diffX < 0 ? -1 : 1;
                float dirY = diffY < 0 ? -1 : 1;
                diffX = Mathf.Abs(diffX);
                diffY = Mathf.Abs(diffY);
                if (diffX > diffY)
                {
                    transform.Translate(Vector3.right * dirX * 40);
                }
                else if (diffX < diffY)
                {
                    transform.Translate(Vector3.up * dirY * 40);
                }
                break;

            case "Enemy":
                if (coll2D.enabled)
                {
                    Vector3 dist = playerPos - myPos;
                    Vector3 ran = new Vector3(Random.Range(-3, 3), Random.Range(-3, 3), 0);
                    transform.Translate(ran + dist * 2);
                }
                break;
        }
    }

    #endregion
}
