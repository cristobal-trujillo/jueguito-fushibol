using System.Collections;
using JueguitoFushibol.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace JueguitoFushibol.Tests
{
    public sealed class TurntableTests
    {
        [UnityTest]
        public IEnumerator RotatesOnlyAroundVerticalAxis()
        {
            var target = new GameObject("Prueba");
            target.AddComponent<Turntable>();
            float limit = Time.time + 0.3f;
            while (Time.time < limit)
            {
                yield return null;
            }

            Assert.That(target.transform.eulerAngles.y, Is.InRange(3f, 90f));
            Assert.That(Vector3.Angle(target.transform.up, Vector3.up), Is.LessThan(0.01f));
            Object.Destroy(target);
        }
    }
}
