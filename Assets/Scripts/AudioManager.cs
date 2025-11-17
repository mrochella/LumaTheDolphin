using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip defaultBGM;

    public float BGMVolume = 1.0f;

    private void Awake()
    {
        if (instance == null) { instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
        PlayBGM(defaultBGM);
    }

    public void PlayBGM(AudioClip clip, float volume = 1.0f)
    {
        musicSource.volume = BGMVolume;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void Play(AudioClip clip, float volumeScale = 1.0f)
    {
        sfxSource.PlayOneShot(clip, volumeScale);
    }
}