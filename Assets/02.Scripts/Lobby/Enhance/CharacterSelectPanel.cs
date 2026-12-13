using UnityEngine;
using UnityEngine.UI;

// 캐릭터 선택 패널: 카드 목록 표시, 선택 시 하단 버튼 활성화, 강화/게임 시작 연결
public class CharacterSelectPanel : MonoBehaviour
{
    #region 필드

    [Header("캐릭터 카드 (4개)")]
    // 캐릭터 카드 UI 배열
    public CharacterCard[] cards;

    [Header("캐릭터 스프라이트 (Farmer 0~3 Stand 0)")]
    // 캐릭터별 스프라이트 배열
    public Sprite[] characterSprites;

    [Header("캐릭터 이름")]
    // 캐릭터별 이름 배열
    public string[] characterNames = { "01", "02", "03", "04" };

    [Header("연결")]
    // 강화 패널 참조
    public CharacterEnhancePanel enhancePanel;
    // 닫기 버튼
    public Button closeButton;
    // 강화 바로가기 버튼
    public Button enhanceButton;
    // 게임 선택 확정 버튼
    public Button gameSelectButton;

    #endregion

    #region 패널 열기/갱신

    // 활성화 시 카드 목록 갱신
    private void OnEnable()
    {
        RefreshCards();
    }

    // 패널 활성화 및 카드 갱신, 하단 버튼 숨기기
    public void Open()
    {
        gameObject.SetActive(true);
        RefreshCards();
        SetActionButtons(false);
    }

    // Save_Mgr의 선택 캐릭터 기준으로 카드 UI를 초기화하고 선택 마크 표시
    void RefreshCards()
    {
        if (cards == null) return;
        int savedId = Save_Mgr.Inst != null ? Save_Mgr.Inst.SelectedCharacterId : 0;
        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i] == null) continue;
            int id = i;
            Sprite sp = (characterSprites != null && i < characterSprites.Length) ? characterSprites[i] : null;
            string cn = (i < characterNames.Length) ? characterNames[i] : ("캐릭터 " + i);
            cards[i].Init(id, sp, cn, OnCardSelect);
            cards[i].SetSelected(i == savedId);
        }
    }

    #endregion

    #region 카드 선택

    // 카드 클릭 시 선택 마크 갱신 및 하단 버튼 활성화
    void OnCardSelect(int id)
    {
        // 하이라이트 갱신
        for (int i = 0; i < cards.Length; i++)
            cards[i].SetSelected(i == id);

        // 하단 행동 버튼 활성화
        SetActionButtons(true, id);
    }

    #endregion

    #region 강화/게임 시작 버튼

    // 강화 버튼 클릭 시 현재 선택 캐릭터로 강화 패널 열기
    void OnEnhanceBtnClick()
    {
        SetActionButtons(false);
        int id = Save_Mgr.Inst != null ? Save_Mgr.Inst.SelectedCharacterId : 0;
        gameObject.SetActive(false);
        enhancePanel?.Open(id, characterSprites?[id], characterNames?[id] ?? ("캐릭터 " + id));
    }

    // 게임 선택 확정 버튼 클릭 시 하단 버튼 숨기기 (selectedMark는 카드에 유지)
    void OnGameSelectBtnClick()
    {
        int id = Save_Mgr.Inst != null ? Save_Mgr.Inst.SelectedCharacterId : 0;
        string name = (id < characterNames.Length) ? characterNames[id] : ("캐릭터 " + id);
        // 선택 확정 효과 (selectedMark는 이미 카드에 표시됨)
        SetActionButtons(false);
    }

    // 하단 강화·게임선택 버튼의 표시 여부를 설정하고 선택 ID를 Save_Mgr에 저장
    void SetActionButtons(bool show, int id = -1)
    {
        if (id >= 0 && Save_Mgr.Inst != null)
            Save_Mgr.Inst.SelectedCharacterId = id;

        if (enhanceButton != null)
        {
            enhanceButton.gameObject.SetActive(show);
            if (show)
            {
                enhanceButton.onClick.RemoveAllListeners();
                enhanceButton.onClick.AddListener(OnEnhanceBtnClick);
            }
        }
        if (gameSelectButton != null)
        {
            gameSelectButton.gameObject.SetActive(show);
            if (show)
            {
                gameSelectButton.onClick.RemoveAllListeners();
                gameSelectButton.onClick.AddListener(OnGameSelectBtnClick);
            }
        }
    }

    #endregion

    #region 패널 닫기

    // 캐릭터 선택 패널 닫기
    public void Close()
    {
        gameObject.SetActive(false);
    }

    #endregion
}
