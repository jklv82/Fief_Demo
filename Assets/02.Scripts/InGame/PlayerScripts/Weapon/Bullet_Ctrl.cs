using UnityEngine;

// 투사체의 이동, 관통 처리, 영역 이탈 시 비활성화를 담당하는 컨트롤러
public class Bullet_Ctrl : MonoBehaviour
{
    #region 필드

    // 이 투사체의 데미지
    public float Damage;
    // 관통 횟수 (-100=무한 관통)
    public int Per;

    // Rigidbody2D 컴포넌트 참조
    Rigidbody2D rigid;

    #endregion

    #region 초기화

    // Rigidbody2D 컴포넌트 참조 획득
    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    void Start()
    {

    }

    void Update()
    {

    }

    // 데미지·관통 수·방향으로 투사체를 초기화하고 속도를 부여
    public void Init(float damage, int per, Vector3 dir)
    {
        Damage = damage;
        Per = per;

        if (per >= 0)
        {
            rigid.linearVelocity = dir * 15f;
        }
    }

    #endregion

    #region 충돌 처리

    // 적과 충돌 시 관통 횟수를 소모하고, 0 이하가 되면 비활성화
    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.CompareTag("Enemy") || Per == -100) return;

        Per--;

        if (Per < 0)
        {
            rigid.linearVelocity = Vector2.zero;
            gameObject.SetActive(false);
        }
    }

    // Area 밖으로 나가면 투사체 비활성화 (무한 관통 제외)
    private void OnTriggerExit2D(Collider2D coll)
    {
        if (!coll.CompareTag("Area") || Per == -100) return;

        gameObject.SetActive(false);
    }

    #endregion
}
