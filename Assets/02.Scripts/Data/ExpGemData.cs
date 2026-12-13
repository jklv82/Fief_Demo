using System.Collections.Generic;
using UnityEngine;

// 경험치 젬 유형 열거형
public enum GemType { S_Green, B_Green, Blue, Yellow }

// 몬스터 등급 열거형
public enum MonsterRank
{
    Normal,
    Elite,
    Boss,
    Box
}

// 몬스터 등급별 드롭 확률 구조체
[System.Serializable]
public struct DropRate
{
    // 대상 몬스터 등급
    public MonsterRank rank;
    // 드롭 확률 (0~100)
    public float chance;
}

// 경험치 젬 데이터 ScriptableObject
[CreateAssetMenu(fileName = "NewExpGem", menuName = "Scriptble Object/ExpGemData")]
public class ExpGemData : ScriptableObject
{
    #region 필드

    // 젬 고유 ID
    public string gemID;
    // 젬 이름
    public string gemName;
    // 젬 유형
    public GemType gemType;
    // 획득 시 제공하는 경험치 양
    public float expAmount;

    // 리스트 droppableFrom의 dropChance를 묶어서 관리
    public List<DropRate> dropRates = new List<DropRate>();

    // 젬 프리팹 참조
    public GameObject gemPrefab;

    #endregion
}
