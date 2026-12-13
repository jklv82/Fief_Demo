using UnityEngine;

// 드롭된 특수 아이템: 플레이어 충돌 시 효과 적용, 자석 흡인 이동 처리
public class DpItem_Ctrl : MonoBehaviour
{
    #region 필드

    // 이 아이템의 ScriptableObject 데이터
    public SpecialItemData data;
    // 아이템 유형 (골드/회복/자석/폭탄)
    public SpecialItemType itemType;
    // 효과 수치 (골드량, 회복량, 폭탄 데미지 등)
    float itemValue;
    // 자석 흡인 중 여부
    bool isAttracted;
    // 흡인 목표 Transform
    Transform attractTarget;
    // 흡인 이동 속도
    const float attractSpeed = 10f;

    #endregion

    #region 초기화

    // 아이템 데이터로 유형과 효과 수치를 초기화
    public void Init(SpecialItemData newData)
    {
        data = newData;
        itemType = data.itemType;
        itemValue = data.value;
    }

    #endregion

    #region 충돌 처리

    // 플레이어와 충돌 시 효과를 적용하고 오브젝트를 제거
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isAttracted) return;
        if (collision.CompareTag("Player"))
        {
            ApplyEffect();
            Destroy(gameObject);
        }
    }

    #endregion

    #region 아이템 효과 적용

    // 아이템 유형에 따라 골드 추가, 회복, 자석 흡인, 폭탄 폭발 효과를 적용
    void ApplyEffect()
    {
        switch (itemType)
        {
            case SpecialItemType.Gold:
                Game_Mgr.inst.dropGold += (int)itemValue;
                break;

            case SpecialItemType.Heal:
                Game_Mgr.inst.health = Mathf.Min(
                    Game_Mgr.inst.health + itemValue,
                    Game_Mgr.inst.maxHealth
                );
                break;

            case SpecialItemType.Magnet:
                Transform playerTr = Game_Mgr.inst.Player.transform;
                foreach (var gem in FindObjectsByType<ExpGem>(FindObjectsSortMode.None))
                    gem.Attract(playerTr);
                foreach (var item in FindObjectsByType<DpItem_Ctrl>(FindObjectsSortMode.None))
                    if (item != this) item.Attract(playerTr);
                break;

            case SpecialItemType.Bomb:
                Collider2D[] cols = Physics2D.OverlapCircleAll(
                    transform.position, data.Radius
                );
                foreach (Collider2D col in cols)
                {
                    if (col.CompareTag("Enemy") &&
                        col.TryGetComponent<Enemy_Ctrl>(out Enemy_Ctrl enemy))
                    {
                        enemy.TakeDamage(itemValue);
                    }
                }
                break;
        }
    }

    #endregion

    #region 자석 흡인

    // 자석 효과로 이 아이템을 지정 목표 방향으로 흡인 시작
    public void Attract(Transform target)
    {
        isAttracted = true;
        attractTarget = target;
    }

    // 흡인 중일 때 목표 위치로 이동하고, 도착 시 효과 적용 후 제거
    void Update()
    {
        if (!isAttracted || attractTarget == null) return;
        transform.position = Vector3.MoveTowards(transform.position, attractTarget.position, attractSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, attractTarget.position) < 0.15f)
        {
            ApplyEffect();
            Destroy(gameObject);
        }
    }

    #endregion
}
