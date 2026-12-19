using UnityEngine;

/// Reacts to physics collision events: every time the ball hits something hard enough,
/// it changes to a random bright colour and plays a bounce sound (louder for harder hits).
public class ImpactFlash : MonoBehaviour
{
    [SerializeField] private float minimumImpactSpeed = 0.5f;

    private Renderer ballRenderer;
    private float lastSoundTime;

    private void Awake()
    {
        ballRenderer = GetComponent<Renderer>();
    }

    // Called by Unity's physics engine when this collider starts touching another collider
    private void OnCollisionEnter(Collision collision)
    {
        // relativeVelocity = how fast the two objects hit each other
        if (collision.relativeVelocity.magnitude < minimumImpactSpeed) return;

        ballRenderer.material.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);

        // 3D bounce sound at the contact point; volume grows with the impact speed
        if (Time.time - lastSoundTime > 0.08f && MuseumAudio.Instance != null)
        {
            lastSoundTime = Time.time;
            float volume = Mathf.Clamp01(collision.relativeVelocity.magnitude / 6f);
            MuseumAudio.PlayAt(MuseumAudio.Instance.bounce, collision.GetContact(0).point, volume);
        }
    }
}
