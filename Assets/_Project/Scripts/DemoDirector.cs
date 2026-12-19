using System.Collections;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// Automatic demo for the project video (added only by "Museum > Record Demo Video" /
/// "Museum > Play Demo"). A cinematic camera visits every exhibit with a caption naming the
/// computer-graphics topic, and the character walks, runs and goes through the animated door.
public class DemoDirector : MonoBehaviour
{
    public static bool Finished;

    Camera demoCam, playerCam, mapCam;
    Transform player;
    CharacterController cc;
    StartMenu menu;
    GameObject captionBar;
    TextMeshProUGUI captionTitle, captionText;

    void Start()
    {
        Finished = false;
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        yield return null; yield return null; yield return null;   // let the other scripts start
        Setup();

        // 1. Start menu
        yield return WaitUnscaled(6f);
        if (menu != null) menu.CloseMenu();
        yield return null; yield return null;
        DisableGameplayInput();

        // 2. Overview
        Caption("3D Virtual Museum", "Unity 6.3 LTS · Universal Render Pipeline · Linear colour space · Arta Livareka & Agnesa Veliu");
        yield return CamMove(new Vector3(17f, 10f, 17f), new Vector3(-17f, 10f, 17f), Vector3.zero, Vector3.zero, 8f);

        // 3. Transformations
        Caption("Transformations", "Hierarchy SolarSystem → EarthOrbit → Earth → MoonOrbit → Moon: local rotations become world-space orbits. Objects move, rotate and scale every frame with Time.deltaTime.");
        Vector3 sun = new Vector3(0f, 2f, 10f);
        yield return CamMove(sun + new Vector3(-7f, 3f, -6f), sun + new Vector3(7f, 2.5f, -5f), sun, sun, 12f);

        // 4. Projection switch
        Caption("Projection", "Perspective player camera ↔ orthographic top-down map camera (key M).");
        UseDemoCam(false);
        if (playerCam) playerCam.enabled = false;
        if (mapCam) mapCam.enabled = true;
        yield return Wait(6f);
        if (mapCam) mapCam.enabled = false;
        if (playerCam) playerCam.enabled = true;

        // 5. Bézier tour
        Caption("Bézier curve + quaternions", "Guided tour (key T): own De Casteljau Bézier curve; the camera turns with Quaternion.LookRotation + Slerp (no gimbal lock).");
        yield return BezierTour(10f);

        // 6. Hologram shader
        Caption("Shading: own HLSL shader", "Hologram: Fresnel rim light, moving scanlines, additive transparency and emission (picked up by Bloom).");
        Vector3 holo = new Vector3(10f, 1.4f, 0f);
        yield return CamMove(holo + new Vector3(-3.5f, 0.6f, 2.5f), holo + new Vector3(-3.5f, 0.6f, -2.5f), holo, holo, 8f);

        // 7. Blinn-Phong
        Caption("Shading: own lighting model", "Marble sphere: Lambert diffuse + Blinn-Phong specular (N·L, N·H) with a normal map, lit by a real-time spot light.");
        Vector3 marble = new Vector3(-10f, 1f, 0f);
        yield return CamMove(marble + new Vector3(3.5f, 1f, 2.5f), marble + new Vector3(3.5f, 1f, -2.5f), marble, marble, 8f);

        // 8. Water + procedural texture
        Caption("Texture mapping", "Fountain: animated UVs (two scrolling layers) and a procedural fractal Perlin-noise texture generated in C#. Floor: PBR maps with 8×8 tiling.");
        Vector3 fountain = new Vector3(0f, 0.4f, -10f);
        yield return CamMove(fountain + new Vector3(-3f, 3f, 4f), fountain + new Vector3(3f, 2.5f, 4f), fountain, fountain, 8f);

        // 9. Procedural mesh
        Caption("Modeling: procedural mesh", "Torus knot built with the Mesh API: vertices, triangles, normals and UVs generated in code; the tube ripples every frame.");
        Vector3 knot = new Vector3(12f, 2.1f, -12f);
        yield return CamMove(knot + new Vector3(-4f, 0.8f, 2f), knot + new Vector3(-2f, 0.8f, 4f), knot, knot, 8f);

        // 10. Physics
        Caption("Physics simulation", "Rigidbodies fall by gravity, get a random impulse and bounce on the ramp; OnCollisionEnter changes their colour and plays a 3D sound.");
        Vector3 phys = new Vector3(10f, 1f, 12f);
        yield return CamMove(phys + new Vector3(-4.5f, 2f, -4f), phys + new Vector3(-3f, 1.5f, -4.5f), phys, phys, 10f);

        // 11. Particles
        Caption("Particle system", "Torch fire: cone emitter, colour and size over lifetime (yellow → orange → smoke) and an orange point light.");
        Vector3 torch = new Vector3(-12f, 2.1f, 12f);
        yield return CamMove(torch + new Vector3(2.5f, 0.3f, -2.5f), torch + new Vector3(3f, 0.5f, -1.5f), torch, torch, 6f);

        // 12. Character: walk, run, idle
        Caption("Rigged character + Animator", "1D blend tree Idle → Walk → Run driven by the real speed; our own third-person camera (WASD, Shift to run).");
        UseDemoCam(false);
        Teleport(new Vector3(-4f, 1.08f, 4f), 90f);
        yield return Wait(1f);
        yield return Walk(new Vector3(1f, 1.08f, 4f), 1.8f, 4f);
        yield return Walk(new Vector3(14f, 1.08f, 4f), 4.5f, 4f);
        yield return Wait(2f);

        // 13. Keyframed door + Blender model
        Caption("Keyframe animation", "Door: DoorOpen.anim with eased keyframes (slow start, small overshoot) in an Animator Closed → Open → Closing.");
        Teleport(new Vector3(-12f, 1.08f, -5f), 180f);
        yield return Wait(1f);
        yield return Walk(new Vector3(-12f, 1.08f, -13.5f), 1.8f, 6f);
        yield return Wait(1f);
        Teleport(new Vector3(-10f, 1.08f, -7f), 180f);   // out of the close-up

        // Blender model close-up
        Caption("Own Blender model", "Pedestal and golden vase modelled in Blender: UV-unwrapped, marble texture and PBR gold material, exported as FBX.");
        Vector3 vase = new Vector3(-15f, 1.3f, -16.5f);
        yield return CamMove(vase + new Vector3(-2.6f, 0.9f, 2.6f), vase + new Vector3(-1.2f, 0.5f, 3.0f), vase, vase + Vector3.down * 0.2f, 8f);

        // 14. Raycast selection
        Caption("Ray casting", "Physics.Raycast from the centre of the camera selects the exhibit and shows its information.");
        ShowInfoByRaycast();
        yield return Wait(6f);
        HideInfo();

        // 15. Rendering
        Caption("Rendering", "Directional, point and spot lights · baked lightmaps (Shadowmask) · light probes · reflection probe · occlusion culling · ACES, Bloom, Vignette, SMAA.");
        yield return CamMove(new Vector3(-17f, 9f, -17f), new Vector3(-17f, 9f, 2f), new Vector3(2f, 0f, 2f), new Vector3(4f, 0f, 6f), 9f);

        // 16. Menu
        UseDemoCam(false);
        Caption("Menu + audio", "Esc opens the menu (Resume, Controls, Restart, Quit). Background music and sound effects were synthesized by us.");
        if (menu != null) menu.OpenMenu();
        yield return WaitUnscaled(6f);

        Finished = true;
    }

