using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Optional Mixer")]
    public AudioMixer mixer;
    public string musicMixerParam = "MusicVol";
    public string sfxMixerParam = "SFXVol";

    [Header("SFX Clips")]
    public AudioClip flapClip;
    public AudioClip hitClip;
    public AudioClip gameOverClip;
    public AudioClip scoreClip;
    public AudioClip clickClip;

    [Header("Music")]
    public AudioClip levelMusic;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        
        SetMusicVolume(SaveSystem.Data.musicVolume);
        SetSfxVolume(SaveSystem.Data.sfxVolume);

        if (levelMusic != null) PlayMusic(levelMusic);
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null || musicSource == null) return;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayFlap()     => PlaySfx(flapClip);
    public void PlayHit()      => PlaySfx(hitClip);
    public void PlayGameOver() => PlaySfx(gameOverClip);
    public void PlayScore()    => PlaySfx(scoreClip);
    public void PlayClick()    => PlaySfx(clickClip);

    
    public void SetMusicVolume(float v)
    {
        v = Mathf.Clamp01(v);
        SaveSystem.Data.musicVolume = v;
        SaveSystem.Save();

        if (musicSource != null) musicSource.volume = v;
        if (mixer != null && !string.IsNullOrEmpty(musicMixerParam))
            mixer.SetFloat(musicMixerParam, LinearToDb(v));
    }

    public void SetSfxVolume(float v)
    {
        v = Mathf.Clamp01(v);
        SaveSystem.Data.sfxVolume = v;
        SaveSystem.Save();

        if (sfxSource != null) sfxSource.volume = v;
        if (mixer != null && !string.IsNullOrEmpty(sfxMixerParam))
            mixer.SetFloat(sfxMixerParam, LinearToDb(v));
    }

    static float LinearToDb(float v) => v <= 0f ? -80f : Mathf.Log10(v) * 20f;
}


[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    public enum Channel { Music, Sfx }
    public Channel channel = Channel.Music;

    Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();

       
        slider.value = (channel == Channel.Music)
            ? SaveSystem.Data.musicVolume
            : SaveSystem.Data.sfxVolume;

        slider.onValueChanged.AddListener(OnChanged);
    }

    void OnChanged(float v)
    {
        if (AudioManager.Instance == null) return;
        if (channel == Channel.Music) AudioManager.Instance.SetMusicVolume(v);
        else                          AudioManager.Instance.SetSfxVolume(v);
    }
}


public class UIClickSound : MonoBehaviour
{
    void Start()
    {
        var btn = GetComponent<Button>();
        if (btn != null) btn.onClick.AddListener(() => AudioManager.Instance?.PlayClick());
    }
}
