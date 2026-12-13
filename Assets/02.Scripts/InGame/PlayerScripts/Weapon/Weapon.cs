using System;
using UnityEngine;

// 무기의 회전 공격(근접) 또는 타이머 발사(원거리)를 처리하는 컨트롤러
public class Weapon : MonoBehaviour
{
    #region 필드

    // 무기 ID (0=근접 회전, 그 외=원거리 발사)
    public int id;
    // 풀 매니저에서 사용할 프리팹 인덱스
    public int prefabId;
    // 데미지 수치
    public float damage;
    // 동시에 활성화되는 투사체 수
    public int count;
    // 근접: 회전 속도 / 원거리: 발사 간격
    public float speed;

    // 원거리 발사 타이머
    float timer;
    // 플레이어 컨트롤러 참조
    Player_Ctrl player;

    #endregion

    #region 초기화

    // 플레이어 컨트롤러 참조 획득
    private void Awake()
    {
        player = Game_Mgr.inst.Player;
    }

    #endregion

    #region 업데이트

    // 게임 진행 중 무기 유형에 따라 회전 또는 발사 처리
    private void Update()
    {
        if (!Game_Mgr.inst.isLive)
            return;

        switch (id)
        {
            case 0:
                transform.Rotate(Vector3.back * speed * Time.deltaTime);
                break;
            default:
                timer += Time.deltaTime;

                if (timer > speed)
                {
                    timer = 0f;
                    Fire();
                }
                break;
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            LevelUp(10, 1);
        }
    }

    #endregion

    #region 레벨업

    // 무기 데미지와 발사 수를 갱신하고 배치 또는 기어 효과를 재적용
    public void LevelUp(float damage, int count)
    {
        this.damage = damage * Character.Damage;
        this.count += count;

        if (id == 0)
            Batch();

        player.BroadcastMessage("ApplyGear", SendMessageOptions.DontRequireReceiver);
    }

    #endregion

    #region 초기화(아이템 데이터)

    // 아이템 데이터로 무기를 초기 설정 (이름, 데미지, 카운트, 손 스프라이트)
    public void Init(ItemData data)
    {
        //Basic Set
        name = "Weapon " + data.itemId;
        transform.parent = player.transform;
        transform.localPosition = Vector3.zero;
        //Basic Set

        //Property Set
        id = data.itemId;
        damage = data.baseDamage * Character.Damage;
        count = data.baseCount + Character.Count;
        //Property Set

        for (int i = 0; i < Game_Mgr.inst.pool.prefFabs.Length; i++)
        {
            if (data.projectile == Game_Mgr.inst.pool.prefFabs[i])
            {
                prefabId = i;
                break;
            }
        }

        switch (id)
        {
            case 0:
                speed = 150 * Character.WeaponSpeed;
                Batch();
                break;
            default:
                speed = 0.5f * Character.WeaponRante;
                break;
        }
        //Hand Set
        Hand_Ctrl hand = player.hands[(int)data.itemType];
        hand.spriter.sprite = data.hand;
        hand.gameObject.SetActive(true);

        player.BroadcastMessage("ApplyGear", SendMessageOptions.DontRequireReceiver);
    }

    #endregion

    #region 발사 / 배치

    // 근접 무기 투사체를 원형으로 배치
    void Batch()
    {
        for (int i = 0; i < count; i++)
        {
            Transform bullet;
            if (i < transform.childCount)
            {
                bullet = transform.GetChild(i);
            }
            else
            {
                bullet = Game_Mgr.inst.pool.Get(prefabId).transform;
                bullet.parent = transform;
            }
            bullet.localPosition = Vector3.zero;
            bullet.localRotation = Quaternion.identity;

            Vector3 rotVec = Vector3.forward * 360 * i / count;
            bullet.Rotate(rotVec);
            bullet.Translate(bullet.up * 1.5f, Space.World);
            bullet.GetComponent<Bullet_Ctrl>().Init(damage, -100, Vector3.zero);  //-100 is Infinity per
        }
    }

    // 가장 가까운 적 방향으로 투사체를 발사
    private void Fire()
    {
        if (!player.scanner.nearestTarget)
            return;

        Vector3 targetPos = player.scanner.nearestTarget.position;
        Vector3 dir = targetPos - transform.position;
        dir = dir.normalized;

        Transform bullet = Game_Mgr.inst.pool.Get(prefabId).transform;
        bullet.position = transform.position;
        // FromToRotation: 기준 방향에서 목표 방향으로 회전하는 함수
        bullet.rotation = Quaternion.FromToRotation(Vector3.up, dir);
        bullet.GetComponent<Bullet_Ctrl>().Init(damage, count, dir);

        Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.Range);
    }

    #endregion
}
