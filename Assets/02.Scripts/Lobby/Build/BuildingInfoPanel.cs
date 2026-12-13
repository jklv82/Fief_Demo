using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 건물 정보 패널: 생산 현황, 업그레이드, 수확, 이동 기능을 제공하는 UI 컨트롤러
public class BuildingInfoPanel : MonoBehaviour
{
    #region 필드

    [Header("헤더")]
    // 건물 이름 텍스트
    public Text buildingNameText;
    // 건물 레벨 텍스트
    public Text levelText;

    [Header("생산 상태")]
    // 생산 상태 텍스트 (대기 중/가득 참 등)
    public Text statusText;
    // 자원 보유량 텍스트
    public Text resourceText;
    // 수확 버튼
    public Button harvestBtn;
    // 수확 버튼 텍스트
    public Text harvestBtnText;

    [Header("업그레이드")]
    // 업그레이드 섹션 오브젝트
    public GameObject upgradeSection;
    // 업그레이드 효과 텍스트
    public Text effectText;
    // 업그레이드 비용 텍스트
    public Text upgradeCostText;
    // 업그레이드 버튼
    public Button upgradeBtn;
    // 업그레이드 버튼 텍스트
    public Text upgradeBtnText;

    [Header("닫기")]
    // 닫기 버튼
    public Button closeBtn;

    [Header("이동")]
    // 건물 이동 버튼
    public Button moveBtn;

    // 현재 표시 중인 건물 컨트롤러
    Building_Ctrl current;
    // 이동 모드 시작을 위한 타일 배치 매니저
    TileBuilding_Mgr tileMgr;

    // 자동 갱신 코루틴 참조
    Coroutine refreshRoutine;

    #endregion

    #region 패널 열기/닫기

    // 건물 정보 패널을 열고 자동 갱신 코루틴 시작
    public void Open(Building_Ctrl building)
    {
        current = building;
        gameObject.SetActive(true);
        if (tileMgr == null) tileMgr = FindFirstObjectByType<TileBuilding_Mgr>();
        Refresh();
        if (refreshRoutine != null) StopCoroutine(refreshRoutine);
        refreshRoutine = StartCoroutine(AutoRefresh());
    }

    // 패널 닫기 및 자동 갱신 코루틴 중지
    public void Close()
    {
        if (refreshRoutine != null) StopCoroutine(refreshRoutine);
        gameObject.SetActive(false);
        current = null;
    }

    #endregion

    #region UI 갱신

    // 현재 건물 데이터를 기반으로 생산 상태와 업그레이드 정보를 갱신
    public void Refresh()
    {
        if (current == null || current.data == null) return;

        var data = current.data;

        if (buildingNameText != null) buildingNameText.text = data.buildingName;
        if (levelText != null)        levelText.text = $"LV {current.Level + 1}";

        bool isProduction = data.buildingType == BuildingType.Production;
        if (isProduction)
        {
            int pending = current.pendingAmount;
            int maxCap  = current.MaxPendingCapacity;
            bool isFull = pending >= maxCap;
            string resName = GetResourceName(data.produceResourceId);
            int sec = Mathf.CeilToInt(current.RemainingSeconds);

            if (resourceText != null)
                resourceText.text = $"{resName}: {pending} / {maxCap}";

            if (statusText != null)
                statusText.text = isFull ? "가득 채움!" : $"다음 생산: {sec}초";

            if (harvestBtn != null)     harvestBtn.interactable = pending > 0;
            if (harvestBtnText != null) harvestBtnText.text = pending > 0 ? $"획득 (+{pending}개)" : "획득하기";
        }
        else
        {
            if (statusText != null)     statusText.text = "지원 건물";
            if (resourceText != null)   resourceText.text = "";
            if (harvestBtn != null)     harvestBtn.interactable = false;
            if (harvestBtnText != null) harvestBtnText.text = "획득하기";
        }

        if (upgradeSection != null)
        {
            upgradeSection.SetActive(true);
            bool maxed = !current.CanLevelUp;
            if (maxed)
            {
                if (effectText != null)      effectText.text      = "최대 레벨 도달";
                if (upgradeCostText != null) upgradeCostText.text = "";
                if (upgradeBtnText != null)  upgradeBtnText.text  = "MAX";
                if (upgradeBtn != null)      upgradeBtn.interactable = false;
            }
            else
            {
                int curAmt  = current.GetActualProduceAmount();
                int nextAmt = curAmt + data.upgradeAmountBonus;
                int cost    = current.GetUpgradeCostGold();
                int myGold  = Save_Mgr.Inst?.Gold ?? 0;
                if (effectText != null)
                    effectText.text = $"생산량: {curAmt}  →  {nextAmt}  |저장공간: {current.MaxPendingCapacity}  →  {(current.Level + 2) * 100}";
                if (upgradeCostText != null)
                    upgradeCostText.text = $"골드 {cost}  (보유: {myGold})";
                if (upgradeBtnText != null)
                    upgradeBtnText.text = "업그레이드";
                if (upgradeBtn != null)
                    upgradeBtn.interactable = myGold >= cost;
            }
        }
    }

    #endregion

    #region 버튼 핸들러

    // 수확 버튼 클릭 시 building.TryHarvest 호출 후 UI 갱신
    public void OnHarvestClick()
    {
        if (current == null) return;
        if (harvestBtn != null) harvestBtn.interactable = false;

        current.TryHarvest(() => Refresh());
    }

    // 업그레이드 버튼 클릭 시 building.TryUpgrade 호출 후 UI 갱신
    public void OnUpgradeClick()
    {
        if (current == null) return;
        if (upgradeBtn != null) upgradeBtn.interactable = false;

        current.TryUpgrade(success =>
        {
            if (!success)
            {
                if (statusText != null) statusText.text = "골드가 부족합니다.";
            }
            Refresh();
        });
    }

    // 이동 버튼 클릭 시 패널을 닫고 타일 매니저의 이동 모드 시작
    public void OnMoveClick()
    {
        if (current == null || tileMgr == null) return;
        Building_Ctrl target = current;
        Close();
        tileMgr.StartMoveMode(target);
    }

    #endregion

    #region 자동 갱신

    // 패널이 활성 상태인 동안 1초마다 UI를 자동 갱신하는 코루틴
    IEnumerator AutoRefresh()
    {
        while (gameObject.activeInHierarchy)
        {
            yield return new WaitForSeconds(1f);
            Refresh();
        }
    }

    #endregion

    #region 유틸리티

    // 자원 ID를 한국어 자원 이름으로 변환
    string GetResourceName(string id)
    {
        switch (id)
        {
            case "Rs_01": return "철광석";
            case "Rs_02": return "식량";
            case "Rs_03": return "크리스탈";
            default:      return id;
        }
    }

    #endregion
}
