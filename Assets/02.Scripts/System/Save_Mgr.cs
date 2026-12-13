using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;
using UnityEngine;

// PlayFab 클라우드에 유저 데이터를 저장·로드하는 싱글톤 매니저
public class Save_Mgr : G_Singleton<Save_Mgr>
{
    #region 필드 — 자원 및 강화 데이터

    // 보유 골드
    public int Gold { get; private set; }
    // 보유 철광석
    public int Iron { get; private set; }
    // 보유 식량
    public int Food { get; private set; }
    // 보유 크리스탈
    public int Crystal { get; private set; }
    // 배치된 건물 목록
    public List<BuildingRecord> PlacedBuildings { get; private set; } = new List<BuildingRecord>();

    // 공격 강화 레벨
    public int AttackLevel { get; private set; }
    // 이동속도 강화 레벨
    public int SpeedLevel  { get; private set; }
    // 체력 강화 레벨
    public int HpLevel     { get; private set; }

    // 강화 최대 레벨 상수
    public const int MAX_ENHANCE_LEVEL = 10;

    // 선택된 캐릭터 ID
    public int SelectedCharacterId { get; set; }
    // 선택된 챕터 인덱스
    public int SelectedChapter    { get; set; }
    // 해금된 챕터 인덱스 (최대 도달 챕터)
    public int UnlockedChapter    { get; set; }

    // 챕터별 획득 별 수 딕셔너리
    readonly Dictionary<int, int> chapterStars = new Dictionary<int, int>();
    // 해금된 영지 구역 ID 집합
    readonly HashSet<int> unlockedZones = new HashSet<int>();

    // 영주 레벨
    public int LordLevel { get; private set; } = 1;
    // 영주 현재 경험치
    public int LordExp   { get; private set; } = 0;

    #endregion

    #region 챕터 별 / 구역 해금

    // 특정 챕터의 획득 별 수를 반환
    public int GetChapterStars(int chapterIndex)
        => chapterStars.TryGetValue(chapterIndex, out int s) ? s : 0;

    // 챕터 별 수를 갱신 (기존보다 높을 때만 저장)
    public void SetChapterStars(int chapterIndex, int stars)
    {
        if (stars > GetChapterStars(chapterIndex))
            chapterStars[chapterIndex] = stars;
    }

    // 특정 구역이 해금되었는지 여부 반환
    public bool IsZoneUnlocked(int id) => unlockedZones.Contains(id);
    // 특정 구역을 해금 목록에 추가
    public void UnlockZone(int id)     => unlockedZones.Add(id);

    #endregion

    #region 영주 레벨

    // 레벨 N에서 N+1로 올라가는 데 필요한 경험치 (100 * N)
    public int GetLordExpRequired(int level) => 100 * level;

    // 경험치를 추가하고 레벨업 조건 충족 시 자동 레벨업 후 저장
    public void AddLordExp(int amount, System.Action onSaved = null)
    {
        LordExp += amount;
        bool leveledUp = false;
        while (LordExp >= GetLordExpRequired(LordLevel))
        {
            LordExp    -= GetLordExpRequired(LordLevel);
            LordLevel++;
            leveledUp = true;
        }
        if (leveledUp)
            Debug.Log($"[Save_Mgr] 영주 레벨 UP! Lv.{LordLevel}");
        SaveUserData(onSaved);
    }

    #endregion

    #region 필드 — PlayFab 키 및 자원 상한

    // PlayerPrefs/PlayFab 저장 키 상수들
    const string GOLD_KEY        = "gold";
    const string IRON_KEY        = "iron";
    const string FOOD_KEY        = "food";
    const string CRYSTAL_KEY     = "crystal";
    const string BUILDINGS_KEY   = "buildings";
    const string ATK_LV_KEY      = "atk_lv";
    const string SPD_LV_KEY      = "spd_lv";
    const string HP_LV_KEY       = "hp_lv";
    const string SEL_CHAR_KEY    = "sel_char_id";
    const string SEL_CHAPTER_KEY = "sel_chapter";
    const string UNL_CHAPTER_KEY = "unl_chapter";
    const string CHAP_STARS_KEY  = "chap_stars";
    const string LAND_ZONES_KEY  = "land_zones";
    const string LORD_LV_KEY     = "lord_lv";
    const string LORD_EXP_KEY    = "lord_exp";

    // 기본 자원 최대 보관량
    public const int MAX_RESOURCE = 5000;
    // 식량 최대 보관량
    public const int MAX_FOOD     = 5000;

