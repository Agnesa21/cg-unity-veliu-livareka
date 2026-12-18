#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helper: menu "Museum > Setup Animated Character".
// 1. Sets the FBX rig to Generic and makes Idle/Walk/Run loop.
// 2. Creates an Animator Controller with a float "Speed" and a 1D blend tree
//    (Idle at 0, Walk at 1.5, Run at 4).
// 3. Places the character in the open scene with NPCWalker and a 4-point route.
public static class CharacterSetup
{
    const string FbxPath = "Assets/_Project/Models/Character/Casual_Female.fbx";
    const string ControllerPath = "Assets/_Project/Models/Character/CharacterAnimator.controller";

    [MenuItem("Museum/Setup Animated Character")]
    static void Setup()
    {
        var importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
        if (importer == null) { Debug.LogError("FBX not found: " + FbxPath); return; }

        // --- import settings ---
        importer.animationType = ModelImporterAnimationType.Generic;
        var clipSettings = importer.defaultClipAnimations;
        foreach (var c in clipSettings)
        {
            string n = c.name.ToLower();
            if (n.EndsWith("idle") || n.EndsWith("walk") || n.EndsWith("run")) c.loopTime = true;
        }
        importer.clipAnimations = clipSettings;
        importer.SaveAndReimport();

        var clips = AssetDatabase.LoadAllAssetsAtPath(FbxPath)
            .OfType<AnimationClip>()
            .Where(c => !c.name.StartsWith("__preview__"))
            .ToArray();
        Debug.Log("Clips in FBX: " + string.Join(", ", clips.Select(c => c.name)));

        AnimationClip idle = Find(clips, "idle");
        AnimationClip walk = Find(clips, "walk");
        AnimationClip run = Find(clips, "run");
        if (idle == null || walk == null || run == null)
        {
            Debug.LogError("Could not find Idle / Walk / Run clips in the FBX.");
            return;
        }
        Debug.Log($"Using Idle={idle.name}, Walk={walk.name}, Run={run.name}");

        // --- animator controller with blend tree ---
        AssetDatabase.DeleteAsset(ControllerPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        BlendTree tree;
        ctrl.CreateBlendTreeInController("Locomotion", out tree, 0);
        tree.blendType = BlendTreeType.Simple1D;
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(idle, 0f);
        tree.AddChild(walk, 1.5f);
        tree.AddChild(run, 4f);
        AssetDatabase.SaveAssets();

        // --- scene objects (remove old ones so this can be re-run) ---
        var oldNpc = GameObject.Find("MuseumGuide");
        if (oldNpc != null) Object.DestroyImmediate(oldNpc);
        var oldRoute = GameObject.Find("GuideRoute");
        if (oldRoute != null) Object.DestroyImmediate(oldRoute);

        var route = new GameObject("GuideRoute");
        Vector3[] pts =
        {
            new Vector3(17f, 0f, -17f),
            new Vector3(17f, 0f, 17f),
            new Vector3(-17f, 0f, 17f),
            new Vector3(-17f, 0f, -17f),
        };
        var wps = new Transform[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            var wp = new GameObject("Waypoint" + (i + 1));
            wp.transform.SetParent(route.transform, false);
            wp.transform.position = pts[i];
            wps[i] = wp.transform;
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        var npc = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        npc.name = "MuseumGuide";
        npc.transform.position = pts[3];

        var anim = npc.GetComponent<Animator>();
        if (anim == null) anim = npc.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        anim.applyRootMotion = false;

        var walker = npc.AddComponent<NPCWalker>();
        walker.waypoints = wps;

        var col = npc.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0f, 0.9f, 0f);
        col.height = 1.8f;
        col.radius = 0.3f;

        var info = npc.AddComponent<ExhibitInfo>();
        info.title = "Museum Guide";
        info.description = "An animated character. A 1D blend tree mixes Idle, Walk and Run " +
                           "animations based on her speed while she walks a route of waypoints.";

        EditorSceneManager.MarkSceneDirty(npc.scene);
        Selection.activeGameObject = npc;
    }

    static AnimationClip Find(AnimationClip[] all, string key)
    {
        return all.FirstOrDefault(c => c.name.ToLower().EndsWith(key))
            ?? all.FirstOrDefault(c => c.name.ToLower().Contains(key));
    }
}
#endif
