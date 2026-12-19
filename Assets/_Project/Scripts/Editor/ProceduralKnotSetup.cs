#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helper: menu "Museum > Place Procedural Sculpture".
// Creates a stand and the procedural torus knot in the free corner (12, 0, -12).
public static class ProceduralKnotSetup
{
    [MenuItem("Museum/Place Procedural Sculpture")]
    static void Place()
    {
        GameObject old = GameObject.Find("ProceduralSculpture");
        if (old != null) Object.DestroyImmediate(old);

        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        string matPath = "Assets/_Project/Materials/KnotMetal.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(lit);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        mat.SetColor("_BaseColor", new Color(0.15f, 0.75f, 0.75f));
        mat.SetFloat("_Metallic", 0.8f);
        mat.SetFloat("_Smoothness", 0.8f);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();

        GameObject root = new GameObject("ProceduralSculpture");
        root.transform.position = new Vector3(12f, 0f, -12f);

        // stand
        GameObject stand = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stand.name = "Stand";
        stand.transform.SetParent(root.transform, false);
        stand.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        stand.transform.localScale = new Vector3(1.2f, 0.5f, 1.2f);
        Material stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/PedestalStone.mat");
        if (stone != null) stand.GetComponent<Renderer>().sharedMaterial = stone;

        // the procedural knot
        GameObject knot = new GameObject("TorusKnot");
        knot.transform.SetParent(root.transform, false);
        knot.transform.localPosition = new Vector3(0f, 2.1f, 0f);
        knot.AddComponent<MeshFilter>();
        knot.AddComponent<MeshRenderer>().sharedMaterial = mat;
        knot.AddComponent<MeshCollider>();
        knot.AddComponent<ProceduralKnot>();

        string title = "Procedural Torus Knot";
        string desc = "Built entirely in C#: vertices, triangles, normals and UVs are generated in code " +
                      "for a (2,3) torus knot. The tube ripples because the vertices are recalculated every frame.";
        foreach (GameObject g in new[] { knot, stand })
        {
            var info = g.AddComponent<ExhibitInfo>();
            info.title = title;
            info.description = desc;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = knot;
        Debug.Log("Placed ProceduralSculpture at (12, 0, -12)");
    }
}
#endif
