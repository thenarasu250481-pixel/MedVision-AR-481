#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ARMedicalAnatomy.Editor
{
    public static class AndroidCLIBuilder
    {
        private const string OutputApkPath = @"C:\Users\thena\Desktop\MedVision_AR.apk";
        private const string LocalBackupApkPath = "Builds/MedVision_AR.apk";

        [MenuItem("AR Anatomy/Build Android APK")]
        public static void BuildApkMenu()
        {
            BuildApkInternal(interactive: true);
        }

        // Entry point for Unity batchmode CLI:
        // Unity.exe -batchmode -quit -projectPath . -executeMethod ARMedicalAnatomy.Editor.AndroidCLIBuilder.BuildApkBatch
        public static void BuildApkBatch()
        {
            BuildApkInternal(interactive: false);
        }

        private static void BuildApkInternal(bool interactive)
        {
            // Ensure scenes, ScriptableObjects, and Android PlayerSettings are generated
            AnatomyProjectSetup.SetupCompleteProject();

            string buildDir = Path.GetDirectoryName(OutputApkPath);
            if (!string.IsNullOrEmpty(buildDir) && !Directory.Exists(buildDir))
            {
                Directory.CreateDirectory(buildDir);
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }

            string[] scenes =
            {
                "Assets/Scenes/MainApp.unity",
                "Assets/Scenes/ARAnatomyScene.unity"
            };

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                string fullPath = Path.GetFullPath(OutputApkPath);
                string backupDir = Path.GetDirectoryName(LocalBackupApkPath);
                if (!string.IsNullOrEmpty(backupDir) && !Directory.Exists(backupDir))
                {
                    Directory.CreateDirectory(backupDir);
                }
                File.Copy(fullPath, LocalBackupApkPath, overwrite: true);
                Debug.Log($"[MedVision AR] APK built successfully ({summary.totalSize / (1024f * 1024f):F1} MB): {fullPath}");
                if (interactive)
                {
                    EditorUtility.RevealInFinder(fullPath);
                }
            }
            else
            {
                string err = $"[AR Medical Anatomy] Android APK build failed with result: {summary.result}";
                Debug.LogError(err);
                if (!interactive)
                {
                    EditorApplication.Exit(1);
                }
            }
        }
    }
}
#endif
