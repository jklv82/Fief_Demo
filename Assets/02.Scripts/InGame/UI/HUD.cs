using UnityEngine;
using UnityEngine.UI;

// 인게임 HUD: InfoType에 따라 경험치/레벨/처치/시간/체력을 매 프레임 갱신하는 컴포넌트
public class HUD : MonoBehaviour
{
    #region 필드

    // HUD 표시 항목 유형 열거형
    public enum InfoType { Exp, Level, Kill, Time, Health }
    // 이 HUD 요소의 표시 유형
    public InfoType Type;

    // 텍스트 표시용 Text 컴포넌트
    Text myText;
    // 게이지 표시용 Slider 컴포넌트
    Slider mySlider;

    #endregion

    #region 초기화

    // Text 및 Slider 컴포넌트 참조 획득
    private void Awake()
    {
        myText = GetComponent<Text>();
        mySlider = GetComponent<Slider>();
    }

    #endregion

    #region HUD 갱신

    // 매 LateUpdate마다 InfoType에 따라 HUD 값을 갱신
    private void LateUpdate()
    {
        switch (Type)
        {
            case InfoType.Exp:
                float curExp = Game_Mgr.inst.exp;
                float maxExp = Game_Mgr.inst.nextExp[Mathf.Min(Game_Mgr.inst.level, Game_Mgr.inst.nextExp.Length - 1)];
                mySlider.value = Mathf.Clamp01(curExp / maxExp);
                break;
            case InfoType.Level:
                myText.text = string.Format("Lv.{0:F0}", Game_Mgr.inst.level);
                break;
            case InfoType.Kill:
                myText.text = string.Format("{0:F0}", Game_Mgr.inst.kill);
                break;
            case InfoType.Time:
                float remainTime = Game_Mgr.inst.maxGameTime - Game_Mgr.inst.gameTime;
                // FloorToInt: 소수점 버림
                int min = Mathf.FloorToInt(remainTime / 60);
                int sec = Mathf.FloorToInt(remainTime % 60);
                myText.text = string.Format("{0:D2}:{1:D2}", min, sec);
                break;
            case InfoType.Health:
                float curHp = Game_Mgr.inst.health;
                float maxHp = Game_Mgr.inst.maxHealth;
                mySlider.value = Mathf.Clamp01(curHp / maxHp);
                break;
        }
    }

    #endregion
}
