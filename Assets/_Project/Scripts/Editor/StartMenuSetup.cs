#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helper: menu "Museum > Add Start Menu".
// Adds the StartMenu object to the open scene and puts the scene first in Build Settings
// (needed for Restart and for the build).
public static class StartMenuSetup
{
    [MenuItem("Museum/Add Start Menu")]
    static void Add()
    {
        if (Object.FindFirstObjectByType<StartMenu>() == null)
            new GameObject("StartMenu").AddComponent<StartMenu>();

        var scene = EditorSceneManager.GetActiveScene();
        var list = EditorBuildSettings.scenes.Where(s => s.path != scene.path).ToList();
        list.Insert(0, new EditorBuildSettingsScene(scene.path, true));
        EditorBuildSettings.scenes = list.ToArray();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Start menu added; " + scene.path + " is scene 0 in Build Settings.");
    }
}
#endif
