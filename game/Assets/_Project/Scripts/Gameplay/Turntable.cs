using UnityEngine;

namespace JueguitoFushibol.Gameplay
{
    /// <summary>Gira el objeto sobre su eje vertical para verlo por todos los lados.</summary>
    public sealed class Turntable : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 30f;

        private void Update()
        {
            transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);
        }
    }
}