    // ---------------- setup ----------------
    void Setup()
    {
        menu = FindFirstObjectByType<StartMenu>();
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null)
        {
            player = pc.transform;
            cc = pc.GetComponent<CharacterController>();
            playerCam = pc.GetComponentInChildren<Camera>();
        }
        GameObject map = GameObject.Find("MapCamera");
        if (map != null) mapCam = map.GetComponent<Camera>();

        GameObject camGO = new GameObject("DemoCamera");
        demoCam = camGO.AddComponent<Camera>();
        demoCam.depth = 50;
        demoCam.fieldOfView = 55f;
        demoCam.nearClipPlane = 0.1f;
        UniversalAdditionalCameraData data = demoCam.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        demoCam.enabled = false;

        BuildCaptionUI();
        captionBar.SetActive(false);
    }

    void DisableGameplayInput()
    {
        foreach (PlayerController p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None)) p.enabled = false;
        foreach (ExhibitSelector s in FindObjectsByType<ExhibitSelector>(FindObjectsSortMode.None)) s.enabled = false;
        foreach (CameraModeSwitcher c in FindObjectsByType<CameraModeSwitcher>(FindObjectsSortMode.None)) c.enabled = false;
        foreach (GuidedTour g in FindObjectsByType<GuidedTour>(FindObjectsSortMode.None)) g.enabled = false;
        Cursor.lockState = CursorLockMode.None;
    }

    void BuildCaptionUI()
    {
        GameObject canvasGO = new GameObject("DemoCaptions", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        captionBar = new GameObject("Bar", typeof(RectTransform), typeof(Image));
        captionBar.transform.SetParent(canvasGO.transform, false);
        captionBar.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
        RectTransform bar = captionBar.GetComponent<RectTransform>();
        bar.anchorMin = new Vector2(0f, 0f);
        bar.anchorMax = new Vector2(1f, 0f);
        bar.pivot = new Vector2(0.5f, 0f);
        bar.sizeDelta = new Vector2(0f, 170f);
        bar.anchoredPosition = Vector2.zero;

        captionTitle = Label(captionBar.transform, 44, FontStyles.Bold, new Vector2(0f, 110f), 60f, new Color(0.55f, 0.8f, 1f));
        captionText = Label(captionBar.transform, 30, FontStyles.Normal, new Vector2(0f, 45f), 90f, Color.white);
    }

    static TextMeshProUGUI Label(Transform parent, float size, FontStyles style, Vector2 pos, float height, Color color)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(-120f, height);
        rt.anchoredPosition = pos;
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.fontSize = size;
        t.fontStyle = style;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }

    void Caption(string title, string text)
    {
        captionBar.SetActive(true);
        captionTitle.text = title;
        captionText.text = text;
    }

    // ---------------- camera helpers ----------------
    void UseDemoCam(bool on)
    {
        demoCam.enabled = on;
    }

    IEnumerator CamMove(Vector3 fromPos, Vector3 toPos, Vector3 fromLook, Vector3 toLook, float seconds)
    {
        UseDemoCam(true);
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / seconds);
            Vector3 p = Vector3.Lerp(fromPos, toPos, k);
            Vector3 look = Vector3.Lerp(fromLook, toLook, k);
            demoCam.transform.SetPositionAndRotation(p, Quaternion.LookRotation(look - p, Vector3.up));
            yield return null;
        }
    }

    IEnumerator BezierTour(float seconds)
    {
        BezierCurve path = FindFirstObjectByType<BezierCurve>();
        if (path == null) yield break;
        UseDemoCam(true);
        Vector3 start = path.GetPoint(0f);
        demoCam.transform.SetPositionAndRotation(start, Quaternion.LookRotation(path.GetPoint(0.01f) - start));
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / seconds);
            Vector3 p = path.GetPoint(u);
            Vector3 ahead = path.GetPoint(Mathf.Min(u + 0.01f, 1f));
            demoCam.transform.position = p;
            if ((ahead - p).sqrMagnitude > 0.0001f)
                demoCam.transform.rotation = Quaternion.Slerp(demoCam.transform.rotation,
                    Quaternion.LookRotation(ahead - p, Vector3.up), 3f * Time.deltaTime);
            yield return null;
        }
    }

    // ---------------- character helpers ----------------
    void Teleport(Vector3 pos, float yaw)
    {
        if (player == null) return;
        cc.enabled = false;
        player.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
        cc.enabled = true;
    }

    IEnumerator Walk(Vector3 target, float speed, float maxSeconds)
    {
        if (player == null) yield break;
        float t = 0f;
        while (t < maxSeconds)
        {
            Vector3 d = target - player.position;
            d.y = 0f;
            if (d.magnitude < 0.25f) break;
            player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(d.normalized), 6f * Time.deltaTime);
            cc.Move((player.forward * speed + Vector3.down * 2f) * Time.deltaTime);
            t += Time.deltaTime;
            yield return null;
        }
    }

    // ---------------- exhibit info (same UI as the click selection) ----------------
    void ShowInfoByRaycast()
    {
        ExhibitSelector sel = FindFirstObjectByType<ExhibitSelector>(FindObjectsInactive.Include);
        Camera cam = demoCam.enabled ? demoCam : playerCam;
        if (sel == null || cam == null) return;
        ExhibitInfo info = null;
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 12f)) hit.collider.TryGetComponent(out info);
        if (info == null)
        {
            GameObject vase = GameObject.Find("PedestalVase");
            if (vase != null) info = vase.GetComponentInChildren<ExhibitInfo>();
        }
        if (info == null) return;

        BindingFlags f = BindingFlags.NonPublic | BindingFlags.Instance;
        var panel = typeof(ExhibitSelector).GetField("infoPanel", f)?.GetValue(sel) as GameObject;
        var title = typeof(ExhibitSelector).GetField("titleText", f)?.GetValue(sel) as TextMeshProUGUI;
        var desc = typeof(ExhibitSelector).GetField("descriptionText", f)?.GetValue(sel) as TextMeshProUGUI;
        if (title) title.text = info.title;
        if (desc) desc.text = info.description;
        if (panel) panel.SetActive(true);
    }

    void HideInfo()
    {
        ExhibitSelector sel = FindFirstObjectByType<ExhibitSelector>(FindObjectsInactive.Include);
        if (sel == null) return;
        var panel = typeof(ExhibitSelector).GetField("infoPanel", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(sel) as GameObject;
        if (panel) panel.SetActive(false);
    }

    // ---------------- waits ----------------
    static IEnumerator Wait(float seconds)
    {
        float t = 0f;
        while (t < seconds) { t += Time.deltaTime; yield return null; }
    }

    // counts video frames (the recorder captures at a fixed 30 fps), works while the game is paused
    static IEnumerator WaitUnscaled(float seconds)
    {
        int frames = Mathf.RoundToInt(seconds * 30f);
        for (int i = 0; i < frames; i++) yield return null;
    }
}
