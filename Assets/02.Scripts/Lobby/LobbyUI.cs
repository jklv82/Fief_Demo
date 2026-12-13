using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 로비 UI 전체를 관리하는 컨트롤러: 자원 표시, 메뉴 팝업, 빌드 패널, 각종 패널 열기/닫기
public class LobbyUI : MonoBehaviour
{
    #region 필드

    [Header("Text")]
    // 골드 텍스트
    public Text goldText;
    // 철광석 텍스트
    public Text ironText;
    // 식량 텍스트
    public Text foodText;
    // 크리스탈 텍스트
    public Text crystalText;
    // 안내 메시지 텍스트
    public Text noticeText;
    // 영주 레벨 표시 텍스트 (없으면 무시)
    public Text lordLevelText;

    

    [Header("유저 인포")]
    //계정 EXP
    public Image lordExpImage;
    // 유저 상세 정보 패널
    public UserInfoPanel userInfoPanel;

    [Header("Enhance UI")]
    // 캐릭터 선택 패널
    public CharacterSelectPanel characterSelectPanel;
    // 게임 모드 선택 패널
    public GameModeSelectPanel gameModeSelectPanel;

    [Header("Storage UI")]
    // 창고(보관함) 패널
    public GameObject storagePanel;

    [Header("Menu Popup")]
    // 메뉴 슬라이드 Animator
    public Animator menuAnimator;
    // 공지 패널
    public GameObject noticePanel;
    // 선물 패널
    public GameObject giftPanel;
    // 설정 패널
    public GameObject settingPanel;

    [Header("Build UI")]
    // 건물 건설 패널
    public GameObject buildPanel;
    // 하단 내비게이션 바
    public GameObject bottomNav;
    // 건물 슬롯 UI가 생성될 부모 Transform
    public Transform slotParent;
    // 건물 슬롯 UI 프리팹
    public BuildingSlotUI slotPrefab;

    [Header("Build System")]
    // 타일 기반 건물 배치 매니저
    public TileBuilding_Mgr tileBuildingMgr;
    // 배치 가능한 건물 데이터 목록
    public List<BuildingData> buildingDatas;

    // 메뉴 팝업 열림 여부
    bool menuOpen;

    #endregion

    #region 초기화

    // 시작 시 건물 슬롯 UI를 buildingDatas 목록 기준으로 생성
    private void Start()
    {
        GenerateBuildingSlots();
    }

    // buildingDatas를 순회하며 BuildingSlotUI를 인스턴스화
    void GenerateBuildingSlots()
    {
        if (slotPrefab == null || slotParent == null) return;

        foreach (BuildingData data in buildingDatas)
        {
            BuildingSlotUI slot = Instantiate(slotPrefab, slotParent);
            slot.Init(data, OnBuildingSelected);
        }
    }

    // 건물 슬롯 선택 시 건설 모드를 시작하고 빌드 패널을 닫음
    void OnBuildingSelected(BuildingData data)
    {
        if (tileBuildingMgr == null)
        {
            Debug.LogError("[LobbyUI] TileBuilding_Mgr가 연결되지 않았습니다.");
            return;
        }

        tileBuildingMgr.StartBuildMode(data);
        CloseBuildPanel();
    }

    #endregion

    #region 자원 표시 갱신

    // Save_Mgr에서 자원 수치를 읽어 텍스트를 갱신
    public void Refresh()
    {
        var s = Save_Mgr.Inst;
        if (goldText != null)
            goldText.text = s != null ? $"{s.Gold}" : "0";
        if (ironText != null)
            ironText.text = s != null ? $"{s.Iron}" : "0";
        if (foodText != null)
            foodText.text = s != null ? $"{s.Food}" : "0";
        if (crystalText != null)
            crystalText.text = s != null ? $"{s.Crystal}" : "0";
        if (lordLevelText != null && s != null&& lordExpImage != null)
        {
            int expReq = s.GetLordExpRequired(s.LordLevel);
            lordLevelText.text = s.LordLevel.ToString();
            lordExpImage.fillAmount = expReq > 0 ? (float)s.LordExp / expReq : 0f;
        }

        // 열려 있는 유저 인포 패널도 갱신
        if (userInfoPanel != null && userInfoPanel.gameObject.activeSelf)
            userInfoPanel.Refresh();
    }

    #endregion

    #region 알림 메시지

    // 지정된 메시지를 2초간 표시하는 코루틴 시작
    public void ShowNotice(string msg)
    {
        if (noticeText == null) return;
        StopAllCoroutines();
        StartCoroutine(NoticeRoutine(msg));
    }

    // 메시지를 표시하고 2초 후 숨기는 코루틴
    IEnumerator NoticeRoutine(string msg)
    {
        noticeText.text = msg;
        noticeText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        noticeText.gameObject.SetActive(false);
    }

    #endregion

    #region 패널 열기/닫기

    // 유저 인포 패널 열기
    public void OpenUserInfoPanel()
    {
        userInfoPanel?.Open();
    }

    // 캐릭터 선택 패널 열기
    public void OpenCharacterSelectPanel()
    {
        if (characterSelectPanel != null)
            characterSelectPanel.Open();
    }

    // 게임 모드 선택 패널 열기
    public void OpenGameModeSelectPanel()
    {
        gameModeSelectPanel?.Open();
    }

    // 메뉴 팝업 토글
    public void MenuClick()
    {
        if (menuAnimator == null) return;
        menuOpen = !menuOpen;
        menuAnimator.SetBool("Hide", menuOpen);
    }

    // 공지 패널 열기 및 메뉴 팝업 닫기
    public void OpenNoticePanel()
    {
        noticePanel?.SetActive(true);
        CloseMenuPopup();
    }

    // 선물 패널 열기 및 메뉴 팝업 닫기
    public void OpenGiftPanel()
    {
        giftPanel?.SetActive(true);
        CloseMenuPopup();
    }

    // 설정 패널 열기 및 메뉴 팝업 닫기
    public void OpenSettingPanel()
    {
        settingPanel?.SetActive(true);
        CloseMenuPopup();
    }

    // 공지 패널 닫기
    public void CloseNoticePanel()  => noticePanel?.SetActive(false);
    // 선물 패널 닫기
    public void CloseGiftPanel()    => giftPanel?.SetActive(false);
    // 설정 패널 닫기
    public void CloseSettingPanel() => settingPanel?.SetActive(false);

    // 메뉴 팝업이 열려 있을 때 닫음
    void CloseMenuPopup()
    {
        if (menuAnimator == null || !menuOpen) return;
        menuOpen = false;
        menuAnimator.SetBool("Hide", false);
    }

    // 창고 패널 열기 (자원 수치 갱신 포함)
    public void OpenStoragePanel()
    {
        if (storagePanel == null) return;
        Refresh();
        storagePanel.SetActive(true);
    }

    // 창고 패널 닫기
    public void CloseStoragePanel()
    {
        if (storagePanel != null)
            storagePanel.SetActive(false);
    }

    // 건설 패널 열기 (하단 내비게이션 숨김)
    public void OpenBuildPanel()
    {
        if (bottomNav != null) bottomNav.SetActive(false);
        if (buildPanel != null) buildPanel.SetActive(true);
    }

    // 건설 패널 닫기 (하단 내비게이션 복원)
    public void CloseBuildPanel()
    {
        if (buildPanel != null) buildPanel.SetActive(false);
        if (bottomNav != null) bottomNav.SetActive(true);
    }

    #endregion
}
