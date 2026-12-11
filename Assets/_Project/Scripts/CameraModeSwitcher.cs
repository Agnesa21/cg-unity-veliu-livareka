using UnityEngine;
using UnityEngine.InputSystem;

/// Press M to switch between the first-person (perspective) camera
/// and the top-down map (orthographic) camera.
public class CameraModeSwitcher : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;   // perspective projection
    [SerializeField] private Camera mapCamera;      // orthographic projection

    private void Start()
    {
        ShowMap(false);
    }

    private void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
            ShowMap(!mapCamera.enabled);
    }

    private void ShowMap(bool showMap)
    {
        mapCamera.enabled = showMap;
        playerCamera.enabled = !showMap;
    }
}
