using UnityEngine;

/// Rotates this object around its own axis. Children rotate with it,
/// which makes them orbit (local space vs world space).
public class Spinner : MonoBehaviour
{
    [SerializeField] private Vector3 degreesPerSecond = new Vector3(0f, 30f, 0f);

    private void Update()
    {
        // deltaTime = seconds since the last frame, so the speed is the same at any FPS
        transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
    }
}
