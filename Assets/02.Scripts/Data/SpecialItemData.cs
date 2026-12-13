using System.Collections.Generic;
using UnityEngine;

// 특수 아이템 유형 열거형 (골드/회복/자석/폭탄)
public enum SpecialItemType { Gold, Heal, Magnet, Bomb }

// 특수 드롭 아이템 데이터 ScriptableObject
[CreateAssetMenu(fileName = "DropItem", menuName = "Scriptble Object/SpecialItemData")]
public class SpecialItemData : ScriptableObject
{
    #region 필드

    // 아이템 고유 ID
    public string itemID;
    // 아이템 이름
    public string itemName;
    // 아이템 유형
    public SpecialItemType itemType;
    // 효과 수치 (골드량, 회복량 등)
    public float value;

    // 등급별 드롭 확률 목록
    public List<DropRate> dropRates = new List<DropRate>();

    // 효과 지속 시간 (초)
    public int Duration;
    // 효과 반경 (Bomb 등에 사용)
    public int Radius;

    // 아이템 프리팹 참조
    public GameObject itemPrefab;

    #endregion
}
