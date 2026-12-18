using UnityEngine;

// Opens and closes the door with a keyframed Animation clip.
// The clips DoorOpen.anim / DoorClose.anim (Assets/_Project/Animations) were made for the
// Animation window: keyframes on the Hinge's Y rotation with flat (ease-in / ease-out)
// tangents and a small overshoot, so the motion is non-linear.
// The Door's Animator has the states Closed -> Open -> Closing, switched by the bool "Open".
// This script only sets "Open" when the player is near the door.
[RequireComponent(typeof(Animator))]
public class DoorAnimator : MonoBehaviour
{
    public Transform player;           // found automatically by name "Player" if empty
    public float triggerDistance = 3f; // how close the player must be

    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;
        Vector3 d = player.position - transform.position;
        d.y = 0f;
        anim.SetBool("Open", d.magnitude < triggerDistance);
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

        MakeCube("DoorPanel", h.transform, new Vector3(0.6f, 1.3f, 0f), new Vector3(1.2f, 2.5f, 0.08f));

#if UNITY_EDITOR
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
