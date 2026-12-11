using UnityEngine;
using UnityEngine.InputSystem;

/// Press T to start or stop a guided tour: a camera flies along a Bézier curve
/// and smoothly turns (with quaternions) to face the direction it is moving in.
public class GuidedTour : MonoBehaviour
{
    [SerializeField] private BezierCurve path;
    [SerializeField] private Camera tourCamera;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerController playerController;   // walking is turned off during the tour
    [SerializeField] private float duration = 15f;                // seconds to travel the whole path
    [SerializeField] private float turnSpeed = 3f;                // how fast the camera turns

    private float t;          // position on the curve, from 0 (start) to 1 (end)
    private bool isTouring;

    private void Start()
    {
        SetTouring(false);
    }

    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
            SetTouring(!isTouring);

        if (!isTouring) return;

        // Move along the curve; deltaTime keeps the speed the same at any frame rate
        t += Time.deltaTime / duration;
        if (t >= 1f)
        {
            SetTouring(false);   // tour finished -> back to walking
            return;
        }

        Vector3 position = path.GetPoint(t);
        Vector3 pointAhead = path.GetPoint(Mathf.Min(t + 0.01f, 1f));
        tourCamera.transform.position = position;

        // Direction of travel = small step ahead on the curve minus the current point
        Vector3 direction = pointAhead - position;
        if (direction.sqrMagnitude > 0.0001f)
        {
            // LookRotation builds a rotation that looks along "direction".
            // Slerp blends from the current rotation towards it, so turning is smooth.
            // Quaternions avoid gimbal lock, which can happen with Euler angles.
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            tourCamera.transform.rotation = Quaternion.Slerp(
                tourCamera.transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    private void SetTouring(bool touring)
    {
        isTouring = touring;

        if (touring)
        {
            // Start at the beginning of the curve, already looking along it
            t = 0f;
            Vector3 start = path.GetPoint(0f);
            tourCamera.transform.position = start;
            tourCamera.transform.rotation = Quaternion.LookRotation(path.GetPoint(0.01f) - start, Vector3.up);
        }

        tourCamera.enabled = touring;
        playerCamera.enabled = !touring;
        playerController.enabled = !touring;
    }
}
