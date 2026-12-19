using UnityEngine;

/// Plays the background music (looping, 2D) and offers small helpers for sound effects.
/// All audio was synthesized by us in code (see Assets/_Project/Audio).
public class MuseumAudio : MonoBehaviour
{
    public static MuseumAudio Instance { get; private set; }

    public AudioClip music;
    public AudioClip click;
    public AudioClip door;
    public AudioClip bounce;
    [Range(0f, 1f)] public float musicVolume = 0.35f;
    [Range(0f, 1f)] public float effectsVolume = 0.8f;

    AudioSource musicSource;
    AudioSource uiSource;

    void Awake()
    {
        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.spatialBlend = 0f;   // 2D: same volume everywhere
        musicSource.playOnAwake = false;
        if (music != null) musicSource.Play();

        uiSource = gameObject.AddComponent<AudioSource>();
        uiSource.spatialBlend = 0f;
        uiSource.playOnAwake = false;
    }

    /// Menu button click (2D).
    public static void PlayClick()
    {
        if (Instance != null && Instance.click != null)
            Instance.uiSource.PlayOneShot(Instance.click, Instance.effectsVolume);
    }

    /// 3D sound at a position in the world: louder when the player is closer.
    public static void PlayAt(AudioClip clip, Vector3 position, float volume)
    {
        if (Instance != null && clip != null)
            AudioSource.PlayClipAtPoint(clip, position, volume * Instance.effectsVolume);
    }
}
