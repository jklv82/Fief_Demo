using UnityEngine;

// 배치된 건물의 생산 타이머, 수확, 업그레이드, 정보 패널 열기를 처리하는 컨트롤러
public class Building_Ctrl : MonoBehaviour
{
    #region 필드

    // 이 건물의 ScriptableObject 데이터
    public BuildingData data;
    // 이 건물이 배치된 타일맵 셀 좌표
    public Vector3Int cellPos;
    // 좌우 반전 여부
    public bool flipX;

    // 현재 레벨 프로퍼티 (외부에서 읽기만 가능)
    public int Level { get; private set; }

    // 생산 타이머 (경과 시간)
    float produceTimer;
    // 대기 중인 수확 가능 자원량
    public int pendingAmount;

    // 로비 UI 참조
    LobbyUI lobbyUI;
    // 건물 정보 패널 참조
    BuildingInfoPanel infoPanel;

    // 현재 레벨 기준 최대 보관 용량
    public int  MaxPendingCapacity => (Level + 1) * 100;
    // 수확 가능 여부
    public bool CanHarvest => pendingAmount > 0 && data != null && data.buildingType == BuildingType.Production;
    // 다음 생산까지 남은 시간 (초)
    public float RemainingSeconds => Mathf.Max(0f, (data != null ? data.produceTime : 0f) - produceTimer);
    // 업그레이드 가능 여부
    public bool CanLevelUp => data != null && Level < data.maxLevel - 1;

    // 현재 레벨의 실제 생산량 계산
    public int GetActualProduceAmount() => data != null ? data.produceAmount + Level * data.upgradeAmountBonus : 0;
    // 현재 레벨의 업그레이드 비용 계산
    public int GetUpgradeCostGold()     => data != null ? data.upgradeCostGold * (Level + 1) : 0;

    #endregion

    #region 현재 자원 조회

    // 이 건물이 생산하는 자원의 현재 보유량을 Save_Mgr에서 반환
    public int GetCurrentResource()
    {
        if (Save_Mgr.Inst == null || data == null) return 0;
        switch (data.produceResourceId)
        {
            case "Rs_01": return Save_Mgr.Inst.Iron;
            case "Rs_02": return Save_Mgr.Inst.Food;
            case "Rs_03": return Save_Mgr.Inst.Crystal;
            default:      return 0;
        }
    }

    #endregion

    #region 초기화

    // 건물 데이터, 셀 위치, UI 참조, 레벨, 반전 여부를 초기화하고 시각 요소 적용
    public void Init(BuildingData newData, Vector3Int newCellPos, LobbyUI ui, BuildingInfoPanel panel, int savedLevel = 0, bool savedFlipX = false)
    {
        data       = newData;
        cellPos    = newCellPos;
        lobbyUI    = ui;
        infoPanel  = panel;
        Level      = savedLevel;
        flipX      = savedFlipX;

        produceTimer  = 0f;
        pendingAmount = 0;

        name = $"Building_{data.id}";
        ApplySortingOrder();
        EnsureCollider();
        ApplyFlip();
    }

    #endregion

    #region 생산 타이머

    // 생산 타입 건물에 한해 타이머를 증가시키고 생산 주기마다 자원을 추가
    private void Update()
    {
        if (data == null || data.buildingType != BuildingType.Production) return;
        if (pendingAmount >= MaxPendingCapacity) return;

        produceTimer += Time.deltaTime;
        if (produceTimer >= data.produceTime)
        {
            pendingAmount = Mathf.Min(pendingAmount + GetActualProduceAmount(), MaxPendingCapacity);
            produceTimer = 0f;
        }
    }

    #endregion

    #region 정보 패널

    // 이 건물의 정보 패널을 열기
    public void OpenInfoPanel()
    {
        infoPanel?.Open(this);
    }

    #endregion

    #region 수확

    // 보관된 자원을 창고 여유분만큼 Save_Mgr에 추가하고 pendingAmount 차감
    public void TryHarvest(System.Action onDone = null)
    {
        if (data == null || data.buildingType != BuildingType.Production) return;

        if (pendingAmount <= 0)
        {
            onDone?.Invoke();
            return;
        }

        int warehouseCur = GetCurrentResource();
        int warehouseCap = Save_Mgr.GetMaxResource(data.produceResourceId);
        if (warehouseCur >= warehouseCap)
        {
            onDone?.Invoke();
            return;
        }

        int amount = Mathf.Min(pendingAmount, warehouseCap - warehouseCur);
        Save_Mgr.Inst.AddResource(data.produceResourceId, amount, () =>
        {
            pendingAmount -= amount;
            lobbyUI?.Refresh();
            onDone?.Invoke();
        });
    }

    #endregion

    #region 업그레이드

    // 골드를 소모하여 레벨을 올리고 Save_Mgr에 저장
    public void TryUpgrade(System.Action<bool> onDone = null)
    {
        if (!CanLevelUp)
        {
            onDone?.Invoke(false);
            return;
        }

        int cost = GetUpgradeCostGold();
        if (!Save_Mgr.Inst.TryUseGold(cost))
        {
            onDone?.Invoke(false);
            return;
        }

        Level++;
        Save_Mgr.Inst.UpdateBuildingLevel(cellPos, Level, () =>
        {
            lobbyUI?.Refresh();
            onDone?.Invoke(true);
        });
    }

    #endregion

    #region 시각 처리

    // 아이소메트릭 카메라용 SortingOrder를 X+Z 합산으로 계산하여 적용
    void ApplySortingOrder()
    {
        // SpriteRenderer가 자식에 있으므로 GetComponentInChildren 사용
        // 45° 아이소메트릭 카메라: X+Z 합산으로 정렬 (X쪽/Z쪽 모두 카메라 거리에 영향)
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
            sr.sortingOrder = Mathf.RoundToInt(-(transform.position.x + transform.position.z) * 100);
    }

    // Collider가 없으면 SpriteRenderer 크기 기반으로 BoxCollider를 생성하여 추가
    void EnsureCollider()
    {
        if (GetComponent<Collider>() != null) return;

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        var col = gameObject.AddComponent<BoxCollider>();
        if (sr != null && sr.sprite != null)
        {
            Vector3 s = sr.sprite.bounds.size;
            float sx = sr.transform.localScale.x;
            float sy = sr.transform.localScale.y;
            col.size   = new Vector3(s.x * sx, s.y * sy, 0.5f);
            col.center = new Vector3(0, s.y * sy * 0.5f, 0);
        }
        else
        {
            col.size = new Vector3(2f, 2f, 0.5f);
        }
    }

    // 저장된 flipX 값을 SpriteRenderer에 반영
    void ApplyFlip()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.flipX = flipX;
    }

    #endregion
}