    // 신규 계정 기본 지급 골드/식량 (최초 로드 시 1회만 지급)
    public const int STARTER_GOLD = 300;
    public const int STARTER_FOOD = 20;

    // 자원 ID에 따른 최대 보관량 반환
    public static int GetMaxResource(string resourceId)
    {
        if (resourceId == "Rs_02") return MAX_FOOD;
        return MAX_RESOURCE;
    }

    #endregion

    #region 내부 직렬화 클래스

    // 건물 배치 기록 데이터 클래스
    [System.Serializable]
    public class BuildingRecord
    {
        // 건물 ID
        public string id;
        // 타일맵 X 좌표
        public int x;
        // 타일맵 Y 좌표
        public int y;
        // 건물 레벨
        public int level;
        // 좌우 반전 여부
        public bool flipX;

    }

    // 건물 기록 목록 직렬화 래퍼
    [System.Serializable]
    class BuildingRecordList { public List<BuildingRecord> items = new(); }

    // 정수 목록 직렬화 래퍼
    [System.Serializable]
    class IntList { public List<int> items = new(); }

    // 챕터별 별 수 단일 항목
    [System.Serializable]
    class ChapterStarEntry { public int chapter; public int stars; }

    // 챕터 별 수 목록 직렬화 래퍼
    [System.Serializable]
    class ChapterStarList { public List<ChapterStarEntry> items = new(); }

    #endregion

    #region 강화 비용 계산

    // 현재 레벨 기준 강화 골드 비용 계산
    public int GetEnhanceCostGold(int currentLevel) => 100 * (currentLevel + 1);
    // 현재 레벨 기준 강화 철광석 비용 계산
    public int GetEnhanceCostIron(int currentLevel) => 30  * (currentLevel + 1);

    #endregion

    #region 강화 시도

    // 공격력 강화를 시도하고 성공 여부를 반환
    public bool TryUpgradeAttack(System.Action onSaved = null)
    {
        if (!CanUpgrade(AttackLevel)) return false;
        SpendForUpgrade(AttackLevel);
        AttackLevel++;
        SaveUserData(onSaved);
        return true;
    }

    // 이동속도 강화를 시도하고 성공 여부를 반환
    public bool TryUpgradeSpeed(System.Action onSaved = null)
    {
        if (!CanUpgrade(SpeedLevel)) return false;
        SpendForUpgrade(SpeedLevel);
        SpeedLevel++;
        SaveUserData(onSaved);
        return true;
    }

    // 최대체력 강화를 시도하고 성공 여부를 반환
    public bool TryUpgradeHp(System.Action onSaved = null)
    {
        if (!CanUpgrade(HpLevel)) return false;
        SpendForUpgrade(HpLevel);
        HpLevel++;
        SaveUserData(onSaved);
        return true;
    }

    // 강화 가능 여부 검사 (최대 레벨 및 재료 확인)
    bool CanUpgrade(int currentLevel)
    {
        if (currentLevel >= MAX_ENHANCE_LEVEL) return false;
        return Gold >= GetEnhanceCostGold(currentLevel) &&
               Iron >= GetEnhanceCostIron(currentLevel);
    }

    // 강화 비용만큼 자원을 차감
    void SpendForUpgrade(int currentLevel)
    {
        Gold -= GetEnhanceCostGold(currentLevel);
        Iron -= GetEnhanceCostIron(currentLevel);
    }

    #endregion

    #region 저장/로드

