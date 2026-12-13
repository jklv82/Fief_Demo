using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 캐릭터 스탯(공격/속도/체력) 강화 패널: Save_Mgr 연동으로 강화 시도 및 시각 연출 처리
public class CharacterEnhancePanel : MonoBehaviour
{
    #region 필드

    [Header("캐릭터 표시")]
    // 캐릭터 초상화 이미지
    public Image characterImage;
    // 캐릭터 이름 텍스트
    public Text  characterNameText;

    [Header("자원 표시")]
    // 골드 텍스트
    public Text goldText;
    // 철광석 텍스트
    public Text ironText;

    [Header("강화 슬롯")]
    // 공격력 강화 슬롯
    public EnhanceStatSlot attackSlot;
    // 이동속도 강화 슬롯
    public EnhanceStatSlot speedSlot;
    // 최대체력 강화 슬롯
    public EnhanceStatSlot hpSlot;

    [Header("알림")]
    // 강화 결과 알림 텍스트
    public Text noticeText;

    [Header("뒤로 가기")]
    // 캐릭터 선택 패널 참조 (뒤로 가기용)
    public CharacterSelectPanel selectPanel;

    // 현재 표시 중인 캐릭터 ID
    int currentCharId;
    // 알림 코루틴 참조
    Coroutine noticeCoroutine;

    #endregion

    #region 패널 열기

    // CharacterSelectPanel에서 호출: 캐릭터 정보로 패널을 초기화하고 표시
    public void Open(int charId, Sprite sprite, string charName)
    {
        currentCharId = charId;

        if (characterImage != null)
        {
            characterImage.sprite = sprite;
            characterImage.color  = Color.white;
        }
        if (characterNameText != null)
            characterNameText.text = charName;

        gameObject.SetActive(true);
    }

    // 활성화될 때마다 강화 슬롯 UI를 갱신
    private void OnEnable()
    {
        Refresh();
    }

    #endregion

    #region UI 갱신

    // Save_Mgr에서 현재 자원과 강화 레벨을 읽어 슬롯 UI를 갱신
    public void Refresh()
    {
        var s = Save_Mgr.Inst;
        if (s == null) return;

        goldText.text = $"{s.Gold}";
        ironText.text = $"{s.Iron}";

        int atkLv = s.AttackLevel;
        attackSlot.Setup("공격력", atkLv,
            $"+{atkLv * 5}%", $"+{(atkLv + 1) * 5}%",
            s.GetEnhanceCostGold(atkLv), s.GetEnhanceCostIron(atkLv),
            OnUpgradeAttack);

        int spdLv = s.SpeedLevel;
        speedSlot.Setup("이동속도", spdLv,
            $"+{spdLv * 3}%", $"+{(spdLv + 1) * 3}%",
            s.GetEnhanceCostGold(spdLv), s.GetEnhanceCostIron(spdLv),
            OnUpgradeSpeed);

        int hpLv = s.HpLevel;
        hpSlot.Setup("최대체력", hpLv,
            $"+{hpLv * 10}", $"+{(hpLv + 1) * 10}",
            s.GetEnhanceCostGold(hpLv), s.GetEnhanceCostIron(hpLv),
            OnUpgradeHp);
    }

    #endregion

    #region 강화 시도

    // 공격력 강화 시도, 실패 시 알림 표시
    void OnUpgradeAttack()
    {
        if (!Save_Mgr.Inst.TryUpgradeAttack(() => { PlayEnhanceEffect(); Refresh(); }))
            ShowNotice("재료가 부족합니다.");
    }

    // 이동속도 강화 시도, 실패 시 알림 표시
    void OnUpgradeSpeed()
    {
        if (!Save_Mgr.Inst.TryUpgradeSpeed(() => { PlayEnhanceEffect(); Refresh(); }))
            ShowNotice("재료가 부족합니다.");
    }

    // 최대체력 강화 시도, 실패 시 알림 표시
    void OnUpgradeHp()
    {
        if (!Save_Mgr.Inst.TryUpgradeHp(() => { PlayEnhanceEffect(); Refresh(); }))
            ShowNotice("재료가 부족합니다.");
    }

    #endregion

    #region 강화 연출

    // 강화 성공 시 캐릭터 이미지를 골드색으로 3번 번쩍이는 연출 실행
    void PlayEnhanceEffect()
    {
        StartCoroutine(EnhanceFlashRoutine());
    }

    // 캐릭터 이미지를 골드색으로 3번 깜빡이는 코루틴
    IEnumerator EnhanceFlashRoutine()
    {
        if (characterImage == null) yield break;

        Color flashColor = new Color(1f, 0.9f, 0.2f); // 골드 색 번쩍
        for (int i = 0; i < 3; i++)
        {
            characterImage.color = flashColor;
            yield return new WaitForSeconds(0.1f);
            characterImage.color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }
    }

    #endregion

    #region 알림

    // 메시지를 2초간 표시하는 알림 코루틴 시작
    void ShowNotice(string msg)
    {
        if (noticeText == null) return;
        if (noticeCoroutine != null) StopCoroutine(noticeCoroutine);
        noticeCoroutine = StartCoroutine(NoticeRoutine(msg));
    }

    // 알림 텍스트를 표시하고 2초 후 숨기는 코루틴
    IEnumerator NoticeRoutine(string msg)
    {
        noticeText.text = msg;
        noticeText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        noticeText.gameObject.SetActive(false);
    }

    #endregion

    #region 패널 닫기

    // 강화 패널을 닫고 캐릭터 선택 패널로 복귀
    public void BackToSelect()
    {
        gameObject.SetActive(false);
        selectPanel?.gameObject.SetActive(true);
    }

    // 강화 패널 닫기
    public void Close()
    {
        gameObject.SetActive(false);
    }

    #endregion
}
