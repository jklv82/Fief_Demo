using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 보스 전용 FSM — BossPatternData 리스트를 순환하며 패턴 실행
// Enemy_Ctrl과 같은 GameObject에 부착. Enemy_Ctrl.Init()에서 자동으로 Init() 호출됨.
public class Boss_FSM : MonoBehaviour
{
    public enum BossState { Idle, Casting, Active, Cooldown }

    public BossState State { get; private set; } = BossState.Idle;

    Enemy_Ctrl   enemy;
    Rigidbody2D  rigid;
    Animator     anim;

    List<BossPatternData> patternList = new List<BossPatternData>();
    int  currentIndex = 0;
    int  phase        = 1;   // 1=HP>66%  2=33~66%  3=HP<33%
    bool running      = false;

    // ─────────────────────────────── 초기화
    public void Init(string patternGroupId, Enemy_Ctrl enemyCtrl)
    {
        enemy = enemyCtrl;
        rigid = GetComponent<Rigidbody2D>();
        anim  = GetComponent<Animator>();

        patternList.Clear();
        var all = Resources.LoadAll<BossPatternData>("Data/BossPattern");
        foreach (var p in all)
            if (p.patternGroupId == patternGroupId)
                patternList.Add(p);

        // patternId 기준 정렬 (시트 순서 유지)
        patternList.Sort((a, b) => string.CompareOrdinal(a.patternId, b.patternId));

        currentIndex = 0;
        State        = BossState.Idle;
        running      = false;
    }

    // ─────────────────────────────── 업데이트
    void Update()
    {
        if (enemy == null || !Game_Mgr.inst.isLive || !enemy.IsLive) return;
        if (patternList.Count == 0) return;

        // 페이즈 갱신
        float ratio = enemy.health / enemy.maxHealth;
        phase = ratio > 0.66f ? 1 : ratio > 0.33f ? 2 : 3;

        // Idle일 때 다음 패턴 시작
        if (State == BossState.Idle && !running)
        {
            var next = GetNextPattern();
            if (next != null) StartCoroutine(RunPattern(next));
        }
    }

    // ─────────────────────────────── 패턴 선택 (순환)
    BossPatternData GetNextPattern()
    {
        int count = patternList.Count;
        for (int i = 0; i < count; i++)
        {
            int idx = (currentIndex + i) % count;
            if (patternList[idx].minPhase <= phase)
            {
                currentIndex = (idx + 1) % count;
                return patternList[idx];
            }
        }
        return null;
    }

    // ─────────────────────────────── 패턴 실행 코루틴
    IEnumerator RunPattern(BossPatternData pattern)
    {
        running = true;
        Vector2 targetPos = enemy.target != null
            ? enemy.target.position
            : rigid.position;

        // ── Casting (예고) ──
        State = BossState.Casting;
        if (!string.IsNullOrEmpty(pattern.animTrigger))
            anim.SetTrigger(pattern.animTrigger);

        GameObject warning = null;
        if (pattern.warningPrefab != null)
            warning = Instantiate(pattern.warningPrefab, targetPos, Quaternion.identity);

        yield return new WaitForSeconds(pattern.castTime);

        // ── Active (공격 실행) ──
        State = BossState.Active;
        if (warning != null) Destroy(warning);

        yield return StartCoroutine(ExecuteAttack(pattern, targetPos));

        // ── Cooldown ──
        State = BossState.Cooldown;
        yield return new WaitForSeconds(pattern.cooldown);

        State   = BossState.Idle;
        running = false;
    }

    // ─────────────────────────────── 패턴 타입 디스패치
    IEnumerator ExecuteAttack(BossPatternData pattern, Vector2 targetPos)
    {
        switch (pattern.patternType)
        {
            case BossPatternType.GroundSlam:
            case BossPatternType.ShockWave:
            case BossPatternType.ClubSlam:
                DoAoE(pattern);
                yield return new WaitForSeconds(pattern.activeTime);
                break;

            case BossPatternType.RockThrow:
            case BossPatternType.StonePillar:
                DoProjectile(pattern, targetPos);
                yield return new WaitForSeconds(pattern.activeTime);
                break;

            case BossPatternType.Charge:
            case BossPatternType.ChargeSwing:
                yield return StartCoroutine(DoCharge(pattern, targetPos));
                break;

            case BossPatternType.RockFall:
                yield return StartCoroutine(DoRockFall(pattern, targetPos));
                break;

            case BossPatternType.Enrage:
                yield return StartCoroutine(DoEnrage(pattern));
                break;

            case BossPatternType.Regeneration:
                DoRegen(pattern);
                yield return new WaitForSeconds(pattern.activeTime);
                break;

            default:
                yield return new WaitForSeconds(pattern.activeTime);
                break;
        }
    }

