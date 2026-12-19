#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Editor helpers:
//  "Museum > Build WebGL (docs folder)"  -> browser build for GitHub Pages (docs/ on main)
//  "Museum > Build Windows (Builds folder)" -> desktop build for the GitHub Release
public static class BuildTools
{
    const string Scene = "Assets/_Project/Scenes/Museum.unity";

    [MenuItem("Museum/Build WebGL (docs folder)")]
    static void BuildWebGL()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            Debug.LogError("WebGL Build Support is not installed. Unity Hub > Installs > 6000.3.27f1 > gear > Add modules > Web Build Support.");
            return;
        }
        SetNames();
        // GitHub Pages does not send compression headers, so the loader must unpack gzip itself
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.template = "APPLICATION:Default";

        BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { Scene },
            locationPathName = "docs",
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        });
        if (r.summary.result == BuildResult.Succeeded)
            File.WriteAllText("docs/.nojekyll", "");   // serve every file as-is on GitHub Pages
        Report("WebGL", r);
    }

    [MenuItem("Museum/Build Windows (Builds folder)")]
    static void BuildWindows()
    {
        SetNames();
        BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { Scene },
            locationPathName = "Builds/Windows/3D Virtual Museum.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        });
        Report("Windows", r);
    }

    static void SetNames()
    {
        PlayerSettings.productName = "3D Virtual Museum";
        PlayerSettings.companyName = "Livareka Veliu";
    }

    static void Report(string what, BuildReport r)
    {
        string msg = what + " build " + r.summary.result + ": " + (r.summary.totalSize / 1048576f).ToString("0.0") +
                     " MB in " + r.summary.totalTime.ToString(@"mm\:ss") + " -> " + r.summary.outputPath;
        if (r.summary.result == BuildResult.Succeeded) Debug.Log(msg); else Debug.LogError(msg);
    }
}
#endif
