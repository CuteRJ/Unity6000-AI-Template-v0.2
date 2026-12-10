
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioMgr : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("背景音樂設定")]
    public AudioClip menuBGM;
    public AudioClip gameBGM;

    private void Awake()
    {
        if (GameDB.Audio == null)
        {
            GameDB.Audio = this;
            audioSource = GetComponent<AudioSource>();
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "S0")
        {
            PlayBGM(menuBGM);
        }
        else if (scene.name == "S1")
        {
            PlayBGM(gameBGM);
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null)
            return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void StopBGM()
    {
        audioSource.Stop();
    }
    public void Play(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
    }
}

