using UnityEngine;
using UnityEngine.UI;

// 영주 상세 정보(레벨·자원·강화·영지 현황)를 표시하는 패널
public class UserInfoPanel : MonoBehaviour
{
    #region 필드

    [Header("영주 정보")]
    // 영주 레벨 텍스트 (예: "영주 Lv.3")
    public Text lordLevelText;
    // 현재 경험치 / 필요 경험치 텍스트
    public Text lordExpText;
    // 경험치 바 Slider
    public Slider lordExpBar;

    [Header("자원")]
    // 골드 텍스트
    public Text goldText;
    // 철광석 텍스트
    public Text ironText;
    // 식량 텍스트
    public Text foodText;
    // 크리스탈 텍스트
    public Text crystalText;

    [Header("캐릭터 강화")]
    // 공격력 강화 레벨 텍스트
    public Text attackLevelText;
    // 이동속도 강화 레벨 텍스트
    public Text speedLevelText;
    // 체력 강화 레벨 텍스트
    public Text hpLevelText;

    [Header("영지 현황")]
    // 구매한 구역 수 텍스트
    public Text zoneCountText;
    // 배치한 건물 수 텍스트
    public Text buildingCountText;
    // 다음 구역 구매 필요 레벨 텍스트
    public Text nextZoneLevelText;

    [Header("참조")]
    // 닫기 버튼
    public Button closeButton;
    // LandZone 매니저 (다음 구역 필요 레벨 계산용)
    public LandZone_Mgr landZoneMgr;

    #endregion

    #region 초기화

    // 닫기 버튼 이벤트 등록 및 패널 비활성화
    void Awake()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(Close);

        gameObject.SetActive(false);
    }

    #endregion

    #region 패널 열기/닫기

    // 패널을 열고 최신 데이터로 갱신
    public void Open()
    {
        gameObject.SetActive(true);
        Refresh();
    }

    // 패널 닫기
    public void Close()
    {
        gameObject.SetActive(false);
    }

    #endregion

    #region UI 갱신

    // Save_Mgr에서 데이터를 읽어 모든 텍스트를 갱신
    public void Refresh()
    {
        var s = Save_Mgr.Inst;
        if (s == null) return;

        // 영주 레벨 & 경험치
        int expReq = s.GetLordExpRequired(s.LordLevel);
        if (lordLevelText != null)
            lordLevelText.text = $"영주 Lv.{s.LordLevel}";
        if (lordExpText != null)
            lordExpText.text = $"{s.LordExp} / {expReq} EXP";
        if (lordExpBar != null)
            lordExpBar.value = expReq > 0 ? (float)s.LordExp / expReq : 0f;

        // 자원
        if (goldText    != null) goldText.text    = $"{s.Gold:N0} G";
        if (ironText    != null) ironText.text    = $"{s.Iron:N0}";
        if (foodText    != null) foodText.text    = $"{s.Food:N0}";
        if (crystalText != null) crystalText.text = $"{s.Crystal:N0}";

        // 강화 레벨
        if (attackLevelText != null) attackLevelText.text = $"Lv.{s.AttackLevel}";
        if (speedLevelText  != null) speedLevelText.text  = $"Lv.{s.SpeedLevel}";
        if (hpLevelText     != null) hpLevelText.text     = $"Lv.{s.HpLevel}";

        // 영지 현황
        int totalZones    = landZoneMgr != null ? landZoneMgr.zones.Length : 8;
        int boughtZones   = landZoneMgr != null
            ? System.Array.FindAll(landZoneMgr.zones, z => landZoneMgr.IsUnlocked(z.id)).Length
            : 0;
        int buildings     = s.PlacedBuildings != null ? s.PlacedBuildings.Count : 0;
        int nextReqLevel  = landZoneMgr != null ? landZoneMgr.GetCurrentRequiredLevel() : 0;

        if (zoneCountText    != null) zoneCountText.text    = $"{boughtZones} / {totalZones}";
        if (buildingCountText!= null) buildingCountText.text= $"{buildings} 채";
        if (nextZoneLevelText!= null) nextZoneLevelText.text= $"Lv.{nextReqLevel} 필요";
    }

    #endregion
}
