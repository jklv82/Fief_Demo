using UnityEngine;
using UnityEngine.UI;

// 게임 모드(일반/기타) 선택 패널: 잠금 여부에 따라 버튼 활성화를 처리
public class GameModeSelectPanel : MonoBehaviour
{
    #region 필드

    [Header("연결")]
    // 로비 매니저 참조
    public Lobby_Mgr lobbyMgr;
    // 챕터 선택 패널 참조
    public ChapterSelectPanel chapterSelectPanel;
    // 닫기 버튼
    public Button closeButton;

    [Header("모드 카드 (0~3)")]
    // 모드 선택 버튼 배열
    public Button[] modeButtons;
    // 잠금 오버레이 오브젝트 배열
    public GameObject[] lockOverlays;

    [Header("잠금 여부 (Inspector에서 설정)")]
    // 각 모드의 잠금 여부 (true=잠금)
    public bool[] locked = { false, true, true, true };

    #endregion

    #region 초기화

    // 잠금 상태에 따라 버튼 활성화/비활성화 및 이벤트 등록
    void Start()
    {
        for (int i = 0; i < modeButtons.Length; i++)
        {
            int idx = i;
            if (modeButtons[i] == null) continue;
            modeButtons[i].onClick.RemoveAllListeners();

            if (locked[i])
            {
                modeButtons[i].interactable = false;
                if (lockOverlays != null && idx < lockOverlays.Length)
                    lockOverlays[idx]?.SetActive(true);
            }
            else
            {
                modeButtons[i].interactable = true;
                if (lockOverlays != null && idx < lockOverlays.Length)
                    lockOverlays[idx]?.SetActive(false);
                modeButtons[i].onClick.AddListener(() => OnModeSelected(idx));
            }
        }

        if (closeButton != null)
            closeButton.onClick.AddListener(() => gameObject.SetActive(false));
    }

    #endregion

    #region 패널 열기

    // 이 패널을 활성화하여 표시
    public void Open()
    {
        gameObject.SetActive(true);
    }

    #endregion

    #region 모드 선택

    // 선택된 모드 인덱스에 따라 해당 패널로 이동
    void OnModeSelected(int modeIndex)
    {
        gameObject.SetActive(false);
        switch (modeIndex)
        {
            case 0:
                chapterSelectPanel?.Open();
                break;
        }
    }

    #endregion
}
