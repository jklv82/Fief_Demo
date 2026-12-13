using UnityEngine;

// 커스텀 메뉴에서 생성하는 아이템 데이터 ScriptableObject
[CreateAssetMenu(fileName ="Item",menuName ="Scriptble Object/ItemData")]
public class ItemData : ScriptableObject
{
    #region 열거형

    // 아이템 유형 정의 (근접/원거리/장갑/신발/회복)
    public enum ItemType
    {
        Melee,
        Range,
        Glove,
        Shoe,
        Heal
    }

    #endregion

    #region 필드

    [Header("--- Main Info ---")]
    // 아이템 유형
    public ItemType itemType;
    // 아이템 고유 ID
    public int itemId;
    // 아이템 이름
    public string itemName;
    [TextArea]
    // 아이템 설명 텍스트
    public string itemDesc;
    // 아이템 아이콘 스프라이트
    public Sprite itemIcon;

    [Header("--- Level Data ---")]
    // 기본 데미지 수치
    public float baseDamage;
    // 기본 발사 수
    public int baseCount;
    // 레벨별 데미지 배열
    public float[] damages;
    // 레벨별 발사 수 배열
    public int[] counts;

    [Header("--- Weapon ---")]
    // 투사체 프리팹
    public GameObject projectile;
    // 손에 표시될 스프라이트
    public Sprite hand;

    #endregion
}
