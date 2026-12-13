using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 인게임 전체 상태(시간, 체력, 레벨업, 승패)를 관리하는 핵심 매니저
public class Game_Mgr : MonoBehaviour
{
    #region 필드

    [Header("# GameObject")]
    // 플레이어 컨트롤러 참조
    public Player_Ctrl Player;
    // 오브젝트 풀 매니저 참조
    public Pool_Mgr pool;
    // 레벨업 UI 참조
    public LevelUp uiLevelUp;
    // 결과 UI 참조
    public Result uiResult;
    // 게임 종료 시 적 제거용 오브젝트
    public GameObject enemyCleaner;
    // HUD UI 오브젝트
    public GameObject uiHud;

    [Header("# Game Control")]
    // 게임 진행 여부 플래그
    public bool isLive;
    // 현재 경과 시간 (초)
    public float gameTime;
    // 최대 게임 시간 (초)
    public float maxGameTime = 2 * 10f;

    [Header("# Game Info")]
    // 선택된 캐릭터 ID
    public int PlayerId;
    // 현재 체력
    public float health;
    // 최대 체력
    public float maxHealth = 100;
    // 현재 레벨
    public int level = 0;
    // 처치 수
    public int kill;
    // 현재 경험치
    public int exp;
    // 레벨별 필요 경험치 배열
    public int[] nextExp = { 10, 30, 60, 100, 150, 210, 280, 360, 450, 600 };

    [Header("# Battle Reward")]
    // 처치 점수 합산
    public int score;
    // 드롭 아이템으로 얻은 골드
    public int dropGold;
    // 점수 기반 보너스 골드
    public int scoreBonusGold;
    // 전투 최종 지급 골드
    public int battleGold;
    // 저장 후 갱신된 골드 총량
    public int gold;

    // 보상 저장 완료 여부
    public bool isRewardSaved;

    [Header("# Chapter")]
    // 현재 챕터 데이터
    public ChapterData currentChapter;
    // 이번 전투에서 획득한 별 수
    public int earnedStars;

    // 싱글톤 인스턴스
    public static Game_Mgr inst;

    #endregion

    #region 초기화

    // 싱글톤 인스턴스 설정
    private void Awake()
    {
        inst = this;
    }

    // 선택된 챕터·캐릭터 데이터로 게임 시작
    void Start()
    {
        int chapterIdx = Save_Mgr.Inst != null ? Save_Mgr.Inst.SelectedChapter : 0;
        currentChapter = Resources.Load<ChapterData>($"Data/Chapters/Chapter_{chapterIdx}");
        if (currentChapter != null) maxGameTime = currentChapter.timeLimit;
        int selectedId = Save_Mgr.Inst != null ? Save_Mgr.Inst.SelectedCharacterId : 0;
        GameStart(selectedId);
    }

    #endregion

    #region 게임 시간 흐름

    // 게임 진행 중 시간을 증가시키고 제한 시간 도달 시 승리 처리
    void Update()
    {
        if (!isLive)
            return;

        gameTime += Time.deltaTime;

        if (gameTime > maxGameTime)
        {
            gameTime = maxGameTime;
            GameVictory();
        }
    }

    #endregion

    #region 게임 시작 함수

    // 캐릭터 ID 기준으로 게임 초기화 및 시작
    public void GameStart(int id)
    {
        PlayerId = id;

        maxHealth = 100 + (Save_Mgr.Inst?.HpLevel ?? 0) * 10;
        health = maxHealth;

        if (uiHud != null) uiHud.SetActive(true);

        Player.gameObject.SetActive(true);

        uiLevelUp.Select(PlayerId % 2);

        Resume();
        Audio_Mgr.inst.PlayBgm(true);
        Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.Select);
    }

    #endregion

    #region GameOver 함수

    // 게임오버 처리 시작 (코루틴 호출)
    public void GameOver()
    {
        StartCoroutine(GameOverRoutine());
    }

    // 게임오버 연출: 0.5초 대기 후 결과 UI 표시
    IEnumerator GameOverRoutine()
    {
        isLive = false;

        // 패배해도 영주 경험치 +20 지급
        Save_Mgr.Inst?.AddLordExp(20);

        yield return new WaitForSeconds(0.5f);

        uiResult.gameObject.SetActive(true);
        uiResult.Lose();
        Stop();

        Audio_Mgr.inst.PlayBgm(false);
        Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.Lose);
    }

    // 게임 승리 처리 시작 (코루틴 호출)
    public void GameVictory()
    {
        StartCoroutine(GameVictoryRoutine());
    }

    // 게임 승리 연출: 별 계산, 챕터 저장, 결과 UI 표시
    IEnumerator GameVictoryRoutine()
    {
        isLive = false;
        enemyCleaner.SetActive(true);

        earnedStars = CalcStars();
        int chapterIdx = Save_Mgr.Inst != null ? Save_Mgr.Inst.SelectedChapter : 0;
        Save_Mgr.Inst?.SetChapterStars(chapterIdx, earnedStars);
        if (Save_Mgr.Inst != null && chapterIdx >= Save_Mgr.Inst.UnlockedChapter)
            Save_Mgr.Inst.UnlockedChapter = Mathf.Min(chapterIdx + 1, 9);

        // 승리 시 영주 경험치 +50 지급
        Save_Mgr.Inst?.AddLordExp(50);

        yield return new WaitForSeconds(0.5f);

        uiResult.gameObject.SetActive(true);
        uiResult.Win();
        Stop();

        Audio_Mgr.inst.PlayBgm(false);
        Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.Win);
    }

    // 게임 씬을 재시작
    public void GameRetry()
    {
        SceneManager.LoadScene("Game");
    }

    // 보상 저장 완료 후 로비 씬으로 이동
    public void GoLobby()
    {
        if (!isRewardSaved)
        {
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lobby");
    }

    #endregion

    #region 보상 획득

    // 점수를 10으로 나눈 보너스 골드를 계산
    public int CalculateScoreBonusGold()
    {
        return score / 10;
    }

    // 최종 골드를 Save_Mgr에 추가하고 저장
    public void ApplyBattleGold(int finalGold)
    {
        battleGold = finalGold;
        isRewardSaved = false;

        Save_Mgr.Inst.AddGold(battleGold, () =>
        {
            gold = Save_Mgr.Inst.Gold;
            isRewardSaved = true;
        });
    }

    #endregion

    #region EXP 획득

    // 경험치를 추가하고 레벨업 조건 충족 시 레벨업 UI 표시
    public void GetExp(float amount)
    {
        if (!isLive) return;

        if (level >= nextExp.Length)
            return;

        exp += (int)amount;

        while (level < nextExp.Length &&
               exp >= nextExp[level])
        {
            exp -= nextExp[level];
            level++;

            uiLevelUp.Show();
        }
    }

    #endregion

    #region 정지와 재개

    // 게임을 일시 정지 (TimeScale = 0)
    public void Stop()
    {
        isLive = false;
        Time.timeScale = 0;
    }

    // 게임을 재개 (TimeScale = 1)
    public void Resume()
    {
        isLive = true;
        Time.timeScale = 1;
    }

    #endregion

    #region 유틸리티

    // 처치 수와 HP 비율로 획득 별 수(1~3)를 계산
    int CalcStars()
    {
        int stars = 1;
        if (currentChapter == null) return stars;
        if (kill >= currentChapter.killTarget) stars++;
        if (health / maxHealth >= currentChapter.hpPercent) stars++;
        return stars;
    }

    #endregion
}
