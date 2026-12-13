using UnityEngine;

// 플레이어 입력 처리, 이동, 애니메이션, 피격 사망을 담당하는 컨트롤러
public class Player_Ctrl : MonoBehaviour
{
    #region 필드

    public float baseSpeed = 3.0f;
    public float speed;

    [HideInInspector]
    public Vector2 moveDir; // 최종 이동 방향 (키보드 또는 조이스틱)

    public Scanner scanner;
    public Hand_Ctrl[] hands;
    public RuntimeAnimatorController[] animCon;

    Rigidbody2D rigid;
    SpriteRenderer spriter;
    Animator anim;

    //--- Joystick 이동 처리 변수
    Vector2 m_JoyMvDir = Vector2.zero;
    bool isJoyStickMoving = false;
    #endregion

    #region 초기화

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriter = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        scanner = GetComponent<Scanner>();
        hands = GetComponentsInChildren<Hand_Ctrl>(true);
    }

    private void OnEnable()
    {
        speed = baseSpeed * Character.Speed;
        anim.runtimeAnimatorController = animCon[Game_Mgr.inst.PlayerId];
    }

    #endregion

    #region 입력 처리

    void Update()
    {
        if (!Game_Mgr.inst.isLive)
        {
            moveDir = Vector2.zero;
            return;
        }

        // 1. 키보드 입력 감지
        float keyX = Input.GetAxisRaw("Horizontal");
        float keyY = Input.GetAxisRaw("Vertical");

        if (keyX != 0 || keyY != 0)
        {
            // 키보드 입력이 있으면 우선 적용
            moveDir = new Vector2(keyX, keyY).normalized;
        }
        else if (isJoyStickMoving)
        {
            // 키보드 입력이 없고 조이스틱 입력이 있으면 적용
            moveDir = m_JoyMvDir;
        }
        else
        {
            // 둘 다 없으면 정지
            moveDir = Vector2.zero;
        }
    }

    #endregion

    #region 이동

    private void FixedUpdate()
    {
        if (!Game_Mgr.inst.isLive)
            return;

        // Update에서 결정된 moveDir 방향으로 안전하게 물리 이동 처리
        Vector2 nextVec = moveDir * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVec);
    }

    // 외부 조이스틱 UI 패널에서 이벤트로 호출하는 함수
    public void SetJoyStickMv(Vector2 joyMvDir)
    {
        if (joyMvDir.sqrMagnitude > 0.0f)
        {
            isJoyStickMoving = true;
            m_JoyMvDir = joyMvDir.normalized;
        }
        else
        {
            isJoyStickMoving = false;
            m_JoyMvDir = Vector2.zero;
        }
    }

    #endregion

    #region 애니메이션

    private void LateUpdate()
    {
        if (!Game_Mgr.inst.isLive)
            return;

        // 정지 상태가 아닐 때만 애니메이션 속도 및 방향 전환 적용
        anim.SetFloat("Speed", moveDir.magnitude);

        if (moveDir.x != 0)
        {
            spriter.flipX = moveDir.x < 0;
        }
    }

    #endregion

    #region 피격 및 사망

    private void OnCollisionStay2D(Collision2D coll)
    {
        if (!Game_Mgr.inst.isLive) return;

        // 몬스터별 dmg 스탯을 초당 접촉 피해량으로 사용 (이전엔 몬스터 종류 무관하게 고정 10/sec)
        float dmgPerSec = 10f;
        var enemy = coll.collider.GetComponent<Enemy_Ctrl>();
        if (enemy != null && enemy.data != null) dmgPerSec = enemy.data.damage;

        Game_Mgr.inst.health -= Time.fixedDeltaTime * dmgPerSec;
        CheckDead();
    }

    // 몬스터 투사체 피격 시 호출
    public void TakeDamage(float damage)
    {
        if (!Game_Mgr.inst.isLive) return;
        Game_Mgr.inst.health -= damage;
        CheckDead();
    }

    void CheckDead()
    {
        if (Game_Mgr.inst.health < 0)
        {
            for (int i = 2; i < transform.childCount; i++)
                transform.GetChild(i).gameObject.SetActive(false);
            anim.SetTrigger("Dead");
            Game_Mgr.inst.GameOver();
        }
    }

    #endregion
}