using UnityEngine;

// 건물 유형 열거형 (생산/제작/지원/스탯)
public enum BuildingType
{
    Production,
    Craft,
    Support,
    Stat
}

// 건물 데이터 ScriptableObject
[CreateAssetMenu(fileName = "BuildingData", menuName = "ScriptableObject/BuildingData")]
public class BuildingData : ScriptableObject
{
    #region 기본 정보

    [Header("--- Main Info ---")]
    // 건물 고유 ID
    public string id;
    // 건물 이름
    public string buildingName;
    // 건물 유형
    public BuildingType buildingType;

    #endregion

    #region 비용

    [Header("--- Cost ---")]
    // 건설 비용 (골드)
    public int costGold;

    #endregion

    #region 생산 설정

    [Header("--- Production ---")]
    // 생산할 자원 ID
    public string produceResourceId;
    // 1회 생산량
    public int produceAmount;
    // 생산 주기 (초)
    public float produceTime;

    #endregion

    #region 크기

    [Header("--- Size ---")]
    // 건물이 차지하는 X축 타일 크기
    public int sizeX;
    // 건물이 차지하는 Z축 타일 크기
    public int sizeZ;

    #endregion

    #region 업그레이드

    [Header("--- Upgrade ---")]
    // 최대 레벨
    public int maxLevel = 5;
    // 업그레이드 비용 (골드)
    public int upgradeCostGold = 200;
    // 업그레이드 시 생산량 증가량
    public int upgradeAmountBonus = 1;

    #endregion

    #region 설명 및 프리팹

    [Header("--- Description ---")]
    [TextArea]
    // 건물 설명 텍스트
    public string desc;

    [Header("--- Prefab ---")]
    // 건물 프리팹 참조
    public GameObject buildingPrefab;

    #endregion
}
