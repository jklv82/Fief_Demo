using UnityEngine;
using UnityEngine.UI;

// 챕터 선택 패널: 해금 상태와 별 수를 반영하여 버튼을 갱신하고 챕터를 저장
public class ChapterSelectPanel : MonoBehaviour
{
    #region 필드

    [Header("연결")]
    // 로비 매니저 참조
    public Lobby_Mgr lobbyMgr;
    // 닫기 버튼
    public Button closeButton;

    [Header("챕터 버튼 (0=1-1 ~ 9=1-10)")]
    // 챕터 버튼 배열
    public Button[] chapterButtons;
    // 잠금 오버레이 오브젝트 배열
    public GameObject[] lockOverlays;
    // 챕터 레이블 텍스트 배열
    public Text[] chapterLabels;
    // 별 수 표시 텍스트 배열
    public Text[] starLabels;

    // 총 챕터 수 상수
    public const int TOTAL_CHAPTERS = 10;
    // 월드 번호 상수
    public const int WORLD = 1;

    #endregion

    #region 초기화

    // 활성화될 때마다 해금 상태를 반영해 UI 갱신
    void OnEnable() => Refresh();

    // 챕터 버튼 클릭 이벤트 및 닫기 버튼 이벤트 등록
    void Start()
    {
        for (int i = 0; i < chapterButtons.Length; i++)
        {
            int idx = i;
            if (chapterButtons[i] != null)
                chapterButtons[i].onClick.AddListener(() => OnChapterSelected(idx));
        }
        if (closeButton != null)
            closeButton.onClick.AddListener(() => gameObject.SetActive(false));
    }

    #endregion

    #region UI 갱신

    // 해금 챕터 기준으로 버튼 잠금, 레이블, 별 수 텍스트를 갱신
    void Refresh()
    {
        int unlocked = Save_Mgr.Inst != null ? Save_Mgr.Inst.UnlockedChapter : 0;
        for (int i = 0; i < chapterButtons.Length; i++)
        {
            bool isUnlocked = i <= unlocked;
            if (chapterButtons[i] != null)
                chapterButtons[i].interactable = isUnlocked;
            if (lockOverlays != null && i < lockOverlays.Length && lockOverlays[i] != null)
                lockOverlays[i].SetActive(!isUnlocked);
            if (chapterLabels != null && i < chapterLabels.Length && chapterLabels[i] != null)
                chapterLabels[i].text = $"{WORLD}-{i + 1}";
            if (starLabels != null && i < starLabels.Length && starLabels[i] != null)
            {
                int s = Save_Mgr.Inst != null ? Save_Mgr.Inst.GetChapterStars(i) : 0;
                starLabels[i].text = (s > 0 ? "★" : "☆") + (s > 1 ? "★" : "☆") + (s > 2 ? "★" : "☆");
            }
        }
    }

    #endregion

    #region 패널 열기/선택

    // 이 패널을 활성화하여 표시
    public void Open()
    {
        gameObject.SetActive(true);
    }

    // 선택된 챕터 인덱스를 Save_Mgr에 저장하고 게임 시작
    void OnChapterSelected(int chapterIndex)
    {
        if (Save_Mgr.Inst != null)
            Save_Mgr.Inst.SelectedChapter = chapterIndex;
        gameObject.SetActive(false);
        lobbyMgr?.StartGame();
    }

    #endregion
}
