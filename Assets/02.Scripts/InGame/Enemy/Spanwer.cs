using System.Collections.Generic;
using UnityEngine;

// 시간 경과에 따라 몬스터와 박스를 스폰 포인트에 생성하는 스포너
public class Spanwer : MonoBehaviour
{
    #region 필드

    // 스폰 포인트 Transform 배열
    public Transform[] spawnPoint;

    [Header("Monster Database")]
    // 챕터에서 체크된 몬스터 전체 목록 (Normal + Elite, Boss/Box 제외)
    public List<MonsterData> monsterDatas = new List<MonsterData>();
    // 일반 스폰용 목록 (시간 경과에 따라 레벨 진행)
    List<MonsterData> normalMonsters = new List<MonsterData>();
    // 엘리트 스폰용 목록 (일정 주기마다 랜덤 1마리)
    List<MonsterData> eliteMonsters = new List<MonsterData>();

    [Header("박스 스폰")]
    // 박스가 스폰될 확률 (0~1)
    public float boxChance = 0.03f;

    [Header("엘리트 스폰")]
    // 엘리트 1마리가 스폰되는 주기 (초). 기본 150초 = 2분 30초마다 1마리
    public float eliteIntervalSec = 150f;
    // 엘리트 스폰 타이머
    float eliteTimer;

    // 레벨 구간당 소요 시간 (일반 몬스터 기준)
    public float levelTime;
    // 스폰 타이머
    float timer;
    // 현재 몬스터 레벨 인덱스
    int level;
    // 몬스터 목록 초기화 완료 여부
    bool initialized;

    #endregion

    #region 초기화

    // 스폰 포인트만 미리 설정 (몬스터 목록은 Game_Mgr.currentChapter가 확정된 뒤 첫 Update에서 초기화)
    private void Awake()
    {
        spawnPoint = GetComponentsInChildren<Transform>();
    }

    // 현재 챕터에 체크된 몬스터 목록으로 스폰 데이터 구성 (비어있으면 전체 몬스터로 대체), Normal/Elite로 분리
    void InitMonsterList()
    {
        ChapterData chapter = Game_Mgr.inst != null ? Game_Mgr.inst.currentChapter : null;

        if (chapter != null && chapter.allowedMonsters != null && chapter.allowedMonsters.Count > 0)
        {
            foreach (var d in chapter.allowedMonsters)
                if (d != null && d.myRank != MonsterRank.Box && d.myRank != MonsterRank.Boss) monsterDatas.Add(d);
        }
        else
        {
            Debug.LogWarning("[Spanwer] 챕터에 체크된 몬스터가 없어 전체 몬스터 목록(Normal+Elite)으로 대체합니다.");
            MonsterData[] loadedData = Resources.LoadAll<MonsterData>("Data/Monsters");
            foreach (var d in loadedData)
                if (d.myRank != MonsterRank.Box && d.myRank != MonsterRank.Boss) monsterDatas.Add(d);
        }

        monsterDatas.Sort((a, b) => string.Compare(a.enemyID, b.enemyID, System.StringComparison.Ordinal));

        foreach (var d in monsterDatas)
        {
            if (d.myRank == MonsterRank.Elite) eliteMonsters.Add(d);
            else normalMonsters.Add(d);
        }

        // 레벨 구간 시간 계산 (전체 시간 / 일반 몬스터 종류 수)
        if (normalMonsters.Count > 0)
            levelTime = Game_Mgr.inst.maxGameTime / normalMonsters.Count;
    }

    #endregion

    #region 스폰 처리

    // 타이머가 0.5초를 넘을 때마다 일반 스폰, 별도 주기로 엘리트 1마리 스폰
    void Update()
    {
        if (!initialized)
        {
            initialized = true;
            InitMonsterList();
        }

        if (!Game_Mgr.inst.isLive) return;

        if (normalMonsters.Count > 0 && levelTime > 0)
        {
            timer += Time.deltaTime;

            level = Mathf.Min(
                Mathf.FloorToInt(Game_Mgr.inst.gameTime / levelTime),
                normalMonsters.Count - 1
            );

            if (timer > 0.5f)
            {
                timer = 0;
                SpawnNormal();
            }
        }

        if (eliteMonsters.Count > 0)
        {
            eliteTimer += Time.deltaTime;
            if (eliteTimer >= eliteIntervalSec)
            {
                eliteTimer = 0;
                SpawnElite();
            }
        }
    }

    // 랜덤 확률로 박스 또는 현재 레벨의 일반 몬스터를 스폰
    void SpawnNormal()
    {
        // 박스 랜덤 스폰 (boxChance 확률, pool 인덱스 1)
        if (Game_Mgr.inst.pool.prefFabs.Length > 3 && Random.value < boxChance)
        {
            GameObject box = Game_Mgr.inst.pool.Get(3);
            box.transform.position = spawnPoint[Random.Range(1, spawnPoint.Length)].position;
            return;
        }

        SpawnMonster(normalMonsters[level]);
    }

    // 엘리트 목록에서 무작위로 1마리를 뽑아 스폰
    void SpawnElite()
    {
        var data = eliteMonsters[Random.Range(0, eliteMonsters.Count)];
        SpawnMonster(data);
    }

    // 지정된 몬스터 데이터로 스폰 포인트에 적을 생성
    void SpawnMonster(MonsterData data)
    {
        GameObject enemy = data.enemyPrefab != null
            ? Game_Mgr.inst.pool.GetByPrefab(data.enemyPrefab)
            : Game_Mgr.inst.pool.Get(0);
        enemy.transform.position = spawnPoint[Random.Range(1, spawnPoint.Length)].position;
        if (enemy.TryGetComponent<Enemy_Ctrl>(out Enemy_Ctrl controller))
            controller.Init(data);
    }

    #endregion
}
