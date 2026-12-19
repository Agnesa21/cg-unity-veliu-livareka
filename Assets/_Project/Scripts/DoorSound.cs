using UnityEngine;

/// Plays the door creak (3D sound) whenever the door starts opening or closing.
/// It watches the "Open" bool of the door's Animator.
[RequireComponent(typeof(Animator))]
public class DoorSound : MonoBehaviour
{
    Animator anim;
    AudioSource source;
    bool wasOpen;

    void Start()
    {
        anim = GetComponent<Animator>();
        source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 1f;       // 3D: comes from the door
        source.minDistance = 2f;
        source.maxDistance = 25f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.playOnAwake = false;
    }

    void Update()
    {
        bool isOpen = anim.GetBool("Open");
        if (isOpen != wasOpen && MuseumAudio.Instance != null && MuseumAudio.Instance.door != null)
        {
            source.pitch = isOpen ? 1f : 0.9f;   // closing sounds a little lower
            source.PlayOneShot(MuseumAudio.Instance.door, MuseumAudio.Instance.effectsVolume);
        }
        wasOpen = isOpen;
    }
}
