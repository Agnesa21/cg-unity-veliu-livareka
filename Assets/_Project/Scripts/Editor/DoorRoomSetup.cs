#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helper: menu "Museum > Build Door Room".
// Builds a small side room in the south-west corner whose entrance is the animated door
// (door at x -12, z -12; room from x -20..-8, z -20..-12), moves the golden vase inside,
// then re-bakes occlusion culling and the lightmaps so the new walls are included.
public static class DoorRoomSetup
{
    [MenuItem("Museum/Build Door Room")]
    static void Build()
    {
        GameObject old = GameObject.Find("DoorRoom");
        if (old != null) Object.DestroyImmediate(old);

        GameObject room = new GameObject("DoorRoom");
        Material wallMat = null;
        GameObject wallNorth = GameObject.Find("Wall_North");
        if (wallNorth != null) wallMat = wallNorth.GetComponent<Renderer>().sharedMaterial;

        // the door is scaled up evenly (x1.5) so the character fits through:
        // opening 1.8 m wide, frame from x -13.2 to -10.8, lintel top at 4.2 m
        GameObject door = GameObject.Find("Door");
        if (door != null) door.transform.localScale = Vector3.one * 1.5f;

        const float h = 5f; // same height as the museum walls
        Wall(room, "Wall_LeftOfDoor", new Vector3(-16.6f, h / 2, -12f), new Vector3(6.8f, h, 0.3f), wallMat);
        Wall(room, "Wall_RightOfDoor", new Vector3(-9.4f, h / 2, -12f), new Vector3(2.8f, h, 0.3f), wallMat);
        Wall(room, "Wall_AboveDoor", new Vector3(-12f, 4.6f, -12f), new Vector3(2.4f, 0.8f, 0.3f), wallMat);
        Wall(room, "Wall_Side", new Vector3(-8f, h / 2, -16f), new Vector3(0.3f, h, 8f), wallMat);

        // the golden vase becomes the treasure behind the door
        GameObject vase = GameObject.Find("PedestalVase");
        if (vase != null)
        {
            vase.transform.position = new Vector3(-15f, 0f, -16.5f);
            vase.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
        }

        EditorSceneManager.MarkSceneDirty(room.scene);
        EditorSceneManager.SaveOpenScenes();

        StaticOcclusionCulling.Compute();
        Lightmapping.BakeAsync();
        Debug.Log("Door room built; occlusion baked; lightmap bake started (see bottom-right progress bar).");
    }

    static void Wall(GameObject parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.name = name;
        w.transform.SetParent(parent.transform, false);
        w.transform.position = pos;
        w.transform.localScale = scale;
        if (mat != null) w.GetComponent<Renderer>().sharedMaterial = mat;
        GameObjectUtility.SetStaticEditorFlags(w,
            StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic |
            StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic |
            StaticEditorFlags.ReflectionProbeStatic);
    }
}
#endif
