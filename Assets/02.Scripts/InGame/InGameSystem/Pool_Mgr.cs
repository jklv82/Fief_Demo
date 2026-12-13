using System.Collections.Generic;
using UnityEngine;

// 오브젝트 풀링을 통해 프리팹 인스턴스를 재사용 관리하는 매니저
public class Pool_Mgr : MonoBehaviour
{
    #region 필드

    // 싱글톤 인스턴스
    public static Pool_Mgr inst;
    // 풀링할 프리팹 배열
    public GameObject[] prefFabs;
    // 인덱스별 비활성화 오브젝트 목록 (풀 리스트)
    List<GameObject>[] pools;

    #endregion

    #region 초기화

    // 싱글톤 설정 및 프리팹 수만큼 풀 리스트 생성
    private void Awake()
    {
        inst = this;
        pools = new List<GameObject>[prefFabs.Length];

        for (int i = 0; i < pools.Length; i++)
        {
            pools[i] = new List<GameObject>();
        }
    }

    void Start()
    {

    }

    void Update()
    {

    }

    #endregion

    // 프리팹별 동적 풀 (MonsterData.enemyPrefab 기반 스폰용)
    Dictionary<GameObject, List<GameObject>> prefabPools = new Dictionary<GameObject, List<GameObject>>();

    #region 풀 제어

    // 프리팹 참조로 비활성화 오브젝트를 반환, 없으면 새로 생성
    public GameObject GetByPrefab(GameObject prefab)
    {
        if (!prefabPools.ContainsKey(prefab))
            prefabPools[prefab] = new List<GameObject>();

        var pool = prefabPools[prefab];
        foreach (var item in pool)
        {
            if (!item.activeSelf) { item.SetActive(true); return item; }
        }
        var newObj = Instantiate(prefab, transform);
        newObj.SetActive(true);
        pool.Add(newObj);
        return newObj;
    }

    // 인덱스에 해당하는 비활성화 오브젝트를 반환, 없으면 새로 생성
    public GameObject Get(int index)
    {
        GameObject select = null;

        // 풀에서 비활성화된 게임오브젝트 탐색
        foreach (GameObject item in pools[index])
        {
            if (!item.activeSelf)
            {
                // 찾으면 select 변수에 할당
                select = item;
                select.SetActive(true);
                break;
            }
        }
        // 비활성화 오브젝트가 없으면 새로 생성
        if (!select)
        {
            select = Instantiate(prefFabs[index], transform);
            select.SetActive(true);

            pools[index].Add(select);
        }

        return select;
    }

    #endregion
}
