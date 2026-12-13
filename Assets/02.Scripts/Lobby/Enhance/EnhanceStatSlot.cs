using UnityEngine;
using UnityEngine.UI;

// 강화 패널의 개별 스탯 슬롯 UI: 이름·레벨·보너스·비용을 표시하고 강화 버튼 이벤트를 관리
public class EnhanceStatSlot : MonoBehaviour
{
    #region 필드

    [Header("UI")]
    // 스탯 이름 텍스트
    public Text statNameText;
    // 현재 레벨 텍스트
    public Text levelText;
    // 현재/다음 보너스 텍스트
    public Text bonusText;
    // 강화 비용 텍스트
    public Text costText;
    // 강화 버튼
    public Button upgradeBtn;
    // 강화 버튼 내 텍스트
    public Text upgradeBtnText;

    // 강화 버튼 클릭 시 호출할 액션
    System.Action onUpgrade;

    #endregion

    #region 슬롯 설정

    // 스탯 정보와 강화 액션으로 슬롯 UI를 초기화
    public void Setup(
        string statName,
        int currentLevel,
        string currentBonus,
        string nextBonus,
        int goldCost,
        int ironCost,
        System.Action upgradeAction)
    {
        onUpgrade = upgradeAction;

        statNameText.text = statName;
        levelText.text    = $"LV {currentLevel} / {Save_Mgr.MAX_ENHANCE_LEVEL}";

        if (currentLevel >= Save_Mgr.MAX_ENHANCE_LEVEL)
        {
            bonusText.text      = currentBonus;
            costText.text       = "";
            upgradeBtnText.text = "MAX";
            upgradeBtn.interactable = false;
        }
        else
        {
            bonusText.text      = $"{currentBonus}  →  {nextBonus}";
            costText.text       = $"골드 {goldCost}  철 {ironCost}";
            upgradeBtnText.text = "강화";
            upgradeBtn.interactable = true;
        }

        upgradeBtn.onClick.RemoveAllListeners();
        upgradeBtn.onClick.AddListener(() => onUpgrade?.Invoke());
    }

    #endregion
}
