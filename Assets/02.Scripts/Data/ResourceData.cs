using UnityEngine;

// 영지 자원 유형 열거형 (광물/식량/마법)
public enum TerritoryResourceType
{
    Mineral,
    Food,
    Magic
}

// 영지 자원 데이터 ScriptableObject
[CreateAssetMenu(fileName = "ResourceData", menuName = "ScriptableObject/ResourceData")]
public class ResourceData : ScriptableObject
{
    #region 필드

    // 자원 고유 ID
    public string id;
    // 자원 이름
    public string resourceName;
    // 자원 유형
    public TerritoryResourceType resourceType;
    [TextArea]
    // 자원 설명 텍스트
    public string desc;
    // 자원 아이콘 스프라이트
    public Sprite resourceIcon;

    #endregion
}
