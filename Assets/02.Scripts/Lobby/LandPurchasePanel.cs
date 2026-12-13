using System;
using UnityEngine;
using UnityEngine.UI;

// 영지 구역 구매 확인 패널: 구역 정보 표시, 골드 소모 구매 처리
public class LandPurchasePanel : MonoBehaviour
{
    #region 필드

    [Header("UI")]
    // 구역 이름 텍스트
    public Text zoneName;
    // 가격 텍스트
    public Text priceText;
    // 보유 골드 텍스트
    public Text goldText;
    // 안내 메시지 텍스트
    public Text noticeText;
    // 영주 레벨 요구사항 텍스트 (없으면 무시)
    public Text levelText;
    // 구매 확인 버튼
    public Button buyButton;
    // 취소 버튼
    public Button cancelButton;

    // 구매 완료 시 호출할 콜백
    Action<LandZone_Mgr.ZoneData> onBuy;
    // 현재 표시 중인 구역 데이터
    LandZone_Mgr.ZoneData currentZone;

    #endregion

    #region 초기화

    // 버튼 이벤트 등록 및 패널 비활성화
    void Awake()
    {
        buyButton.onClick.AddListener(OnBuyClicked);
        cancelButton.onClick.AddListener(Hide);
        gameObject.SetActive(false);
    }

    #endregion

    #region 패널 표시/숨기기

    // 구역 데이터와 현재 필요 레벨로 패널 UI를 초기화하고 활성화
    public void Show(LandZone_Mgr.ZoneData zone, int requiredLevel, Action<LandZone_Mgr.ZoneData> buyCallback)
    {
        currentZone = zone;
        onBuy = buyCallback;

        int gold      = Save_Mgr.Inst != null ? Save_Mgr.Inst.Gold      : 0;
        int lordLevel = Save_Mgr.Inst != null ? Save_Mgr.Inst.LordLevel : 1;

        zoneName.text   = zone.zoneName;
        priceText.text  = $"비용: {zone.costGold} Gold";
        goldText.text   = $"보유 Gold: {gold}";
        noticeText.text = "";

        if (levelText != null)
            levelText.text = $"필요 영주 레벨: {requiredLevel}  (현재 Lv.{lordLevel})";

        buyButton.interactable = gold >= zone.costGold;

        gameObject.SetActive(true);
    }

    // 골드 부족 상태를 표시하고 구매 버튼 비활성화
    public void ShowNotEnoughGold()
    {
        noticeText.text = "Gold가 부족합니다!";
        int gold = Save_Mgr.Inst != null ? Save_Mgr.Inst.Gold : 0;
        goldText.text = $"보유 Gold: {gold}";
        buyButton.interactable = false;
    }

    // 패널 비활성화
    public void Hide() => gameObject.SetActive(false);

    #endregion

    #region 구매 처리

    // 구매 버튼 클릭 시 콜백 호출
    void OnBuyClicked() => onBuy?.Invoke(currentZone);

    #endregion
}
