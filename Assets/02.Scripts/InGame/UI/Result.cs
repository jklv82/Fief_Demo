using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 전투 결과 UI: 승/패 타이틀 표시, 처치 수·점수·골드 보상 연출을 처리하는 컨트롤러
public class Result : MonoBehaviour
{
    #region 필드

    // 승/패 타이틀 오브젝트 배열 (0=패배, 1=승리)
    public GameObject[] titles;

    [Header("Reward Text")]
    // 처치 수 텍스트
    public Text killText;
    // 점수 텍스트
    public Text scoreText;
    // 최종 골드 텍스트
    public Text totalGoldText;

    [Header("Gold Animation")]
    // 골드 아이콘 프리팹
    public GameObject goldIconPrefab;
    // 골드 아이콘 생성 위치 기준 RectTransform
    public RectTransform scoreIconSpawnPoint;
    // 골드 아이콘이 날아갈 목표 RectTransform
    public RectTransform totalGoldTarget;

    // 보상 연출 진행 중 여부
    bool isRewardPlaying;

    [Header("Stars")]
    // 별 표시 텍스트
    public Text starText;

    #endregion

    #region 결과 표시

    // 패배 결과를 표시 (타이틀 0번, 별 없음)
    public void Lose()
    {
        ShowTitle(0);
        if (starText != null) starText.text = "";
        StartReward();
    }

    // 승리 결과를 표시 (타이틀 1번, 별 표시)
    public void Win()
    {
        ShowTitle(1);
        ShowStars(Game_Mgr.inst != null ? Game_Mgr.inst.earnedStars : 0);
        StartReward();
    }

    // 보상 연출 코루틴을 중복 없이 시작
    void StartReward()
    {
        if (isRewardPlaying) return;

        isRewardPlaying = true;
        StartCoroutine(RewardRoutine());
    }

    // 지정된 인덱스의 타이틀만 활성화
    void ShowTitle(int index)
    {
        for (int i = 0; i < titles.Length; i++)
            titles[i].SetActive(i == index);
    }

    #endregion

    #region 보상 연출

    // 처치 수 → 점수 카운트업 → 골드 아이콘 연출 → 최종 골드 저장 순서로 실행하는 코루틴
    IEnumerator RewardRoutine()
    {
        Game_Mgr gm = Game_Mgr.inst;

        killText.text = $"처치 수 : {gm.kill}";

        yield return CountText(scoreText, "점수 : ", gm.score);

        gm.scoreBonusGold = gm.CalculateScoreBonusGold();

        int startGold = gm.dropGold;
        int finalGold = gm.dropGold + gm.scoreBonusGold;

        totalGoldText.text = $"획득 골드 : {startGold}";

        yield return PlayGoldIconReward(
            gm.scoreBonusGold,
            scoreIconSpawnPoint,
            totalGoldTarget,
            startGold,
            finalGold
        );

        gm.ApplyBattleGold(finalGold);

        totalGoldText.text = $"획득 골드 : {gm.battleGold}";
    }

    // 점수 보너스 골드만큼 아이콘을 생성해 날리고 텍스트를 갱신하는 코루틴
    IEnumerator PlayGoldIconReward(
        int addGold,
        RectTransform spawnPoint,
        RectTransform targetPoint,
        int startGold,
        int finalGold
    )
    {
        int currentGold = startGold;

        if (addGold <= 0)
            yield break;

        int iconCount = Mathf.Clamp(addGold / 10, 5, 25);
        int goldPerIcon = Mathf.CeilToInt((float)addGold / iconCount);

        for (int i = 0; i < iconCount; i++)
        {
            GameObject icon = Instantiate(
                goldIconPrefab,
                spawnPoint.position,
                Quaternion.identity,
                transform
            );

            GoldRewardIcon rewardIcon = icon.GetComponent<GoldRewardIcon>();

            if (rewardIcon == null)
            {
                Destroy(icon);
                continue;
            }

            rewardIcon.Play(targetPoint, 0.55f, () =>
            {
                currentGold += goldPerIcon;

                if (currentGold > finalGold)
                    currentGold = finalGold;

                totalGoldText.text = $"획득 골드 : {currentGold}";
            });

            yield return new WaitForSecondsRealtime(0.04f);
        }

        yield return new WaitForSecondsRealtime(0.75f);

        totalGoldText.text = $"획득 골드 : {finalGold}";
    }

    // 지정 텍스트 컴포넌트에 0부터 endValue까지 카운트업 애니메이션을 재생하는 코루틴
    IEnumerator CountText(Text target, string prefix, int endValue)
    {
        float duration = 0.6f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float t = timer / duration;
            int value = Mathf.RoundToInt(Mathf.Lerp(0, endValue, t));
            target.text = $"{prefix}{value}";
            yield return null;
        }

        target.text = $"{prefix}{endValue}";
    }

    #endregion

    #region 별 표시

    // 획득 별 수(0~3)에 따라 채워진 별(★)과 빈 별(☆)을 표시
    void ShowStars(int count)
    {
        if (starText == null) return;
        starText.text = "";
        for (int i = 0; i < 3; i++)
            starText.text += (i < count) ? "★" : "☆";
    }

    #endregion
}
