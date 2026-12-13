using UnityEngine;
using UnityEngine.UI;

// 게임 사운드 설정(마스터/BGM/SFX 볼륨)을 슬라이더로 제어하는 패널
public class GameSettingPanel : MonoBehaviour
{
    #region 필드

    [Header("슬라이더")]
    // 마스터 볼륨 슬라이더
    public Slider masterSlider;
    // BGM 볼륨 슬라이더
    public Slider bgmSlider;
    // SFX 볼륨 슬라이더
    public Slider sfxSlider;

    [Header("값 텍스트")]
    // 마스터 볼륨 퍼센트 텍스트
    public Text masterValueText;
    // BGM 볼륨 퍼센트 텍스트
    public Text bgmValueText;
    // SFX 볼륨 퍼센트 텍스트
    public Text sfxValueText;

    #endregion

    #region 초기화

    // 활성화 시 SoundMgr에서 현재 볼륨 값을 읽어 슬라이더와 텍스트 초기화
    void OnEnable()
    {
        var snd = SoundMgr.Inst;
        if (snd == null) return;

        masterSlider.SetValueWithoutNotify(snd.MasterVolume);
        bgmSlider   .SetValueWithoutNotify(snd.BgmVolume);
        sfxSlider   .SetValueWithoutNotify(snd.SfxVolume);

        RefreshTexts(snd.MasterVolume, snd.BgmVolume, snd.SfxVolume);
    }

    #endregion

    #region 음향 조절 함수

    // 마스터 볼륨 슬라이더 값 변경 시 SoundMgr에 반영하고 텍스트 갱신
    public void OnMasterChanged(float v)
    {
        SoundMgr.Inst?.SetMaster(v);
        masterValueText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    // BGM 볼륨 슬라이더 값 변경 시 SoundMgr에 반영하고 텍스트 갱신
    public void OnBgmChanged(float v)
    {
        SoundMgr.Inst?.SetBgm(v);
        bgmValueText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    // SFX 볼륨 슬라이더 값 변경 시 SoundMgr에 반영하고 텍스트 갱신
    public void OnSfxChanged(float v)
    {
        SoundMgr.Inst?.SetSfx(v);
        sfxValueText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    #endregion

    #region UI 갱신

    // 세 볼륨 값을 퍼센트 문자열로 변환해 텍스트에 일괄 반영
    void RefreshTexts(float master, float bgm, float sfx)
    {
        masterValueText.text = $"{Mathf.RoundToInt(master * 100)}%";
        bgmValueText   .text = $"{Mathf.RoundToInt(bgm    * 100)}%";
        sfxValueText   .text = $"{Mathf.RoundToInt(sfx    * 100)}%";
    }

    #endregion
}
