using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;


public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    [SerializeField] private AudioSource soundObject;

    private void Awake()
    {
        // Check if an instance already exists
        if (instance != null && instance != this)
        {
            // If another instance exists, destroy this one
            Destroy(this.gameObject);
        }
        else
        {
            // If no instance exists, set this as the instance
            instance = this;
            // Optional: keep the object alive when loading new scenes
            DontDestroyOnLoad(this.gameObject);
        }
    }

    public void PlaySFX(AudioClip clip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundObject, spawnTransform.position, Quaternion.identity);
        audioSource.tag = "SFX";

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();

        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }

    public void PlayRandomSFX(AudioClip[] clip, Transform spawnTransform, float volume)
    {
        int rand = Random.Range(0, clip.Length);
        AudioSource audioSource = Instantiate(soundObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = clip[rand];
        audioSource.volume = volume;
        audioSource.Play();

        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }

    public void PlayMusic(AudioClip clip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundObject, spawnTransform.position, Quaternion.identity);
        audioSource.tag = "Music";

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();
        audioSource.loop = true;
    }

    public void StopAllMusic()
    {
        GameObject[] music = GameObject.FindGameObjectsWithTag("Music");

        foreach (GameObject obj in music)
        {
            Destroy(obj);
        }
    }
    public void StopAllSFX()
    {
        GameObject[] sfx = GameObject.FindGameObjectsWithTag("SFX");

        foreach (GameObject obj in sfx)
        {
            Destroy(obj);
        }
    }

    public void PauseAllMusic()
    {
        GameObject[] music = GameObject.FindGameObjectsWithTag("Music");

        foreach (GameObject obj in music)
        {
            obj.GetComponent<AudioSource>().Pause();
        }
    }

    public void PlayAllMusic()
    {
        GameObject[] music = GameObject.FindGameObjectsWithTag("Music");

        foreach (GameObject obj in music)
        {
            obj.GetComponent<AudioSource>().Play();
        }
    }

}
