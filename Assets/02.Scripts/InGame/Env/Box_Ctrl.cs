using System.Collections;
using UnityEngine;

// 박스 오브젝트: 총알 피격 시 내구도를 소모하고 파괴 시 열리는 애니메이션 + 젬·아이템 드롭
public class Box_Ctrl : MonoBehaviour
{
    #region 필드

    [Header("설정")]
    public int maxHealth = 3;

    SpriteRenderer sr;
    Collider2D col;
    Animator anim;
    int health;
    bool isDead;

    #endregion

    #region 초기화

    void Awake()
    {
        sr  = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
    }

    // 풀에서 꺼낼 때마다 초기화
    void OnEnable()
    {
        health = maxHealth;
        isDead = false;
        col.enabled = true;
        if (anim != null) anim.Play("Idle", -1, 0f);
    }

    #endregion

    #region 피격

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;
        if (!other.CompareTag("Bullet")) return;

        var bullet = other.GetComponent<Bullet_Ctrl>();
        if (bullet == null) return;

        health -= (int)bullet.Damage;
        if (health <= 0) Break();
    }

    #endregion

    #region 파괴

    void Break()
    {
        isDead = true;
        col.enabled = false;

        // 열리는 즉시 드롭 (아이템이 상자 위치에서 튀어나오는 느낌)
        Exp_Mgr.inst?.SpawnExpGem(transform.position, MonsterRank.Box);
        DropItem_Mgr.inst?.SpawnItem(transform.position, MonsterRank.Box);

        if (anim != null)
            anim.SetTrigger("Open");   // 애니메이션 종료 이벤트에서 Dead() 호출
        else
            StartCoroutine(DelayedDead(0.5f));
    }

    // Animator 없는 경우 폴백
    IEnumerator DelayedDead(float delay)
    {
        yield return new WaitForSeconds(delay);
        Dead();
    }

    #endregion

    #region 애니메이션 이벤트

    // Box_Open 애니메이션 마지막 프레임 이벤트에서 호출 → 풀 반환
    public void Dead()
    {
        gameObject.SetActive(false);
    }

    #endregion
}
