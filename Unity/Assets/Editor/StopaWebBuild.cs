using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Stopa.Editor
{
    public static class StopaWebBuild
    {
        [MenuItem("STOPA/Build WebGL")]
        public static void Build()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new BuildFailedException("Install Unity WebGL Build Support for this editor.");

            var previous = PlayerSettings.WebGL.compressionFormat;
            var previousFallback = PlayerSettings.WebGL.decompressionFallback;
            try
            {
                // Static hosts such as GitHub Pages cannot set Content-Encoding per build file.
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback = true;
                string path = Environment.GetEnvironmentVariable("STOPA_WEB_OUTPUT");
                if (string.IsNullOrWhiteSpace(path))
                    path = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "..", "..", "Builds", "WebGL"));
                BuildPlayer(BuildTarget.WebGL, path);
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = previous;
                PlayerSettings.WebGL.decompressionFallback = previousFallback;
            }
        }

        [MenuItem("STOPA/Build Windows x64")]
        public static void BuildWindows()
        {
            string folder = Environment.GetEnvironmentVariable("STOPA_WINDOWS_OUTPUT");
            if (string.IsNullOrWhiteSpace(folder))
                folder = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "..", "..", "Builds", "Windows"));
            Directory.CreateDirectory(folder);
            BuildPlayer(BuildTarget.StandaloneWindows64, Path.Combine(folder, "STOPA.exe"));
        }

        [MenuItem("STOPA/Build Android APK")]
        public static void BuildAndroid()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new BuildFailedException("Install Android Build Support, SDK, NDK and OpenJDK for this editor.");

            var previousBundle = EditorUserBuildSettings.buildAppBundle;
            var previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
            try
            {
                EditorUserBuildSettings.buildAppBundle = false;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
                var folder = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "..", "..", "Builds", "Android"));
                Directory.CreateDirectory(folder);
                BuildPlayer(BuildTarget.Android, Path.Combine(folder, "STOPA.apk"));
            }
            finally
            {
                EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
                EditorUserBuildSettings.buildAppBundle = previousBundle;
            }
        }

        private static void BuildPlayer(BuildTarget target, string path)
        {
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0) throw new BuildFailedException("Enable the STOPA scene in Build Profiles.");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = target
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"STOPA {target} build failed. See the Editor log.");
        }
    }
}
