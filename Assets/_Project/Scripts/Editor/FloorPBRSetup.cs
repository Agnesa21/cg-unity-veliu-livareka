#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Editor helper: menu "Museum > Finish Floor PBR Material".
// Completes the floor's PBR material: albedo + normal + metallic/smoothness map
// (smoothness = 1 - roughness, made from the Marble016 roughness map), and sets
// texture filtering to trilinear with 8x anisotropic so the tiled floor stays sharp
// at grazing angles (mipmaps on).
public static class FloorPBRSetup
{
    const string Tex = "Assets/_Project/Textures/";

    [MenuItem("Museum/Finish Floor PBR Material")]
    static void Run()
    {
        foreach (string name in new[] { "Marble016_1K-JPG_Color.jpg", "Marble016_1K-JPG_NormalGL.jpg", "Marble016_MetallicSmoothness.png" })
        {
            var imp = AssetImporter.GetAtPath(Tex + name) as TextureImporter;
            if (imp == null) { Debug.LogError("Missing texture " + name); continue; }
            imp.mipmapEnabled = true;
            imp.filterMode = FilterMode.Trilinear;
            imp.anisoLevel = 8;
            if (name.Contains("MetallicSmoothness"))
            {
                imp.sRGBTexture = false;              // data, not colour
                imp.alphaSource = TextureImporterAlphaSource.FromInput;
            }
            imp.SaveAndReimport();
        }

        Material floor = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/FloorTiles.mat");
        Texture2D ms = AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + "Marble016_MetallicSmoothness.png");
        floor.SetTexture("_MetallicGlossMap", ms);
        floor.EnableKeyword("_METALLICSPECGLOSSMAP");
        floor.SetFloat("_Smoothness", 1f);           // with a map this scales the map's smoothness
        floor.SetFloat("_SmoothnessTextureChannel", 0f);   // smoothness from the metallic map's alpha
        EditorUtility.SetDirty(floor);

        // the Blender pedestal: marble albedo + normal map through its own (Smart UV Project) UVs
        Material pedestal = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/PedestalStone.mat");
        if (pedestal != null)
        {
            pedestal.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + "Marble016_1K-JPG_Color.jpg"));
            pedestal.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + "Marble016_1K-JPG_NormalGL.jpg"));
            pedestal.EnableKeyword("_NORMALMAP");
            pedestal.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(pedestal);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Floor PBR material: albedo + normal + metallic/smoothness, trilinear 8x aniso.");
    }
}
#endif
