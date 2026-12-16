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

            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0) throw new BuildFailedException("Enable the STOPA scene in Build Profiles.");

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
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = path,
                    target = BuildTarget.WebGL
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException("STOPA WebGL build failed. See the Editor log.");
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = previous;
                PlayerSettings.WebGL.decompressionFallback = previousFallback;
            }
        }
    }
}
