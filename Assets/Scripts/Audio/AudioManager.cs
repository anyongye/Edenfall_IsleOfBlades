
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance
    {
        get;
        private set;
    }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip combatMusic;
    public AudioClip bossMusic;

    [Header("Sound Effects")]
    public AudioClip bowShoot;
    public AudioClip bladeHit;
    public AudioClip staffCast;
    public AudioClip enemyHit;
    public AudioClip playerHit;
    public AudioClip dash;
    public AudioClip cardPlay;
    public AudioClip waveComplete;
    public AudioClip uiClick;
    public AudioClip victory;
    public AudioClip gameOver;

    [Header("Scene Music")]
    public AudioClip startingMusic;

    void Start()
    {
        PlayMusic(startingMusic);
    }

    [Header("Volume")]
    [Range(0f, 1f)]
    public float musicVolume = 0.35f;

    [Range(0f, 1f)]
    public float sfxVolume = 0.65f;

    private float lastEnemyHitTime =
        float.NegativeInfinity;

    void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        musicVolume = PlayerPrefs.GetFloat(
            "MusicVolume", 0.35f
        );

        sfxVolume = PlayerPrefs.GetFloat(
            "SFXVolume", 0.65f
        );

        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
            musicSource.loop = true;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);

        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }

        PlayerPrefs.SetFloat(
            "MusicVolume", musicVolume
        );
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }

        PlayerPrefs.SetFloat(
            "SFXVolume", sfxVolume
        );
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null)
            return;

        if (musicSource.clip == clip &&
            musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlaySFX(
        AudioClip clip,
        float volume = 1f)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(
            clip,
            Mathf.Clamp01(volume)
        );
    }

    public void PlayEnemyHit()
    {
        if (Time.unscaledTime -
            lastEnemyHitTime < 0.06f)
            return;

        lastEnemyHitTime = Time.unscaledTime;

        PlaySFX(enemyHit, 0.6f);
    }

    public void PlayUIClick()
    {
        PlaySFX(uiClick);
    }

    public void PlayVictory()
    {
        if (musicSource != null)
            musicSource.Stop();

        PlaySFX(victory);
    }

    public void PlayGameOver()
    {
        if (musicSource != null)
            musicSource.Stop();

        PlaySFX(gameOver);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
