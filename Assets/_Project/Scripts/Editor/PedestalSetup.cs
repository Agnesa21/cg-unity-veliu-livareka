#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helper: menu "Museum > Place Pedestal Vase".
// Gives the Blender model URP PBR materials (gold vase, stone pedestal),
// places it in the open scene with mesh colliders and exhibit info.
public static class PedestalSetup
{
    const string FbxPath = "Assets/_Project/Models/Pedestal/PedestalVase.fbx";

    [MenuItem("Museum/Place Pedestal Vase")]
    static void Place()
    {
        var importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
        if (importer == null) { Debug.LogError("FBX not found: " + FbxPath); return; }

        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        Material gold = MakeMat("Assets/_Project/Materials/VaseGold.mat", lit, new Color(1f, 0.71f, 0.29f), 1f, 0.75f);
        Material stone = MakeMat("Assets/_Project/Materials/PedestalStone.mat", lit, new Color(0.85f, 0.83f, 0.78f), 0f, 0.45f);

        // use our URP materials instead of the ones embedded in the FBX
        importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "VaseGold"), gold);
        importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "PedestalStone"), stone);
        importer.SaveAndReimport();

        var old = GameObject.Find("PedestalVase");
        if (old != null) Object.DestroyImmediate(old);

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.name = "PedestalVase";
        go.transform.position = new Vector3(12f, 0f, -12f);
        go.transform.rotation = Quaternion.Euler(0f, -45f, 0f);

        foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
        {
            mf.gameObject.AddComponent<MeshCollider>();
            var info = mf.gameObject.AddComponent<ExhibitInfo>();
            info.title = "Golden Vase (Blender model)";
            info.description = "Our own model made in Blender: UV-unwrapped with Smart UV Project, " +
                               "PBR materials (metallic gold vase, rough stone pedestal), exported as FBX.";
        }

        EditorSceneManager.MarkSceneDirty(go.scene);
        Selection.activeGameObject = go;
        Debug.Log("Placed PedestalVase at (12, 0, -12)");
    }

    static Material MakeMat(string path, Shader shader, Color color, float metallic, float smoothness)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = shader;
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(m);
        AssetDatabase.SaveAssets();
        return m;
    }
}
#endif
