using UnityEngine;
using UnityEngine.SceneManagement;

// 로비 씬 전체 흐름(데이터 로드, 게임 시작, 캐릭터 선택)을 관리하는 매니저
public class Lobby_Mgr : MonoBehaviour
{
    #region 필드

    // 로비 UI 참조
    public LobbyUI goldUI;
    // 게임 모드 선택 패널 참조
    public GameModeSelectPanel gameModeSelectPanel;
    // 타일 건물 배치 매니저 참조
    public TileBuilding_Mgr tileBuildingMgr;

    // 게임 시작에 필요한 식량 소모량
    const int FOOD_COST = 10;

    #endregion

    #region 초기화

    // 유저 데이터 로드 후 건물 복원 및 UI 갱신
    private void Start()
    {
        Save_Mgr.Inst.LoadUserData(() =>
        {
#if UNITY_EDITOR
            if (Save_Mgr.Inst.Gold == 0)
                Save_Mgr.Inst.DebugAddGold(9999);
            if (Save_Mgr.Inst.Food < FOOD_COST)
                Save_Mgr.Inst.DebugAddFood(50);
#endif
            tileBuildingMgr?.RestoreBuildings(Save_Mgr.Inst.PlacedBuildings);

            if (goldUI != null)
                goldUI.Refresh();
        });

        Debug.Log("Lobby Start");
    }

    #endregion

    #region 게임 시작

    // 식량을 소모하고 게임 모드 선택 패널을 열거나, 부족 시 알림 표시
    public void StartBtn()
    {
        if (!Save_Mgr.Inst.TryUseFood(FOOD_COST))
        {
            goldUI?.ShowNotice($"음식이 부족합니다. (필요 {FOOD_COST} / 보유 {Save_Mgr.Inst.Food})");
            return;
        }
        goldUI?.Refresh();
        gameModeSelectPanel?.Open();
    }

    // 유저 데이터를 저장한 후 게임 씬으로 이동
    public void StartGame()
    {
        Save_Mgr.Inst.SaveUserData(() => UnityEngine.SceneManagement.SceneManager.LoadScene("Game"));
    }

    #endregion

    #region 캐릭터 선택

    // 캐릭터 선택 패널을 열기
    public void CharicterBtn()
    {
        goldUI?.OpenCharacterSelectPanel();
    }

    #endregion
}
