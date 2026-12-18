using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

/// Makes the visitor a visible, animated character.
/// Press V to switch between third-person (camera behind her) and first-person view.
/// The character uses the same Idle/Walk/Run blend tree: its "Speed" parameter is
/// the player's real horizontal speed, so walking (WASD) and running (Shift) blend smoothly.
/// The third-person camera orbits around the head and is pulled closer when a wall is
/// in the way (sphere cast), so it never goes through walls or the floor.
[RequireComponent(typeof(CharacterController))]
public class ThirdPersonView : MonoBehaviour
{
    public GameObject avatarPrefab;                     // the character model (FBX)
    public RuntimeAnimatorController avatarController;  // Idle/Walk/Run blend tree
    public Transform cameraTransform;                   // the Main Camera (child of Player)
    public bool startInThirdPerson = true;
    public float distance = 3f;        // how far behind the head
    public float heightOffset = 0.4f;  // a little above the head
    public float shoulderOffset = 0.7f; // over the right shoulder, so she does not cover the crosshair
    public float cameraRadius = 0.2f;  // size of the wall check

    CharacterController controller;
    Animator anim;
    Renderer[] avatarRenderers;
    Vector3 eyeLocalPos;
    bool thirdPerson;
    float animSpeed;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraTransform = cam.transform;
        }
        eyeLocalPos = cameraTransform.localPosition;

        // The player is on the "Ignore Raycast" layer, so neither the camera wall check
        // nor the exhibit click ray hits the player's own body.
        SetLayer(transform, 2);

        if (avatarPrefab != null)
        {
            GameObject avatar = Instantiate(avatarPrefab, transform);
            avatar.name = "Avatar";
            // put the feet at the bottom of the CharacterController capsule
            avatar.transform.localPosition = controller.center - Vector3.up * controller.height * 0.5f;
            avatar.transform.localRotation = Quaternion.identity;
            foreach (Collider c in avatar.GetComponentsInChildren<Collider>()) Destroy(c);

            anim = avatar.GetComponentInChildren<Animator>();
            if (anim == null) anim = avatar.AddComponent<Animator>();
            anim.runtimeAnimatorController = avatarController;
            anim.applyRootMotion = false;   // the CharacterController moves her, not the animation

            avatarRenderers = avatar.GetComponentsInChildren<Renderer>();
            SetLayer(avatar.transform, 2);
        }

        SetThirdPerson(startInThirdPerson);
    }

    void Update()
    {
        if (Keyboard.current.vKey.wasPressedThisFrame)
            SetThirdPerson(!thirdPerson);

        if (anim != null)
        {
            Vector3 v = controller.velocity;
            v.y = 0f;
            animSpeed = Mathf.Lerp(animSpeed, v.magnitude, 10f * Time.deltaTime);
            anim.SetFloat("Speed", animSpeed);   // drives the blend tree
        }
    }

    void LateUpdate()
    {
        if (!thirdPerson) return;

        // orbit around the head using the same look rotation the mouse controls
        Vector3 pivot = transform.TransformPoint(eyeLocalPos);
        Quaternion look = transform.rotation * cameraTransform.localRotation;
        Vector3 back = look * new Vector3(shoulderOffset, heightOffset, -distance);
        float d = back.magnitude;
        Vector3 dir = back / d;

        // pull the camera in front of walls / floor
        if (Physics.SphereCast(pivot, cameraRadius, dir, out RaycastHit hit, d, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            d = Mathf.Max(0.3f, hit.distance);

        cameraTransform.position = pivot + dir * d;

        // if something pushes the camera right up to her, hide the body (keep the shadow)
        SetBodyVisible(d > 1.2f);
    }

    void SetThirdPerson(bool on)
    {
        thirdPerson = on;
        if (!on) cameraTransform.localPosition = eyeLocalPos;

        // in first person the body is hidden but still casts a shadow
        SetBodyVisible(on);
    }

    bool bodyVisible = true;
    void SetBodyVisible(bool visible)
    {
        if (avatarRenderers == null || visible == bodyVisible) return;
        bodyVisible = visible;
        foreach (Renderer r in avatarRenderers)
            r.shadowCastingMode = visible ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly;
    }

    static void SetLayer(Transform t, int layer)
    {
        t.gameObject.layer = layer;
        foreach (Transform child in t) SetLayer(child, layer);
    }
}
