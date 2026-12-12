using UnityEngine;

/// Moves (floats up and down), rotates and scales (pulses) an object every frame.
public class PulseAndFloat : MonoBehaviour
{
    [SerializeField] private float floatHeight = 0.3f;   // how far it moves up and down
    [SerializeField] private float rotateSpeed = 45f;    // degrees per second
    [SerializeField] private float pulseAmount = 0.15f;  // 0.15 = grows/shrinks by 15%

    private Vector3 startPosition;
    private Vector3 startScale;
    private float time;

    private void Start()
    {
        // Remember the starting values (in local space, relative to the parent)
        startPosition = transform.localPosition;
        startScale = transform.localScale;
    }

    private void Update()
    {
        time += Time.deltaTime;
        transform.localPosition = startPosition + Vector3.up * Mathf.Sin(time) * floatHeight;   // move
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);                             // rotate
        transform.localScale = startScale * (1f + Mathf.Sin(time * 2f) * pulseAmount);           // scale
    }
}
