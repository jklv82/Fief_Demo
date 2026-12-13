using System;
using UnityEngine;
using UnityEngine.UI;

// 건물 선택 목록의 슬롯 UI: 아이콘·이름·비용을 표시하고 클릭 시 콜백 호출
public class BuildingSlotUI : MonoBehaviour
{
    #region 필드

    // 건물 아이콘 이미지
    public Image iconImage;
    // 건물 이름 텍스트
    public Text nameText;
    // 건물 비용 텍스트
    public Text costText;
    // 슬롯 선택 버튼
    public Button button;

    #endregion

    #region 초기화

    // 건물 데이터와 선택 콜백으로 슬롯 UI를 초기화
    public void Init(BuildingData data, Action<BuildingData> onSelect)
    {
        if (iconImage != null && data.buildingPrefab != null)
        {
            SpriteRenderer sr = data.buildingPrefab.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
                iconImage.sprite = sr.sprite;
        }

        if (nameText != null)
            nameText.text = data.buildingName;

        if (costText != null)
            costText.text = $"Gold {data.costGold}";

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelect?.Invoke(data));
    }

    #endregion
}
