using UnityEngine;

// 캐릭터 ID와 강화 레벨을 반영한 스탯 보정 값을 제공하는 정적 유틸리티 클래스
public class Character : MonoBehaviour
{
    #region 스탯 프로퍼티

    // 이동 속도 보정값 (캐릭터 고유 보너스 × 강화 보너스)
    public static float Speed
    {
        get
        {
            float charBonus = Game_Mgr.inst.PlayerId == 0 ? 1.1f : 1f;
            float enhBonus  = 1f + (Save_Mgr.Inst?.SpeedLevel ?? 0) * 0.03f;
            return charBonus * enhBonus;
        }
    }

    // 무기 회전/발사 속도 보정값 (캐릭터 1 전용 보너스)
    public static float WeaponSpeed
    {
        get { return Game_Mgr.inst.PlayerId == 1 ? 1.1f : 1f; }
    }

    // 무기 발사 간격 보정값 (캐릭터 1 전용 감소)
    public static float WeaponRante
    {
        get { return Game_Mgr.inst.PlayerId == 1 ? 0.9f : 1f; }
    }

    // 공격력 보정값 (캐릭터 고유 보너스 × 강화 보너스)
    public static float Damage
    {
        get
        {
            float charBonus = Game_Mgr.inst.PlayerId == 2 ? 1.2f : 1f;
            float enhBonus  = 1f + (Save_Mgr.Inst?.AttackLevel ?? 0) * 0.05f;
            return charBonus * enhBonus;
        }
    }

    // 기본 발사 수 추가 보정값 (캐릭터 3 전용 +1)
    public static int Count
    {
        get { return Game_Mgr.inst.PlayerId == 3 ? 1 : 0; }
    }

    #endregion
}
