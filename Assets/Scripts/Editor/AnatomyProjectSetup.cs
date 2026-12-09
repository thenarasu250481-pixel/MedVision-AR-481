#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using Unity.XR.CoreUtils;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine.XR.Management;
using ARMedicalAnatomy.AR;
using ARMedicalAnatomy.Data;
using ARMedicalAnatomy.UI;

namespace ARMedicalAnatomy.Editor
{
    public static class AnatomyProjectSetup
    {
        private const string ScenesFolder = "Assets/Scenes";
        private const string OrgansFolder = "Assets/Resources/Organs";

        [MenuItem("AR Anatomy/Setup Project & Scenes")]
        public static void SetupCompleteProject()
        {
            EnsureDirectories();
            GenerateOrganScriptableObjects();
            CreateMainAppScene();
            CreateARAnatomyScene();
            ConfigureBuildSettings();
            ConfigureAndroidPlayerSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AR Medical Anatomy] Setup Complete! Open Assets/Scenes/MainApp.unity and press Play.");
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                "Assets/Scenes",
                "Assets/Resources",
                "Assets/Resources/Organs",
                "Assets/Resources/Models",
                "Assets/Prefabs",
                "Assets/Materials",
                "Assets/Textures",
                "Assets/XR"
            };

            foreach (string d in dirs)
            {
                if (!Directory.Exists(d))
                {
                    Directory.CreateDirectory(d);
                }
            }
        }

        private static void GenerateOrganScriptableObjects()
        {
            AnatomyCatalog.ClearCache();
            List<OrganRuntimeInfo> defaults = AnatomyCatalog.BuildDefaultCatalog();

            foreach (OrganRuntimeInfo info in defaults)
            {
                string assetPath = $"{OrgansFolder}/{info.organType}.asset";
                OrganData existing = AssetDatabase.LoadAssetAtPath<OrganData>(assetPath);
                OrganData data = existing != null ? existing : ScriptableObject.CreateInstance<OrganData>();

                data.organType = info.organType;
                data.organName = info.organName;
                data.latinName = info.latinName;
                data.bodySystem = info.bodySystem;
                data.shortTagline = info.shortTagline;
                data.primaryColor = info.primaryColor;
                data.secondaryColor = info.secondaryColor;
                data.bodyLocalPosition = info.bodyLocalPosition;
                data.bodyLocalScale = info.bodyLocalScale;
                data.functionSummary = info.functionSummary;
                data.structureDetails = info.structureDetails;
                data.description = info.description;
                data.keyFacts = info.keyFacts;
                data.voiceExplanationScript = info.voiceExplanationScript;

                if (existing == null)
                {
                    AssetDatabase.CreateAsset(data, assetPath);
                }
                else
                {
                    EditorUtility.SetDirty(data);
                }
            }
        }

        private static void CreateMainAppScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject appRoot = new GameObject("AppManager");
            appRoot.AddComponent<AppManager>();

            string path = $"{ScenesFolder}/MainApp.unity";
            EditorSceneManager.SaveScene(scene, path);
        }

        private static void CreateARAnatomyScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Lighting
            GameObject dirLight = new GameObject("Directional Light");
            Light l = dirLight.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.2f;
            dirLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // AR Session
            GameObject arSessionGo = new GameObject("AR Session");
            arSessionGo.AddComponent<ARSession>();
            arSessionGo.AddComponent<ARInputManager>();

            // XR Origin + AR Camera
            GameObject xrOriginGo = new GameObject("XR Origin");
            XROrigin xrOrigin = xrOriginGo.AddComponent<XROrigin>();

            GameObject camOffsetGo = new GameObject("Camera Offset");
            camOffsetGo.transform.SetParent(xrOriginGo.transform, false);
            xrOrigin.CameraFloorOffsetObject = camOffsetGo;

            GameObject arCamGo = new GameObject("Main Camera");
            arCamGo.tag = "MainCamera";
            arCamGo.transform.SetParent(camOffsetGo.transform, false);
            Camera cam = arCamGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 30f;
            arCamGo.AddComponent<AudioListener>();
            arCamGo.AddComponent<ARCameraManager>();
            arCamGo.AddComponent<ARCameraBackground>();
            xrOrigin.Camera = cam;

            ARPlaneManager planeManager = xrOriginGo.AddComponent<ARPlaneManager>();
            planeManager.planePrefab = CreateOrLoadARPlanePrefab();
            ARRaycastManager raycastManager = xrOriginGo.AddComponent<ARRaycastManager>();

            // AR Anatomy Manager & HUD
            GameObject controllerGo = new GameObject("ARAnatomyController");
            ARAnatomyManager arManager = controllerGo.AddComponent<ARAnatomyManager>();
            arManager.raycastManager = raycastManager;
            arManager.planeManager = planeManager;
            arManager.arCamera = cam;

            ARSceneUIController uiController = controllerGo.AddComponent<ARSceneUIController>();
            uiController.arManager = arManager;

            string path = $"{ScenesFolder}/ARAnatomyScene.unity";
            EditorSceneManager.SaveScene(scene, path);
        }

        private static GameObject CreateOrLoadARPlanePrefab()
        {
            const string prefabPath = "Assets/Prefabs/ARDefaultPlane.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (existing != null)
            {
                return existing;
            }

            GameObject planeGo = new GameObject("ARDefaultPlane");
            planeGo.AddComponent<ARPlane>();
            planeGo.AddComponent<ARPlaneMeshVisualizer>();
            planeGo.AddComponent<MeshFilter>();
            MeshRenderer mr = planeGo.AddComponent<MeshRenderer>();
            planeGo.AddComponent<MeshCollider>();

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.color = new Color(0f, 0.82f, 1f, 0.25f);
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
            }
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;

            AssetDatabase.CreateAsset(mat, "Assets/Materials/ARPlaneMat.mat");
            mr.sharedMaterial = mat;

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(planeGo, prefabPath);
            Object.DestroyImmediate(planeGo);
            return saved;
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{ScenesFolder}/MainApp.unity", true),
                new EditorBuildSettingsScene($"{ScenesFolder}/ARAnatomyScene.unity", true)
            };
        }

        private static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.productName = "MedVision AR";
            PlayerSettings.companyName = "MedVisionEngineering";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.medvision.ar.anatomy");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            AssignAppIcon();
            EnableARCoreXRLoader();
        }

        private static void AssignAppIcon()
        {
            const string iconPath = "Assets/Textures/MedVisionIcon.png";
            if (!File.Exists(iconPath))
            {
                const int size = 512;
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                Color bgTop = new Color(0.03f, 0.06f, 0.11f, 1f);
                Color bgBot = new Color(0.07f, 0.15f, 0.25f, 1f);
                Color cyan = new Color(0f, 0.82f, 1f, 1f);
                Color teal = new Color(0.08f, 0.95f, 0.58f, 1f);

                for (int y = 0; y < size; y++)
                {
                    float fy = y / (float)(size - 1);
                    Color baseBg = Color.Lerp(bgBot, bgTop, fy);
                    for (int x = 0; x < size; x++)
                    {
                        float nx = (x / (float)(size - 1)) * 2f - 1f;
                        float ny = (y / (float)(size - 1)) * 2f - 1f;
                        // Heart/medical emblem SDF
                        float hx = nx * 1.45f;
                        float hy = (ny + 0.08f) * 1.45f;
                        float a = hx * hx + Mathf.Pow(hy - Mathf.Sqrt(Mathf.Abs(hx)) * 0.65f, 2f);
                        if (a < 0.42f)
                        {
                            float grad = (nx + 1f) * 0.5f;
                            tex.SetPixel(x, y, Color.Lerp(cyan, teal, grad));
                        }
                        else
                        {
                            tex.SetPixel(x, y, baseBg);
                        }
                    }
                }
                tex.Apply();
                File.WriteAllBytes(iconPath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(iconPath);
            }

            TextureImporter importer = AssetImporter.GetAtPath(iconPath) as TextureImporter;
            if (importer != null && !importer.isReadable)
            {
                importer.textureType = TextureImporterType.GUI;
                importer.isReadable = true;
                importer.SaveAndReimport();
            }

            Texture2D iconTex = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            if (iconTex != null)
            {
                int[] sizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Android);
                Texture2D[] icons = new Texture2D[sizes.Length];
                for (int i = 0; i < icons.Length; i++)
                {
                    icons[i] = iconTex;
                }
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, icons);
            }
        }

        private static void EnableARCoreXRLoader()
        {
            const string settingsPath = "Assets/XR/XRGeneralSettingsPerBuildTarget.asset";
            XRGeneralSettingsPerBuildTarget buildTargetSettings = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(settingsPath);
            if (buildTargetSettings == null)
            {
                buildTargetSettings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(buildTargetSettings, settingsPath);
            }

            XRGeneralSettings androidSettings = buildTargetSettings.SettingsForBuildTarget(BuildTargetGroup.Android);
            if (androidSettings == null)
            {
                androidSettings = ScriptableObject.CreateInstance<XRGeneralSettings>();
                androidSettings.name = "AndroidXRSettings";
                AssetDatabase.AddObjectToAsset(androidSettings, buildTargetSettings);
                buildTargetSettings.SetSettingsForBuildTarget(BuildTargetGroup.Android, androidSettings);
            }

            if (androidSettings.Manager == null)
            {
                XRManagerSettings manager = ScriptableObject.CreateInstance<XRManagerSettings>();
                manager.name = "AndroidXRManager";
                AssetDatabase.AddObjectToAsset(manager, androidSettings);
                androidSettings.Manager = manager;
            }

            androidSettings.InitManagerOnStart = true;

            const string arCoreLoaderType = "UnityEngine.XR.ARCore.ARCoreLoader";
            bool assigned = XRPackageMetadataStore.AssignLoader(androidSettings.Manager, arCoreLoaderType, BuildTargetGroup.Android);
            if (!assigned)
            {
                Debug.LogWarning("[AR Medical Anatomy] Could not auto-assign ARCoreLoader via XRPackageMetadataStore; verify XR Plug-in Management.");
            }

            EditorUtility.SetDirty(buildTargetSettings);
            EditorUtility.SetDirty(androidSettings);
            EditorUtility.SetDirty(androidSettings.Manager);

            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, buildTargetSettings, true);
        }
    }
}
#endif
