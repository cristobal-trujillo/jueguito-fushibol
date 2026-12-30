using System;
using System.IO;
using System.Linq;
using JueguitoFushibol.Gameplay;
using JueguitoFushibol.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JueguitoFushibol.EditorTools
{
    /// <summary>
    /// Deja el proyecto listo por código: ajustes, URP y escenas. Es idempotente y se puede
    /// ejecutar en modo batch con
    /// -executeMethod JueguitoFushibol.EditorTools.ProjectSetup.EnsureAll
    /// </summary>
    public static class ProjectSetup
    {
        [MenuItem("Jueguito Fushibol/Preparar proyecto")]
        public static void EnsureAll()
        {
            EnsurePlayerSettings();
            EnsurePipeline();
            ReimportModels();
            BuildCubeScene();
            AssetDatabase.SaveAssets();
        }

        private static void EnsurePlayerSettings()
        {
            PlayerSettings.companyName = "Jueguito Fushibol";
            PlayerSettings.productName = "Jueguito Fushibol";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            EditorSettings.serializationMode = SerializationMode.ForceText;
            VersionControlSettings.mode = "Visible Meta Files";
        }

        private static void EnsurePipeline()
        {
            Directory.CreateDirectory(ProjectPaths.Settings);
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(ProjectPaths.Pipeline);
            if (pipeline == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, ProjectPaths.Renderer);
                ResourceReloader.ReloadAllNullIn(renderer, UniversalRenderPipelineAsset.packagePath);
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.msaaSampleCount = 4;
                AssetDatabase.CreateAsset(pipeline, ProjectPaths.Pipeline);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }

            QualitySettings.SetQualityLevel(current, false);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Un FBX importado antes de activar URP queda con el shader equivocado.</summary>
        private static void ReimportModels()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ProjectPaths.Models }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                bool wrong = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>()
                    .Any(m => m.shader == null || !m.shader.name.StartsWith("Universal Render Pipeline/"));
                if (wrong)
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }
        }

        private static void BuildCubeScene()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectPaths.TestCube);
            if (model == null)
            {
                throw new InvalidOperationException($"No se pudo cargar {ProjectPaths.TestCube}");
            }

            Directory.CreateDirectory(ProjectPaths.Scenes);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cube = (GameObject)PrefabUtility.InstantiatePrefab(model, scene);
            var turntable = cube.AddComponent<Turntable>();

            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.17f, 0.18f);
            camera.fieldOfView = 40f;
            cameraObject.AddComponent<AudioListener>();
            // Delante, arriba y a la derecha: se ven los tres marcadores a la vez.
            cameraObject.transform.position = new Vector3(2.6f, 2.1f, 2.9f);
            cameraObject.transform.LookAt(new Vector3(0f, 0.1f, 0.1f));

            var lightObject = new GameObject("Sol");
            var sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.LookRotation(new Vector3(-0.45f, -0.75f, -0.5f));

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.5f);

            var ui = new GameObject("Interfaz");
            ui.AddComponent<VersionLabel>();
            ui.AddComponent<SmokeTest>().Configure(turntable);

            if (!EditorSceneManager.SaveScene(scene, ProjectPaths.CubeScene))
            {
                throw new InvalidOperationException($"No se pudo guardar {ProjectPaths.CubeScene}");
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ProjectPaths.CubeScene, true) };
        }
    }
}
