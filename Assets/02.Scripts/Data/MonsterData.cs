using UnityEngine;

// 몬스터 정보를 담는 ScriptableObject 데이터 클래스
[CreateAssetMenu(fileName = "MonsterData", menuName = "ScriptableObject/MonsterData")]
public class MonsterData : ScriptableObject
{
    #region 필드

    // 몬스터 고유 ID
    public string enemyID;
    // 몬스터 이름
    public string enemyName;
    // 스프라이트 애니메이션 타입 인덱스
    public int spriteType;
    // 몬스터 등급 (일반/엘리트/보스/박스)
    public MonsterRank myRank;
    // 체력
    public float health;
    // 이동 속도
    public float speed;
    // 적 여부 플래그
    public bool isEnemy;
    // 공격 데미지
    public float damage;
    // 정적 몬스터(고정 위치) 여부
    public bool isStatic;
    // 스프라이트 크기 스케일
    public float spriteScale;
    // 처치 시 획득 점수
    public int score;
    // 보스 여부
    public bool isBoss;
    // 몬스터 추가 정보 텍스트
    public string info;
    // 몬스터 프리팹 참조
    public GameObject enemyPrefab;

    [Header("# Behavior")]
    //행동 고유 ID
    public string behaviorId;
    //투사체 고유 ID
    public string projectileId;
    //보스 패턴 고유 ID
    public string patternGroupId;

    #endregion
}
