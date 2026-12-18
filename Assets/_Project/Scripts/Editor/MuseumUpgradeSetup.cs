#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helpers:
//  "Museum > Build Door Animation"     -> DoorOpen / DoorClose clips + DoorController on the Door
//  "Museum > Setup Playable Character" -> the visitor becomes the animated character (third person)
public static class MuseumUpgradeSetup
{
    const string AnimDir = "Assets/_Project/Animations";
    const string CharFbx = "Assets/_Project/Models/Character/Casual_Female.fbx";
    const string CharController = "Assets/_Project/Models/Character/CharacterAnimator.controller";

    // ---------------- door ----------------
    [MenuItem("Museum/Build Door Animation")]
    static void BuildDoorAnimation()
    {
        GameObject door = GameObject.Find("Door");
        if (door == null || door.transform.Find("Hinge") == null)
        {
            Debug.LogError("Door with a Hinge child not found in the scene.");
            return;
        }
        if (!AssetDatabase.IsValidFolder(AnimDir))
            AssetDatabase.CreateFolder("Assets/_Project", "Animations");

        // Keyframes (time s, angle deg). Tangents 0 = ease in / ease out at every key,
        // the 106 deg key makes a small overshoot before settling at 100 deg.
        AnimationClip open = MakeClip("DoorOpen", new[]
        {
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(0.8f, 106f, 0f, 0f),
            new Keyframe(1.1f, 100f, 0f, 0f),
        });
        AnimationClip close = MakeClip("DoorClose", new[]
        {
            new Keyframe(0f, 100f, 0f, 0f),
            new Keyframe(0.9f, -3f, 0f, 0f),
            new Keyframe(1.1f, 0f, 0f, 0f),
        });

        string ctrlPath = AnimDir + "/DoorController.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("Open", AnimatorControllerParameterType.Bool);
        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
        AnimatorState closed = sm.AddState("Closed", new Vector3(250, 0, 0));
        AnimatorState opening = sm.AddState("Open", new Vector3(250, 100, 0));
        AnimatorState closing = sm.AddState("Closing", new Vector3(500, 50, 0));
        opening.motion = open;
        closing.motion = close;
        sm.defaultState = closed;
        Link(closed, opening, true);
        Link(closing, opening, true);
        Link(opening, closing, false);
        AssetDatabase.SaveAssets();

        Animator a = door.GetComponent<Animator>();
        if (a == null) a = door.AddComponent<Animator>();
        a.runtimeAnimatorController = ctrl;
        a.applyRootMotion = false;
        door.transform.Find("Hinge").localRotation = Quaternion.identity;

        EditorSceneManager.MarkSceneDirty(door.scene);
        Selection.activeGameObject = door;
        Debug.Log("Door animation built: " + ctrlPath);
    }

    static AnimationClip MakeClip(string name, Keyframe[] yKeys)
    {
        string path = AnimDir + "/" + name + ".anim";
        AssetDatabase.DeleteAsset(path);
        var clip = new AnimationClip { name = name };

        var y = new AnimationCurve(yKeys);
        for (int i = 0; i < y.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(y, i, AnimationUtility.TangentMode.Free);
            AnimationUtility.SetKeyRightTangentMode(y, i, AnimationUtility.TangentMode.Free);
        }
        float end = yKeys[yKeys.Length - 1].time;
        var zero = AnimationCurve.Constant(0f, end, 0f);

        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Hinge", typeof(Transform), "localEulerAnglesRaw.x"), zero);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Hinge", typeof(Transform), "localEulerAnglesRaw.y"), y);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Hinge", typeof(Transform), "localEulerAnglesRaw.z"), zero);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static void Link(AnimatorState from, AnimatorState to, bool openValue)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0.1f;
        t.AddCondition(openValue ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, "Open");
    }

    // ---------------- playable character ----------------
    [MenuItem("Museum/Setup Playable Character")]
    static void SetupPlayableCharacter()
    {
        PlayerController pc = Object.FindFirstObjectByType<PlayerController>();
        if (pc == null) { Debug.LogError("No PlayerController in the scene."); return; }

        ThirdPersonView tp = pc.GetComponent<ThirdPersonView>();
        if (tp == null) tp = pc.gameObject.AddComponent<ThirdPersonView>();
        tp.avatarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CharFbx);
        tp.avatarController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(CharController);
        Camera cam = pc.GetComponentInChildren<Camera>();
        if (cam != null) tp.cameraTransform = cam.transform;
        if (tp.avatarPrefab == null || tp.avatarController == null)
            Debug.LogError("Character FBX or CharacterAnimator.controller not found.");

        // only one of her: the walking NPC copy is removed, the player is now the character
        GameObject npc = GameObject.Find("MuseumGuide");
        if (npc != null) Object.DestroyImmediate(npc);
        GameObject route = GameObject.Find("GuideRoute");
        if (route != null) Object.DestroyImmediate(route);

        EditorUtility.SetDirty(tp);
        EditorSceneManager.MarkSceneDirty(pc.gameObject.scene);
        Selection.activeGameObject = pc.gameObject;
        Debug.Log("Playable character set up on " + pc.name);
    }
}
#endif
