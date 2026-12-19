using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Start / pause menu, built entirely in code (Unity UI + TextMeshPro).
/// At launch: title, Start, Controls, Quit. During play, Esc opens it again as a
/// pause menu with Resume, Restart, Controls and Quit. While the menu is open the game
/// is paused (Time.timeScale = 0), the mouse is free and gameplay input is switched off.
public class StartMenu : MonoBehaviour
{
    static bool hasStarted;   // survives Restart, so a restart goes straight into the game

    GameObject menuRoot, controlsPanel, hint, restartButton;
    TextMeshProUGUI startLabel;
    readonly List<Behaviour> gameplay = new List<Behaviour>();
    bool isOpen;
    int lockCursorFrames;

    const string ControlsText =
        "<b>CONTROLS</b>\n\n" +
        "<b>W A S D</b>   walk\n" +
        "<b>Shift</b>   run\n" +
        "<b>Mouse</b>   look around\n" +
        "<b>Left click</b>   show exhibit info\n" +
        "<b>V</b>   first / third person view\n" +
        "<b>M</b>   map view (top-down)\n" +
        "<b>T</b>   guided tour (camera on a curve)\n" +
        "<b>Esc</b>   open this menu";

    void Awake()
    {
        EnsureEventSystem();
        BuildUI();
    }

    IEnumerator Start()
    {
        yield return null;   // let every other script run its Start first
        gameplay.AddRange(FindObjectsByType<PlayerController>(FindObjectsSortMode.None));
        gameplay.AddRange(FindObjectsByType<ExhibitSelector>(FindObjectsSortMode.None));
        gameplay.AddRange(FindObjectsByType<CameraModeSwitcher>(FindObjectsSortMode.None));
        gameplay.AddRange(FindObjectsByType<GuidedTour>(FindObjectsSortMode.None));
        gameplay.AddRange(FindObjectsByType<ThirdPersonView>(FindObjectsSortMode.None));

        if (hasStarted) CloseMenu();
        else OpenMenu();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!isOpen) OpenMenu();
            else if (hasStarted) CloseMenu();
        }

        // lock the mouse a couple of frames after closing, so nothing else unlocks it again
        if (lockCursorFrames > 0 && --lockCursorFrames == 0)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // ---------------- menu actions ----------------
    public void OpenMenu()
    {
        isOpen = true;
        menuRoot.SetActive(true);
        hint.SetActive(false);
        controlsPanel.SetActive(!hasStarted);   // show the controls straight away the first time
        startLabel.text = hasStarted ? "Resume" : "Start";
        restartButton.SetActive(hasStarted);
        Time.timeScale = 0f;
        foreach (Behaviour b in gameplay) if (b != null) b.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        lockCursorFrames = 0;
    }

    public void CloseMenu()
    {
        isOpen = false;
        hasStarted = true;
        menuRoot.SetActive(false);
        hint.SetActive(true);
        Time.timeScale = 1f;
        foreach (Behaviour b in gameplay) if (b != null) b.enabled = true;
        lockCursorFrames = 2;
    }

    void ToggleControls() => controlsPanel.SetActive(!controlsPanel.activeSelf);

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------------- UI construction ----------------
    void BuildUI()
    {
        GameObject canvasGO = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;   // above the exhibit info panel
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // full-screen dark background
        menuRoot = Box(canvasGO.transform, "Menu", new Color(0.02f, 0.03f, 0.06f, 0.82f));
        Stretch(menuRoot.GetComponent<RectTransform>());

        Label(menuRoot.transform, "3D Virtual Museum", 96, new Vector2(-330, 330), new Vector2(1100, 130), FontStyles.Bold);
        Label(menuRoot.transform, "Computer Graphics project  ·  Arta Livareka & Agnesa Veliu", 30,
              new Vector2(-330, 250), new Vector2(1100, 50), FontStyles.Normal, new Color(0.75f, 0.85f, 1f));

        startLabel = MakeButton(menuRoot.transform, "Start", new Vector2(-330, 110), CloseMenu);
        MakeButton(menuRoot.transform, "Controls", new Vector2(-330, -5), ToggleControls);
        restartButton = MakeButton(menuRoot.transform, "Restart", new Vector2(-330, -120), Restart).transform.parent.gameObject;
        GameObject quit = MakeButton(menuRoot.transform, "Quit", new Vector2(-330, -235), Quit).transform.parent.gameObject;
        if (Application.platform == RuntimePlatform.WebGLPlayer) quit.SetActive(false);  // browsers can't quit

        // controls panel on the right
        controlsPanel = Box(menuRoot.transform, "ControlsPanel", new Color(1f, 1f, 1f, 0.08f));
        RectTransform cp = controlsPanel.GetComponent<RectTransform>();
        cp.sizeDelta = new Vector2(620, 560);
        cp.anchoredPosition = new Vector2(480, 0);
        TextMeshProUGUI ct = Label(controlsPanel.transform, ControlsText, 32, Vector2.zero, new Vector2(540, 500), FontStyles.Normal);
        ct.alignment = TextAlignmentOptions.Left;
        ct.lineSpacing = 12;

        // small hint while playing
        hint = Label(canvasGO.transform, "Esc  –  Menu", 24, Vector2.zero, new Vector2(300, 40), FontStyles.Normal,
                     new Color(1f, 1f, 1f, 0.6f)).gameObject;
        RectTransform h = hint.GetComponent<RectTransform>();
        h.anchorMin = h.anchorMax = h.pivot = new Vector2(1f, 1f);
        h.anchoredPosition = new Vector2(-20, -15);
        hint.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Right;
    }

    static GameObject Box(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static TextMeshProUGUI Label(Transform parent, string text, float size, Vector2 pos, Vector2 box,
                                 FontStyles style, Color? color = null)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = box;
        rt.anchoredPosition = pos;
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.fontStyle = style;
        t.color = color ?? Color.white;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    static TextMeshProUGUI MakeButton(Transform parent, string text, Vector2 pos, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = Box(parent, text + "Button", Color.white);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(380, 90);
        rt.anchoredPosition = pos;
        Button b = go.AddComponent<Button>();
        ColorBlock c = b.colors;
        c.normalColor = new Color(0.12f, 0.45f, 0.75f, 0.9f);
        c.highlightedColor = new Color(0.2f, 0.6f, 0.95f, 1f);
        c.pressedColor = new Color(0.08f, 0.3f, 0.55f, 1f);
        c.selectedColor = c.normalColor;
        b.colors = c;
        b.onClick.AddListener(MuseumAudio.PlayClick);   // click sound
        b.onClick.AddListener(onClick);
        return Label(go.transform, text, 40, Vector2.zero, rt.sizeDelta, FontStyles.Bold);
    }

    static void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }
}
