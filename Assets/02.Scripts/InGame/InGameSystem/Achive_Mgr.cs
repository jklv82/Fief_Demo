using System;
using System.Collections;
using UnityEngine;

// 업적 달성 여부를 매 프레임 확인하고, 달성 시 캐릭터 해금 및 알림을 처리하는 매니저
public class Achive_Mgr : MonoBehaviour
{
    #region 필드

    // 잠긴 캐릭터 오브젝트 배열
    public GameObject[] lockCharacter;
    // 해금된 캐릭터 오브젝트 배열
    public GameObject[] UnlockCharacter;
    // 업적 달성 알림 UI 오브젝트
    public GameObject uiNotice;

    // 업적 열거형
    enum Achive { Unlock03, Unlock04 }
    // 모든 업적 값 배열
    Achive[] achives;
    // 알림 표시 대기 시간 (5초)
    WaitForSecondsRealtime wait;

    #endregion

    #region 초기화

    // 업적 배열 초기화 및 최초 실행 시 데이터 세팅
    private void Awake()
    {
        achives = (Achive[])Enum.GetValues(typeof(Achive));
        wait = new WaitForSecondsRealtime(5);
        if (!PlayerPrefs.HasKey("MyData"))
        {
            Init();
        }
    }

    // 최초 실행 시 모든 업적을 미달성(0) 상태로 초기화
    void Init()
    {
        PlayerPrefs.SetInt("MyData", 1);

        foreach (Achive achive in achives)
        {
            PlayerPrefs.SetInt(achive.ToString(), 0);
        }
    }

    // 시작 시 저장된 업적 기준으로 캐릭터 해금 상태 반영
    void Start()
    {
        UnlockCharater();
    }

    // 업적 달성 여부에 따라 캐릭터 잠금/해금 오브젝트 활성화 설정
    void UnlockCharater()
    {
        for (int i = 0; i < lockCharacter.Length; i++)
        {
            string achiveName = achives[i].ToString();
            bool isUnlock = PlayerPrefs.GetInt(achiveName) == 1;
            lockCharacter[i].SetActive(!isUnlock);
            UnlockCharacter[i].SetActive(isUnlock);
        }
    }

    #endregion

    #region 업적 확인

    // 매 LateUpdate마다 모든 업적 달성 여부를 순회 검사
    void LateUpdate()
    {
        foreach (Achive achive in achives)
        {
            CheckAchive(achive);
        }
    }

    // 특정 업적의 달성 조건을 확인하고, 처음 달성 시 저장 및 알림 표시
    void CheckAchive(Achive achive)
    {
        bool isAchive = false;

        switch (achive)
        {
            case Achive.Unlock03:
                isAchive = Game_Mgr.inst.kill >= 10;
                break;
            case Achive.Unlock04:
                isAchive = Game_Mgr.inst.gameTime == Game_Mgr.inst.maxGameTime;
                break;
        }

        if (isAchive && PlayerPrefs.GetInt(achive.ToString()) == 0)
        {
            PlayerPrefs.SetInt(achive.ToString(), 1);

            for (int i = 0; i < uiNotice.transform.childCount; i++)
            {
                bool isActive = i == (int)achive;
                uiNotice.transform.GetChild(i).gameObject.SetActive(isActive);
            }

            StartCoroutine(NoticeRoutine());
        }
    }

    #endregion

    #region 알림 연출

    // 알림 UI를 5초간 표시하고 숨기는 코루틴
    IEnumerator NoticeRoutine()
    {
        uiNotice.SetActive(true);
        Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.LevelUp);

        yield return wait;
        uiNotice.SetActive(false);
    }

    #endregion
}
