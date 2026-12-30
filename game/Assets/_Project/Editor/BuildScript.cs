using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JueguitoFushibol.EditorTools
{
    /// <summary>Compilación por línea de comandos. GameCI entrega -customBuildPath y -buildVersion.</summary>
    public static class BuildScript
    {
        private const string DefaultOutput = "../build/StandaloneWindows64/JueguitoFushibol.exe";

        public static void BuildWindows()
        {
            string output = GetArgument("-customBuildPath") ?? DefaultOutput;
            string version = GetArgument("-buildVersion");
            if (!string.IsNullOrEmpty(version) && version != "none")
            {
                PlayerSettings.bundleVersion = version;
            }

            ProjectSetup.EnsureAll();
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.StrictMode
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException(
                    $"Compilación {report.summary.result}, {report.summary.totalErrors} errores");
            }

            Debug.Log($"[compilación] {output}, {report.summary.totalSize / 1048576f:F1} MB");
        }

        private static string GetArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }
    }
}
