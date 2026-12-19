#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEngine;

// Editor helpers for the project video:
//  "Museum > Record Demo Video"   -> plays the automatic demo and records it to Recordings/demo_video.mp4
//  "Museum > Play Demo (no recording)" -> only plays the demo (to preview it)
[InitializeOnLoad]
public static class DemoRecording
{
    const string RecordKey = "Museum.DemoRecord";
    const string PlayKey = "Museum.DemoPlay";
    static RecorderController controller;

    static DemoRecording()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        EditorApplication.update += Tick;
    }

    [MenuItem("Museum/Record Demo Video")]
    static void Record()
    {
        SessionState.SetBool(RecordKey, true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("Museum/Play Demo (no recording)")]
    static void PlayOnly()
    {
        SessionState.SetBool(PlayKey, true);
        EditorApplication.EnterPlaymode();
    }

    static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            bool record = SessionState.GetBool(RecordKey, false);
            bool play = SessionState.GetBool(PlayKey, false);
            if (!record && !play) return;
            new GameObject("DemoDirector").AddComponent<DemoDirector>();
            if (record) StartRecorder();
        }
        else if (state == PlayModeStateChange.ExitingPlayMode)
        {
            StopRecorder();
            SessionState.SetBool(RecordKey, false);
            SessionState.SetBool(PlayKey, false);
        }
    }

    static void StartRecorder()
    {
        var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.name = "Demo Video";
        movie.Enabled = true;
        movie.EncoderSettings = new CoreEncoderSettings
        {
            Codec = CoreEncoderSettings.OutputCodec.MP4,
            EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High
        };
        movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 1920, OutputHeight = 1080 };
        movie.CaptureAudio = false;
        movie.OutputFile = Path.Combine(Directory.GetCurrentDirectory(), "Recordings", "demo_video");

        settings.AddRecorderSettings(movie);
        settings.SetRecordModeToManual();
        settings.FrameRate = 30f;

        controller = new RecorderController(settings);
        controller.PrepareRecording();
        controller.StartRecording();
        Debug.Log("Demo recording started");
    }

    static void StopRecorder()
    {
        if (controller == null) return;
        controller.StopRecording();
        controller = null;
        Debug.Log("Demo video saved to Recordings/demo_video.mp4");
    }

    static void Tick()
    {
        if (EditorApplication.isPlaying && DemoDirector.Finished)
        {
            DemoDirector.Finished = false;
            EditorApplication.ExitPlaymode();
        }
    }
}
#endif
