using UnityEngine;

public class MonsterProjectile : MonoBehaviour
{
    // 스프라이트 기본 방향 보정값 (Inspector에서 프리팹별로 설정)
    // 오른쪽(→) 기본: 0   위쪽(↑) 기본: -90   왼쪽(←) 기본: -180 또는 180
    [SerializeField] float spriteOffset = 0f;

    Vector2 dir;
    float speed;
    float damage;
    float lifeTime;
    float timer;
    float facingAngle;
    Rigidbody2D rigid;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        timer = 0;
    }

    public void Init(Vector2 direction, ProjectileData data)
    {
        dir         = direction.normalized;
        speed       = data.speed;
        damage      = data.damage;
        lifeTime    = data.lifeTime;
        timer       = 0;
        facingAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + spriteOffset;
    }

    void FixedUpdate()
    {
        if (!Game_Mgr.inst.isLive) return;

        rigid.MoveRotation(facingAngle);

        timer += Time.fixedDeltaTime;
        if (timer >= lifeTime)
        {
            gameObject.SetActive(false);
            return;
        }

        rigid.MovePosition(rigid.position + dir * speed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<Player_Ctrl>();
        if (player != null) player.TakeDamage(damage);

        gameObject.SetActive(false);
    }
}
