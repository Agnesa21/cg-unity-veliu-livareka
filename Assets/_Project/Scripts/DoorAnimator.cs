using UnityEngine;

// Keyframed door animation with easing.
// The door panel hangs on a "Hinge" transform. When the player comes closer than
// triggerDistance, the door opens; when they walk away it closes again.
// The motion is driven by an AnimationCurve made of keyframes (editable in the
// Inspector): it starts slowly (ease-in), overshoots a little and settles (ease-out).
public class DoorAnimator : MonoBehaviour
{
    [Header("Parts")]
    public Transform hinge;            // pivot the door rotates around (Y axis)
    public Transform player;           // found automatically by name "Player" if empty

    [Header("Animation")]
    public float openAngle = 100f;     // degrees when fully open
    public float duration = 1.2f;      // seconds for a full open / close
    public float triggerDistance = 3f; // how close the player must be

    // Keyframes: time 0..1 -> progress 0..1 (with a small overshoot at 0.75)
    public AnimationCurve easing = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(0.75f, 1.08f, 0.6f, 0f),
        new Keyframe(1f, 1f, 0f, 0f));

    float t;   // normalized animation time 0 (closed) .. 1 (open)

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }
        if (hinge == null)
        {
            Transform h = transform.Find("Hinge");
            if (h != null) hinge = h;
        }
    }

    void Update()
    {
        if (hinge == null) return;

        bool wantOpen = false;
        if (player != null)
        {
            Vector3 d = player.position - transform.position;
            d.y = 0f;
            wantOpen = d.magnitude < triggerDistance;
        }

        // advance or rewind the animation time
        float step = Time.deltaTime / Mathf.Max(0.01f, duration);
        t = Mathf.Clamp01(t + (wantOpen ? step : -step));

        // sample the keyframed curve and apply as a rotation around the hinge
        float angle = openAngle * easing.Evaluate(t);
        hinge.localRotation = Quaternion.Euler(0f, angle, 0f);
    }

    // Right-click the component header (or its ⋮ menu) -> "Build Door"
    // to create the frame, hinge and door panel as children in the editor.
    [ContextMenu("Build Door")]
    void BuildDoor()
    {
        MakeCube("PostLeft", transform, new Vector3(-0.7f, 1.3f, 0f), new Vector3(0.2f, 2.6f, 0.3f));
        MakeCube("PostRight", transform, new Vector3(0.7f, 1.3f, 0f), new Vector3(0.2f, 2.6f, 0.3f));
        MakeCube("Lintel", transform, new Vector3(0f, 2.7f, 0f), new Vector3(1.6f, 0.2f, 0.3f));

        GameObject h = new GameObject("Hinge");
        h.transform.SetParent(transform, false);
        h.transform.localPosition = new Vector3(-0.6f, 0f, 0f);
        hinge = h.transform;

        MakeCube("DoorPanel", h.transform, new Vector3(0.6f, 1.3f, 0f), new Vector3(1.2f, 2.5f, 0.08f));

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    static GameObject MakeCube(string name, Transform parent, Vector3 pos, Vector3 scale)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        return g;
    }
}
