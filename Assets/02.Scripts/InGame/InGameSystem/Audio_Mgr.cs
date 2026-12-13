using UnityEngine;

// 인게임 BGM과 SFX 재생을 담당하는 오디오 매니저
public class Audio_Mgr : MonoBehaviour
{
    #region 필드

    [Header("BGM")]
    // BGM 오디오 클립
    public AudioClip bgmClip;
    // BGM 볼륨
    public float bgmVolume;
    // BGM 재생용 AudioSource
    AudioSource bgmPlayer;
    // BGM 하이패스 필터 (레벨업 연출용)
    AudioHighPassFilter bgmEffect;

    [Header("SFX")]
    // SFX 오디오 클립 배열 (열거형 인덱스 순서 대응)
    public AudioClip[] sfxClip;
    // SFX 볼륨
    public float sfxVolume;
    // SFX 채널 수
    public int channels;
    // SFX 재생용 AudioSource 채널 배열
    AudioSource[] sfxPlayer;
    // 현재 재생 중인 채널 인덱스
    int channelIndex;

    // SFX 종류 열거형
    public enum Sfx { Dead, Hit, LevelUp = 3, Lose, Melee, Range = 7, Select, Win }

    // 싱글톤 인스턴스
    public static Audio_Mgr inst;

    #endregion

    #region 초기화

    // 싱글톤 설정 및 BGM·SFX 플레이어 초기화
    private void Awake()
    {
        inst = this;
        Init();
    }

    // BGM 플레이어와 SFX 채널 오브젝트를 생성·초기화
    void Init()
    {
        // BGM 플레이어 초기화
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.parent = transform;
        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.loop = true;
        bgmPlayer.volume = bgmVolume;
        bgmPlayer.clip = bgmClip;
        bgmEffect = Camera.main.GetComponent<AudioHighPassFilter>();

        // SFX 플레이어 초기화
        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.parent = transform;
        sfxPlayer = new AudioSource[channels];

        for (int i = 0; i < sfxPlayer.Length; i++)
        {
            sfxPlayer[i] = sfxObject.AddComponent<AudioSource>();
            sfxPlayer[i].playOnAwake = false;
            sfxPlayer[i].bypassListenerEffects = true;
            sfxPlayer[i].volume = sfxVolume;
        }
    }

    #endregion

    #region BGM 제어

    // BGM 재생 또는 정지
    public void PlayBgm(bool isPlay)
    {
        if (isPlay)
        {
            bgmPlayer.Play();
        }
        else
        {
            bgmPlayer.Stop();
        }
    }

    // BGM 하이패스 필터 활성화/비활성화 (레벨업 연출 시 사용)
    public void EffectBgm(bool isPlay)
    {
        bgmEffect.enabled = isPlay;
    }

    #endregion

    #region SFX 재생

    // 비어 있는 채널을 찾아 SFX를 재생
    public void PlaySfx(Sfx sfx)
    {
        for (int i = 0; i < sfxPlayer.Length; i++)
        {
            int loopIndex = (i + channelIndex) % sfxPlayer.Length;

            if (sfxPlayer[loopIndex].isPlaying)
                continue;

            int ranIndex = 0;
            if (sfx == Sfx.Hit || sfx == Sfx.Melee)
            {
                ranIndex = Random.Range(0, 2);
            }
            channelIndex = loopIndex;
            sfxPlayer[loopIndex].clip = sfxClip[(int)sfx + ranIndex];
            sfxPlayer[loopIndex].Play();
            break;
        }
    }

    #endregion
}
