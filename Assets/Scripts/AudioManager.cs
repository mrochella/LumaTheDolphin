using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip defaultBGM;

    public float BGMVolume = 1.0f;
    [SerializeField] private bool isSceneAudioManager = false;

    private void Awake()
    {
        if (instance == null) 
        { 
            instance = this; 
             if (!isSceneAudioManager) DontDestroyOnLoad(gameObject);
        }
       else if (instance != this)
        {
            if (isSceneAudioManager)
            {
                Destroy(instance.gameObject);
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        if(defaultBGM != null) PlayBGM(defaultBGM);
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