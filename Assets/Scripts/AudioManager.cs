using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip mainTheme;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip playerAttack;
    public AudioClip spiderHit;
    public AudioClip charHit;
    public AudioClip collectCrystal;

    void Awake()
    {

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            PlayMusic();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic()
    {
        musicSource.clip = mainTheme;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void RestartMusic()
    {
        if (musicSource != null && mainTheme != null)
        {
            musicSource.clip = mainTheme;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.Stop(); // stop previous sound
        sfxSource.PlayOneShot(clip, 0.6f); 
    }
}