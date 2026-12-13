using UnityEngine;

// 전역 사운드(BGM·SFX) 볼륨을 관리하는 싱글톤 매니저
public class SoundMgr : G_Singleton<SoundMgr>
{
    #region 필드

    // PlayerPrefs 저장 키 상수
    const string KEY_MASTER = "snd_master";
    const string KEY_BGM    = "snd_bgm";
    const string KEY_SFX    = "snd_sfx";

    // 마스터 볼륨 프로퍼티 (0~1)
    public float MasterVolume { get; private set; }
    // BGM 볼륨 프로퍼티 (0~1)
    public float BgmVolume    { get; private set; }
    // SFX 볼륨 프로퍼티 (0~1)
    public float SfxVolume    { get; private set; }

    // BGM 재생용 AudioSource 참조
    AudioSource bgmSource;

    #endregion

    #region 초기화

    // 저장된 볼륨 값을 불러와 초기 적용
    protected override void Awake()
    {
        base.Awake();
        MasterVolume = PlayerPrefs.GetFloat(KEY_MASTER, 1f);
        BgmVolume    = PlayerPrefs.GetFloat(KEY_BGM,    1f);
        SfxVolume    = PlayerPrefs.GetFloat(KEY_SFX,    1f);
        ApplyMaster();
    }

    #endregion

    #region 볼륨 설정

    // 마스터 볼륨 설정 및 저장
    public void SetMaster(float v)
    {
        MasterVolume = v;
        PlayerPrefs.SetFloat(KEY_MASTER, v);
        ApplyMaster();
    }

    // BGM 볼륨 설정 및 저장
    public void SetBgm(float v)
    {
        BgmVolume = v;
        PlayerPrefs.SetFloat(KEY_BGM, v);
        ApplyBgm();
    }

    // SFX 볼륨 설정 및 저장
    public void SetSfx(float v)
    {
        SfxVolume = v;
        PlayerPrefs.SetFloat(KEY_SFX, v);
    }

    #endregion

    #region BGM 관리

    // BGM AudioSource를 등록하고 볼륨을 즉시 적용
    public void RegisterBgmSource(AudioSource src)
    {
        bgmSource = src;
        ApplyBgm();
    }

    #endregion

    #region SFX 재생

    // 효과음 재생 (SFX 볼륨 적용)
    public void PlaySfx(AudioSource src, AudioClip clip)
    {
        if (src == null || clip == null) return;
        src.PlayOneShot(clip, SfxVolume * MasterVolume);
    }

    #endregion

    #region 내부 볼륨 적용

    // 마스터 볼륨을 AudioListener에 적용
    void ApplyMaster() => AudioListener.volume = MasterVolume;

    // BGM AudioSource에 볼륨 적용
    void ApplyBgm()
    {
        if (bgmSource != null)
            bgmSource.volume = BgmVolume * MasterVolume;
    }

    #endregion
}