    // ─────────────────────────────── 개별 패턴 구현

    // 원형 AoE 데미지
    void DoAoE(BossPatternData pattern)
    {
        SpawnEffect(pattern.effectPrefab, rigid.position, pattern.activeTime);

        var hits = Physics2D.OverlapCircleAll(rigid.position, pattern.radius);
        foreach (var hit in hits)
            if (hit.CompareTag("Player"))
                hit.GetComponent<Player_Ctrl>()?.TakeDamage(pattern.damage);
    }

    // 투사체 발사 (기존 MonsterProjectile 풀 활용)
    void DoProjectile(BossPatternData pattern, Vector2 targetPos)
    {
        if (string.IsNullOrEmpty(pattern.projectileId)) return;
        var projData = Resources.Load<ProjectileData>("Data/Projectile/" + pattern.projectileId);
        if (projData == null || projData.projectilePrefab == null) return;

        Vector2 baseDir = (targetPos - rigid.position).normalized;
        int cnt = Mathf.Max(1, pattern.count);
        float spread = cnt > 1 ? pattern.interval : 0f;

        for (int i = 0; i < cnt; i++)
        {
            float angle = (i - (cnt - 1) * 0.5f) * spread;
            Vector2 dir = Quaternion.Euler(0, 0, angle) * baseDir;

            var obj = Game_Mgr.inst.pool.GetByPrefab(projData.projectilePrefab);
            obj.transform.position = transform.position;
            obj.GetComponent<MonsterProjectile>()?.Init(dir, projData);
        }
    }

    // 돌격: activeTime 동안 targetPos 방향으로 빠르게 이동
    IEnumerator DoCharge(BossPatternData pattern, Vector2 targetPos)
    {
        Vector2 dir     = (targetPos - rigid.position).normalized;
        float   elapsed = 0f;

        while (elapsed < pattern.activeTime)
        {
            rigid.MovePosition(rigid.position + dir * pattern.speed * Time.fixedDeltaTime);
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();

            // 플레이어 충돌 검사
            var hit = Physics2D.OverlapCircle(rigid.position, 0.5f);
            if (hit != null && hit.CompareTag("Player"))
            {
                hit.GetComponent<Player_Ctrl>()?.TakeDamage(pattern.damage);
                break;
            }
        }
    }

    // 낙하 공격: count개를 interval 간격으로 targetPos 주변에
    IEnumerator DoRockFall(BossPatternData pattern, Vector2 targetPos)
    {
        int cnt = Mathf.Max(1, pattern.count);
        for (int i = 0; i < cnt; i++)
        {
            Vector2 pos = targetPos + Random.insideUnitCircle * pattern.range;

            SpawnEffect(pattern.effectPrefab, pos, 0.8f);

            var hits = Physics2D.OverlapCircleAll(pos, pattern.radius);
            foreach (var hit in hits)
                if (hit.CompareTag("Player"))
                    hit.GetComponent<Player_Ctrl>()?.TakeDamage(pattern.damage);

            yield return new WaitForSeconds(pattern.interval);
        }
    }

    // 격노: activeTime 동안 이동 속도 1.5배 부스트
    IEnumerator DoEnrage(BossPatternData pattern)
    {
        float orig = enemy.speed;
        enemy.speed *= 1.5f;
        SpawnEffect(pattern.effectPrefab, rigid.position, pattern.activeTime);
        yield return new WaitForSeconds(pattern.activeTime);
        enemy.speed = orig;
    }

    // 회복
    void DoRegen(BossPatternData pattern)
    {
        enemy.health = Mathf.Min(enemy.health + pattern.damage, enemy.maxHealth);
        SpawnEffect(pattern.effectPrefab, rigid.position, pattern.activeTime);
    }

    // ─────────────────────────────── 유틸
    void SpawnEffect(GameObject prefab, Vector2 pos, float lifetime)
    {
        if (prefab == null) return;
        Destroy(Instantiate(prefab, pos, Quaternion.identity), lifetime);
    }
}