    // PlayFab에서 유저 데이터를 불러와 로컬 필드에 반영
    public void LoadUserData(System.Action onLoaded = null)
    {
        if (!PlayFab.PlayFabClientAPI.IsClientLoggedIn())
        {
            Debug.LogWarning("[Save_Mgr] PlayFab 미로그인 상태. 로컬 데이터 유지.");
            onLoaded?.Invoke();
            return;
        }

        PlayFabClientAPI.GetUserData(new GetUserDataRequest(),
            result =>
            {
                // 저장된 골드 키가 아예 없으면 한 번도 SaveUserData가 호출된 적 없는 신규 계정
                bool isNewAccount = result.Data == null || !result.Data.ContainsKey(GOLD_KEY);

                Gold    = ParseInt(result, GOLD_KEY);
                Iron    = ParseInt(result, IRON_KEY);
                Food    = ParseInt(result, FOOD_KEY);
                Crystal = ParseInt(result, CRYSTAL_KEY);

                AttackLevel = ParseInt(result, ATK_LV_KEY);
                SpeedLevel  = ParseInt(result, SPD_LV_KEY);
                HpLevel     = ParseInt(result, HP_LV_KEY);

                if (result.Data != null && result.Data.ContainsKey(BUILDINGS_KEY))
                {
                    var wrapper = JsonUtility.FromJson<BuildingRecordList>(result.Data[BUILDINGS_KEY].Value);
                    PlacedBuildings = wrapper?.items ?? new List<BuildingRecord>();
                }
                else PlacedBuildings = new List<BuildingRecord>();

                SelectedCharacterId = ParseInt(result, SEL_CHAR_KEY);
                SelectedChapter     = ParseInt(result, SEL_CHAPTER_KEY);
                UnlockedChapter     = ParseInt(result, UNL_CHAPTER_KEY);

                chapterStars.Clear();
                if (result.Data != null && result.Data.ContainsKey(CHAP_STARS_KEY))
                {
                    var list = JsonUtility.FromJson<ChapterStarList>(result.Data[CHAP_STARS_KEY].Value);
                    if (list?.items != null)
                        foreach (var e in list.items) chapterStars[e.chapter] = e.stars;
                }

                unlockedZones.Clear();
                if (result.Data != null && result.Data.ContainsKey(LAND_ZONES_KEY))
                {
                    var list = JsonUtility.FromJson<IntList>(result.Data[LAND_ZONES_KEY].Value);
                    if (list?.items != null)
                        foreach (var id in list.items) unlockedZones.Add(id);
                }

                LordLevel = Mathf.Max(1, ParseInt(result, LORD_LV_KEY));
                LordExp   = ParseInt(result, LORD_EXP_KEY);

                Debug.Log($"[Save_Mgr] 로드 완료: Gold={Gold} Buildings={PlacedBuildings.Count} Zones={unlockedZones.Count} LordLv={LordLevel}");

                if (isNewAccount)
                {
                    Gold = STARTER_GOLD;
                    Food = STARTER_FOOD;
                    Debug.Log($"[Save_Mgr] 신규 계정 기본 자원 지급: Gold={Gold} Food={Food}");
                    SaveUserData();
                }

                onLoaded?.Invoke();
            },
            error =>
            {
                Debug.LogError("[Save_Mgr] 유저 데이터 로드 실패: " + error.ErrorMessage);
                onLoaded?.Invoke();
            });
    }

    // PlayFab 결과에서 특정 키의 정수값을 파싱하여 반환
    int ParseInt(GetUserDataResult result, string key)
    {
        if (result.Data != null && result.Data.ContainsKey(key) &&
            int.TryParse(result.Data[key].Value, out int val))
            return val;
        return 0;
    }

    // 현재 로컬 데이터를 PlayFab에 저장
    public void SaveUserData(System.Action onSaved = null)
    {
        if (!PlayFab.PlayFabClientAPI.IsClientLoggedIn())
        {
            Debug.LogWarning("[Save_Mgr] PlayFab 미로그인 상태. 저장 생략.");
            onSaved?.Invoke();
            return;
        }

        var chapStarList = new ChapterStarList();
        foreach (var kv in chapterStars)
            chapStarList.items.Add(new ChapterStarEntry { chapter = kv.Key, stars = kv.Value });

        var zoneList = new IntList { items = new List<int>(unlockedZones) };

        // 💡 1차 데이터 그룹 (최대 10개 제한에 맞춤)
        var dataPart1 = new Dictionary<string, string>
        {
            { GOLD_KEY,        Gold.ToString()    },
            { IRON_KEY,        Iron.ToString()    },
            { FOOD_KEY,        Food.ToString()    },
            { CRYSTAL_KEY,     Crystal.ToString() },
            { ATK_LV_KEY,      AttackLevel.ToString() },
            { SPD_LV_KEY,      SpeedLevel.ToString()  },
            { HP_LV_KEY,       HpLevel.ToString()     },
            { LORD_LV_KEY,     LordLevel.ToString()   },
            { LORD_EXP_KEY,    LordExp.ToString()     }
        };

        // 💡 2차 데이터 그룹
        var dataPart2 = new Dictionary<string, string>
        {
            { BUILDINGS_KEY,   JsonUtility.ToJson(new BuildingRecordList { items = PlacedBuildings }) },
            { SEL_CHAR_KEY,    SelectedCharacterId.ToString() },
            { SEL_CHAPTER_KEY, SelectedChapter.ToString()    },
            { UNL_CHAPTER_KEY, UnlockedChapter.ToString()    },
            { CHAP_STARS_KEY,  JsonUtility.ToJson(chapStarList) },
            { LAND_ZONES_KEY,  JsonUtility.ToJson(zoneList)     }
        };

        // 1. 첫 번째 데이터 그룹 전송
        PlayFabClientAPI.UpdateUserData(new UpdateUserDataRequest { Data = dataPart1 },
            result1 =>
            {
                // 2. 첫 번째 전송 성공 시, 두 번째 데이터 그룹 전송
                PlayFabClientAPI.UpdateUserData(new UpdateUserDataRequest { Data = dataPart2 },
                    result2 =>
                    {
                        Debug.Log("[Save_Mgr] 유저 데이터 저장 완료 (1/2, 2/2 모두 성공)");
                        onSaved?.Invoke();
                    },
                    error2 =>
                    {
                        Debug.LogError("[Save_Mgr] 유저 데이터 2차 저장 실패: " + error2.ErrorMessage);
                    });
            },
            error1 =>
            {
                Debug.LogError("[Save_Mgr] 유저 데이터 1차 저장 실패: " + error1.ErrorMessage);
            });
    }

