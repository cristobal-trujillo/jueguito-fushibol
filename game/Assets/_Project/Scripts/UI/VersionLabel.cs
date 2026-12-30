using UnityEngine;

namespace JueguitoFushibol.UI
{
    /// <summary>Rótulo provisional de la Etapa 0. Se reemplaza por la interfaz real.</summary>
    public sealed class VersionLabel : MonoBehaviour
    {
        private GUIStyle style;

        private void OnGUI()
        {
            style ??= new GUIStyle(GUI.skin.label) { normal = { textColor = Color.white } };
            style.fontSize = Mathf.Max(16, Screen.height / 36);
            GUI.Label(
                new Rect(20f, 16f, Screen.width - 40f, Screen.height * 0.25f),
                $"{Application.productName} {Application.version}\n" +
                "Etapa 0: azul = frente, verde = arriba, rojo = derecha",
                style);
        }
    }
}
