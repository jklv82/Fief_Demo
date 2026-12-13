using System.Collections;
using UnityEngine;

// 몬스터의 이동, 피격, 사망, 드롭 처리를 담당하는 적 컨트롤러
public class Enemy_Ctrl : MonoBehaviour
{
    #region 필드

    public MonsterData data;
    public float speed;
    public float health;
    public float maxHealth;
    public RuntimeAnimatorController[] animCon;
    public Rigidbody2D target;
    public Collider2D coll;
    public MonsterRank myRank;

    bool isLive;
    public bool IsLive => isLive;

    Rigidbody2D rigid;
    Animator anim;
    SpriteRenderer spriter;
    WaitForFixedUpdate wait;

    // 행동 데이터 (이동/공격 패턴)
    MonsterBehaviorData behavior;
    // 투사체 데이터
    ProjectileData projData;
    // 원거리 공격 쿨다운 타이머
    float attackTimer;
    // 보스 FSM (보스 전용)
    Boss_FSM bossFSM;

    #endregion

    #region 초기화

    private void Awake()
    {
        rigid   = GetComponent<Rigidbody2D>();
        anim    = GetComponent<Animator>();
        spriter = GetComponent<SpriteRenderer>();
        wait    = new WaitForFixedUpdate();
        coll    = GetComponent<Collider2D>();
    }

    public void Init(MonsterData newData)
    {
        data = newData;

        myRank    = data.myRank;
        speed     = data.speed;
        maxHealth = data.health;
        health    = data.health;

        // 애니메이터 컨트롤러 선택
        if (animCon != null && data.spriteType < animCon.Length)
            anim.runtimeAnimatorController = animCon[data.spriteType];

        // 행동 데이터 로드
        behavior = string.IsNullOrEmpty(data.behaviorId) ? null
            : Resources.Load<MonsterBehaviorData>("Data/MonsterBehavior/" + data.behaviorId);

        // 투사체 데이터 로드
        projData = string.IsNullOrEmpty(data.projectileId) ? null
            : Resources.Load<ProjectileData>("Data/Projectile/" + data.projectileId);

        // 공격 쿨다운 초기값 (첫 공격 전 한 사이클 대기)
        attackTimer = behavior != null ? behavior.attackCooldown : 0f;

        // 보스 FSM 초기화
        bossFSM = GetComponent<Boss_FSM>();
        if (bossFSM != null && !string.IsNullOrEmpty(data.patternGroupId))
            bossFSM.Init(data.patternGroupId, this);

        transform.localScale = Vector3.one * data.spriteScale;

        isLive = true;
        coll.enabled = true;
        rigid.simulated = true;
        spriter.sortingOrder = 2;
        anim.SetBool("Dead", false);
    }

    private void OnEnable()
    {
        if (Game_Mgr.inst != null && Game_Mgr.inst.Player != null)
            target = Game_Mgr.inst.Player.GetComponent<Rigidbody2D>();
    }

    #endregion

    #region 이동

    private void FixedUpdate()
    {
        if (!Game_Mgr.inst.isLive || !isLive) return;
        if (target == null) return;

        var state = anim.GetCurrentAnimatorStateInfo(0);
        if (state.IsName("Hit") || state.IsName("Attack")) return;
        // 보스 패턴 실행 중 이동 제어권을 Boss_FSM에 넘김
        if (bossFSM != null && (bossFSM.State == Boss_FSM.BossState.Casting ||
                                 bossFSM.State == Boss_FSM.BossState.Active)) return;

        Vector2 toTarget = target.position - rigid.position;
        float   dist     = toTarget.magnitude;
        Vector2 moveVec  = Vector2.zero;

        if (behavior != null && behavior.moveType == MonsterMoveType.KeepDistance)
        {
            // 사거리 밖 → 접근
            if (dist > behavior.attackRange + 0.5f)
                moveVec = toTarget.normalized;
            // 너무 가까우면 → 후퇴
            else if (dist < behavior.keepDistance)
                moveVec = -toTarget.normalized;
            // 스위트스팟 → 정지 (moveVec = zero)
        }
        else
        {
            moveVec = toTarget.normalized; // 기본 추적
        }

        rigid.MovePosition(rigid.position + moveVec * speed * Time.fixedDeltaTime);
        rigid.linearVelocity = Vector2.zero;
    }

    #endregion

    #region 원거리 공격 타이머

    private void Update()
    {
        if (!Game_Mgr.inst.isLive || !isLive) return;
        // 보스 FSM이 있으면 일반 원거리 공격 타이머 스킵
        if (bossFSM != null) return;
        if (behavior == null || behavior.attackType != MonsterAttackType.Ranged) return;
        if (projData == null || projData.projectilePrefab == null) return;
        if (target == null) return;

        attackTimer -= Time.deltaTime;
        if (attackTimer > 0f) return;

        float dist = Vector2.Distance(rigid.position, target.position);
        if (dist <= behavior.attackRange)
        {
            attackTimer = behavior.attackCooldown;
            anim.SetTrigger("Attack");
        }
    }

    #endregion

    #region 스프라이트 반전

    private void LateUpdate()
    {
        if (!Game_Mgr.inst.isLive || !isLive) return;
        if (target != null)
            spriter.flipX = target.position.x < rigid.position.x;
    }

    #endregion

    #region 피격 및 사망

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.CompareTag("Bullet") || !isLive) return;
        TakeDamage(coll.GetComponent<Bullet_Ctrl>().Damage);
        StartCoroutine(KnockBack());
    }

    void Die()
    {
        isLive = false;
        coll.enabled = false;
        rigid.simulated = false;
        spriter.sortingOrder = 1;
        anim.SetBool("Dead", true);

        Game_Mgr.inst.kill++;
        if (data != null) Game_Mgr.inst.score += data.score;

        Exp_Mgr.inst?.SpawnExpGem(transform.position, myRank);
        DropItem_Mgr.inst?.SpawnItem(transform.position, myRank);

        if (Game_Mgr.inst.isLive)
            Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.Dead);
    }

    public void TakeDamage(float damage)
    {
        if (!isLive) return;
        health -= damage;
        if (health > 0)
        {
            anim.SetTrigger("Hit");
            Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.Hit);
        }
        else
        {
            Die();
        }
    }

    IEnumerator KnockBack()
    {
        yield return wait;
        Vector3 dirVec = transform.position - Game_Mgr.inst.Player.transform.position;
        rigid.AddForce(dirVec.normalized * 3, ForceMode2D.Impulse);
    }

    #endregion

    #region 애니메이션 이벤트

    // Attack 애니메이션 중 호출 → 투사체 발사
    public void ShootProjectile()
    {
        if (projData == null || projData.projectilePrefab == null || target == null) return;

        var obj = Game_Mgr.inst.pool.GetByPrefab(projData.projectilePrefab);
        obj.transform.position = transform.position;

        Vector2 dir = (target.position - rigid.position).normalized;
        var mp = obj.GetComponent<MonsterProjectile>();
        if (mp != null) mp.Init(dir, projData);
    }

    // Dead 애니메이션 종료 후 풀 반환
    public void Dead()
    {
        gameObject.SetActive(false);
    }

    #endregion
}
