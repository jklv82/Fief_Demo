using System.Collections.Generic;
using UnityEngine;

// 경험치 젬 데이터를 로드하고, 몬스터 처치 시 젬 스폰을 담당하는 매니저
public class Exp_Mgr : MonoBehaviour
{
    #region 필드

    // 싱글톤 인스턴스
    public static Exp_Mgr inst;

    [Header("Central Database")]
    // Resources에서 로드된 모든 경험치 젬 데이터 목록
    private List<ExpGemData> gemDatas = new List<ExpGemData>();

    #endregion

    #region 초기화

    // 싱글톤 설정 및 Resources 폴더에서 경험치 젬 데이터 로드
    void Awake()
    {
        inst = this;
        // [확인] Resources/Data/ExpGems 폴더에 젬데이터가 있는지 꼭 확인하세요!
        ExpGemData[] loadedData = Resources.LoadAll<ExpGemData>("Data/ExpGems");
        gemDatas.AddRange(loadedData);
    }

    #endregion

    #region 젬 스폰

    // 몬스터 등급에 따라 드롭 확률을 기반으로 경험치 젬을 스폰
    public void SpawnExpGem(Vector3 position, MonsterRank monsterRank)
    {
        bool multiDrop = monsterRank == MonsterRank.Elite || monsterRank == MonsterRank.Boss;

        if (multiDrop)
        {
            // 보스/엘리트: 조건 맞는 젬 모두 스폰
            foreach (var gem in gemDatas)
            {
                int index = gem.dropRates.FindIndex(x => x.rank == monsterRank);
                if (index == -1) continue;
                if (Random.Range(0, 100f) > gem.dropRates[index].chance) continue;
                if (gem.gemPrefab == null) { Debug.LogError($"{gem.gemID} gemPrefab 없음"); continue; }

                Vector2 offset = Random.insideUnitCircle * 1.2f;
                Vector3 spawnPos = position + new Vector3(offset.x, offset.y, 0f);
                GameObject go = Instantiate(gem.gemPrefab, spawnPos, Quaternion.identity);
                if (go.TryGetComponent<ExpGem>(out ExpGem expGem)) expGem.Init(gem);
            }
        }
        else
        {
            // 일반 몬스터: 조건 맞는 젬 중 1개만 랜덤 선택
            var candidates = new System.Collections.Generic.List<ExpGemData>();
            foreach (var gem in gemDatas)
            {
                int index = gem.dropRates.FindIndex(x => x.rank == monsterRank);
                if (index == -1) continue;
                if (Random.Range(0, 100f) <= gem.dropRates[index].chance)
                    candidates.Add(gem);
            }
            if (candidates.Count == 0) return;

            var chosen = candidates[Random.Range(0, candidates.Count)];
            if (chosen.gemPrefab == null) { Debug.LogError($"{chosen.gemID} gemPrefab 없음"); return; }

            GameObject go = Instantiate(chosen.gemPrefab, position, Quaternion.identity);
            if (go.TryGetComponent<ExpGem>(out ExpGem expGem)) expGem.Init(chosen);
        }
    }

    #endregion
}