    #endregion

    #region 건물 관리

    // 새로운 건물 배치 기록을 목록에 추가
    public void RegisterBuilding(string id, Vector3Int cell, int level = 0, bool flipX = false)
    {
        PlacedBuildings.Add(new BuildingRecord { id = id, x = cell.x, y = cell.y, level = level, flipX = flipX });
    }

    // 지정된 셀 위치의 건물 기록을 제거
    public void RemoveBuilding(Vector3Int cell)
    {
        PlacedBuildings.RemoveAll(r => r.x == cell.x && r.y == cell.y);
    }

    #endregion

    #region 자원 관리

    // 골드를 소비 (부족 시 false 반환)
    public bool TryUseGold(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        return true;
    }

    // 식량을 소비 (부족 시 false 반환)
    public bool TryUseFood(int amount)
    {
        if (Food < amount) return false;
        Food -= amount;
        return true;
    }

#if UNITY_EDITOR
    // [에디터 전용] 골드 즉시 추가 (디버그용)
    public void DebugAddGold(int amount) { Gold += amount; }
    // [에디터 전용] 철광석 즉시 추가 (디버그용)
    public void DebugAddIron(int amount) { Iron += amount; }
    // [에디터 전용] 식량 즉시 추가 (디버그용)
    public void DebugAddFood(int amount) { Food += amount; }
#endif

    // 골드를 추가하고 클라우드에 저장
    public void AddGold(int amount, System.Action onSaved = null)
    {
        Gold += amount;
        SaveUserData(onSaved);
    }

    // 철광석을 추가하고 클라우드에 저장
    public void AddIron(int amount, System.Action onSaved = null)
    {
        Iron += amount;
        SaveUserData(onSaved);
    }

    // 식량을 추가하고 클라우드에 저장
    public void AddFood(int amount, System.Action onSaved = null)
    {
        Food += amount;
        SaveUserData(onSaved);
    }

    // 크리스탈을 추가하고 클라우드에 저장
    public void AddCrystal(int amount, System.Action onSaved = null)
    {
        Crystal += amount;
        SaveUserData(onSaved);
    }

    // 특정 셀 위치 건물의 레벨을 갱신하고 클라우드에 저장
    public void UpdateBuildingLevel(Vector3Int cellPos, int newLevel, System.Action onSaved = null)
    {
        var record = PlacedBuildings.Find(r => r.x == cellPos.x && r.y == cellPos.y);
        if (record != null)
            record.level = newLevel;
        SaveUserData(onSaved);
    }

    // 자원 ID에 따라 해당 자원을 상한선 이내로 추가하고 클라우드에 저장
    public void AddResource(string resourceId, int amount, System.Action onSaved = null)
    {
        int cap = GetMaxResource(resourceId);
        switch (resourceId)
        {
            case "Rs_01": Iron    = Mathf.Min(Iron    + amount, cap); break;
            case "Rs_02": Food    = Mathf.Min(Food    + amount, cap); break;
            case "Rs_03": Crystal = Mathf.Min(Crystal + amount, cap); break;
            default:
                Debug.LogWarning($"[Save_Mgr] 알 수 없는 Resource ID: {resourceId}");
                break;
        }
        SaveUserData(onSaved);
    }

    #endregion
}
