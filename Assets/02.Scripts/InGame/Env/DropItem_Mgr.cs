using System.Collections.Generic;
using UnityEngine;

// 몬스터 처치 시 특수 드롭 아이템(골드/회복/자석/폭탄)을 스폰하는 매니저
public class DropItem_Mgr : MonoBehaviour
{
    #region 필드

    // 싱글톤 인스턴스
    public static DropItem_Mgr inst;
    // Resources에서 로드된 특수 아이템 데이터 목록
    private List<SpecialItemData> itemDatas = new List<SpecialItemData>();

    #endregion

    #region 초기화

    // 싱글톤 설정 및 Resources 폴더에서 드롭 아이템 데이터 로드
    void Awake()
    {
        inst = this;
        itemDatas.AddRange(Resources.LoadAll<SpecialItemData>("Data/DropItem"));
    }

    #endregion

    #region 드롭 아이템 스폰 함수

    // 몬스터 위치와 등급을 기반으로 드롭 확률에 따라 특수 아이템을 스폰
    public void SpawnItem(Vector3 position, MonsterRank monsterRank)
    {
        foreach (var item in itemDatas)
        {
            int index = item.dropRates.FindIndex(x => x.rank == monsterRank);
            if (index == -1) continue;

            var rateInfo = item.dropRates[index];
            if (Random.Range(0, 100f) > rateInfo.chance) continue;

            if (item.itemPrefab == null)
            {
                Debug.LogError($"[{item.itemID}] Prefabs/Items에 없습니다!");
                continue;
            }

            Vector2 offset = Random.insideUnitCircle * 1.2f;
            Vector3 spawnPos = position + new Vector3(offset.x, offset.y, 0f);
            GameObject go = Instantiate(item.itemPrefab, spawnPos, Quaternion.identity);
            if (go.TryGetComponent<DpItem_Ctrl>(out var dpItem))
                dpItem.Init(item);
        }
    }

    #endregion
}
