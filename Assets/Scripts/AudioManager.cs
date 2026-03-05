using UnityEngine;

public class AudioManager : MonoBehaviour
{

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField][Range(0f, 1f)] private float musicVolume = 0.5f;

    [SerializeField] private AudioClip buttonClickSFX;

    [SerializeField] private AudioClip deletePieceSFX;
    [SerializeField] private AudioClip pickupPieceSFX;
    [SerializeField] private AudioClip dropPieceSFX;

    [SerializeField] private AudioClip takeDamageSFX;
    [SerializeField] private AudioClip blockDamageSFX;
    [SerializeField] private AudioClip attackSFX;

    [SerializeField][Range(0f, 1f)] private float sfxVolume = 0.7f;


    public static AudioManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }

    void Start()
    {
        PlayMusic();
    }

    #region Music Control

    public void PlayMusic()
    {
        if (backgroundMusic != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
            Debug.Log("[AudioManager] Música de fondo iniciada");
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }

    public void ResumeMusic()
    {
        musicSource.UnPause();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }

    #endregion

    #region Sound Effects

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
        else
        {
            Debug.LogWarning($"[AudioManager] AudioClip no asignado");
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSFX);
    }

    public void PlayDeletePiece()
    {
        PlaySFX(deletePieceSFX);
    }

    public void PlayPickupPiece()
    {
        PlaySFX(pickupPieceSFX);
    }

    public void PlayDropPiece()
    {
        PlaySFX(dropPieceSFX);
    }

    public void PlayTakeDamage()
    {
        PlaySFX(takeDamageSFX);
    }

    public void PlayBlockDamage()
    {
        PlaySFX(blockDamageSFX);
    }

    public void PlayAttack()
    {
        PlaySFX(attackSFX);
    }
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;
    }

    #endregion

    #region Volume Control

    public float GetMusicVolume()
    {
        return musicVolume;
    }

    public float GetSFXVolume()
    {
        return sfxVolume;
    }

    #endregion
}