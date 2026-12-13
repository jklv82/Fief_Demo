using System.Collections.Generic;
using UnityEngine;

// 챕터 정보를 담는 ScriptableObject 데이터 클래스
[CreateAssetMenu(fileName = "ChapterData", menuName = "Game/ChapterData")]
public class ChapterData : ScriptableObject
{
    #region 필드

    // 월드 번호
    public int world = 1;
    // 챕터 번호
    public int chapter = 1;
    // 제한 시간 (초)
    public float timeLimit = 120f;

    [Header("별 조건")]
    // 별 2개 조건: 처치해야 할 목표 킬 수
    public int killTarget = 50;
    // 별 3개 조건: 클리어 시 유지해야 할 HP 비율 (0~1)
    [Range(0f, 1f)] public float hpPercent = 0.5f;

    [Header("스폰 몬스터")]
    // 이 챕터에서 스폰 허용된 몬스터 목록 (체크된 것만 등장, 비어있으면 Spanwer가 전체 몬스터로 대체)
    public List<MonsterData> allowedMonsters = new List<MonsterData>();

    // 챕터 레이블 프로퍼티 (예: "1-1")
    public string ChapterLabel => $"{world}-{chapter}";

    #endregion
}
