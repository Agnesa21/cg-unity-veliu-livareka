using UnityEngine;

/// Reacts to physics collision events: every time the ball hits something hard enough,
/// it changes to a random bright colour.
public class ImpactFlash : MonoBehaviour
{
    [SerializeField] private float minimumImpactSpeed = 0.5f;

    private Renderer ballRenderer;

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
    }
}
