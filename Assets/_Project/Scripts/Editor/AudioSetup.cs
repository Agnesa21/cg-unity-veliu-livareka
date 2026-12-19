#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helper: menu "Museum > Add Audio".
// Creates the MuseumAudio object with our synthesized clips and adds DoorSound to the door.
public static class AudioSetup
{
    const string Dir = "Assets/_Project/Audio/";

    [MenuItem("Museum/Add Audio")]
    static void Add()
    {
        MuseumAudio audio = Object.FindFirstObjectByType<MuseumAudio>();
        if (audio == null) audio = new GameObject("MuseumAudio").AddComponent<MuseumAudio>();
        audio.music = AssetDatabase.LoadAssetAtPath<AudioClip>(Dir + "museum_ambient_loop.wav");
        audio.click = AssetDatabase.LoadAssetAtPath<AudioClip>(Dir + "ui_click.wav");
        audio.door = AssetDatabase.LoadAssetAtPath<AudioClip>(Dir + "door_creak.wav");
        audio.bounce = AssetDatabase.LoadAssetAtPath<AudioClip>(Dir + "ball_bounce.wav");
        if (audio.music == null || audio.click == null || audio.door == null || audio.bounce == null)
            Debug.LogError("Some audio clips were not found in " + Dir);
        EditorUtility.SetDirty(audio);

        GameObject door = GameObject.Find("Door");
        if (door != null && door.GetComponent<DoorSound>() == null) door.AddComponent<DoorSound>();

        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Audio added (music, click, door, bounce).");
    }
}
#endif
