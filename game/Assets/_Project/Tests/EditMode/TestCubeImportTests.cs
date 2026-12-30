using System.Linq;
using JueguitoFushibol.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace JueguitoFushibol.Tests
{
    /// <summary>Comprueba que lo modelado en Blender llega a Unity con escala y ejes correctos.</summary>
    public sealed class TestCubeImportTests
    {
        private const float Tolerance = 0.001f;
        private GameObject model;
        private MeshRenderer renderer;
        private Mesh mesh;

        [OneTimeSetUp]
        public void Load()
        {
            ProjectSetup.EnsureAll();
            model = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectPaths.TestCube);
            Assert.That(model, Is.Not.Null, "No se importó el FBX");
            renderer = model.GetComponentInChildren<MeshRenderer>();
            mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
        }

        [Test]
        public void TransformsAreNeutral()
        {
            foreach (Transform t in model.GetComponentsInChildren<Transform>())
            {
                Assert.That(Vector3.Distance(t.localScale, Vector3.one), Is.LessThan(Tolerance), t.name);
                Assert.That(Vector3.Distance(t.localPosition, Vector3.zero), Is.LessThan(Tolerance), t.name);
                Assert.That(Quaternion.Angle(t.localRotation, Quaternion.identity), Is.LessThan(0.01f), t.name);
            }
        }

        [Test]
        public void OneMeterCubeMeasuresOneUnit()
        {
            Bounds body = SubMeshBounds("TestCube_Body");
            Assert.That(Vector3.Distance(body.size, Vector3.one), Is.LessThan(Tolerance));
            Assert.That(Vector3.Distance(body.center, Vector3.zero), Is.LessThan(Tolerance));
        }

        [TestCase("TestCube_Front", 0f, 0f, 0.75f)]
        [TestCase("TestCube_Up", 0f, 0.625f, 0f)]
        [TestCase("TestCube_Right", 0.5625f, 0f, 0f)]
        public void MarkerPointsToExpectedAxis(string material, float x, float y, float z)
        {
            Vector3 center = SubMeshBounds(material).center;
            Assert.That(Vector3.Distance(center, new Vector3(x, y, z)), Is.LessThan(Tolerance), $"{center}");
        }

        [Test]
        public void MaterialsUseUrp()
        {
            Assert.That(renderer.sharedMaterials, Has.Length.EqualTo(4));
            Assert.That(
                renderer.sharedMaterials.Select(m => m.shader.name),
                Is.All.EqualTo("Universal Render Pipeline/Lit"));
        }

        [Test]
        public void SceneIsInBuild()
        {
            Assert.That(
                EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path),
                Is.EqualTo(new[] { ProjectPaths.CubeScene }));
        }

        private Bounds SubMeshBounds(string material)
        {
            int index = System.Array.FindIndex(renderer.sharedMaterials, m => m.name == material);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"Falta el material {material}");
            return mesh.GetSubMesh(index).bounds;
        }
    }
}
