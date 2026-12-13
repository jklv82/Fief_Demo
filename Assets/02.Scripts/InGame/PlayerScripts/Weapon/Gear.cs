using System.Collections;
using UnityEngine;

// 장갑(속도 증가)·신발(이동속도 증가) 유형의 장비 효과를 적용하는 컴포넌트
public class Gear : MonoBehaviour
{
    #region 필드

    // 이 장비의 아이템 유형 (Glove 또는 Shoe)
    public ItemData.ItemType type;
    // 현재 보정 비율
    public float rate;

    #endregion

    #region 초기화

    // 아이템 데이터로 장비를 초기화하고 효과를 즉시 적용
    public void Init(ItemData data)
    {
        name = "Gear " + data.itemId;
        transform.parent = Game_Mgr.inst.Player.transform;
        transform.localPosition = Vector3.zero;

        type = data.itemType;
        rate = data.damages[0];
        ApplyGear();
    }

    #endregion

    #region 레벨업

    // 새로운 보정 비율로 장비 효과를 재적용
    public void LevelUp(float rate)
    {
        this.rate = rate;
        ApplyGear();
    }

    #endregion

    #region 장비 효과 적용

    // 유형에 따라 속도 증가 또는 이동속도 증가 효과를 선택 적용
    void ApplyGear()
    {
        switch (type)
        {
            case ItemData.ItemType.Glove:
                RateUp();
                break;
            case ItemData.ItemType.Shoe:
                SpeedUp();
                break;
        }
    }

    // 플레이어 자식의 모든 Weapon에 회전 속도 또는 발사 간격 보정 적용
    void RateUp()
    {
        Weapon[] weapons = transform.parent.GetComponentsInChildren<Weapon>();

        foreach (Weapon weapon in weapons)
        {
            switch (weapon.id)
            {
                case 0:
                    float speed = 150 * Character.WeaponSpeed;
                    weapon.speed = speed + (speed * rate);
                    break;
                default:
                    speed = 0.5f * Character.WeaponRante;
                    weapon.speed = speed * (1f - rate);
                    break;
            }
        }
    }

    // 플레이어 이동 속도에 보정 비율을 적용
    void SpeedUp()
    {
        float speed = 3 * Character.Speed;
        Game_Mgr.inst.Player.speed = speed + speed * rate;
    }

    #endregion
}
