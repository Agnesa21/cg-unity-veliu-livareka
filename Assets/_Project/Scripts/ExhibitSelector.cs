using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// Shoots a ray from the centre of the camera when the player clicks.
/// If the ray hits an object with ExhibitInfo, its information is shown.
public class ExhibitSelector : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private float maxDistance = 6f;   // how far the visitor can "reach"

    private void Start()
    {
        infoPanel.SetActive(false);
    }

    private void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        // Ray from the middle of the screen (0.5, 0.5 in viewport space) into the scene
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance) &&
            hit.collider.TryGetComponent(out ExhibitInfo exhibit))
        {
            titleText.text = exhibit.title;
            descriptionText.text = exhibit.description;
            infoPanel.SetActive(true);
        }
        else
        {
            infoPanel.SetActive(false);   // clicked on nothing -> hide the panel
        }
    }
}
