using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace JueguitoFushibol.Gameplay
{
    /// <summary>
    /// Prueba automática del ejecutable: con "-smokeTest captura.png" guarda una imagen,
    /// comprueba que se ven los tres marcadores del cubo y sale con 0 (bien) o 3 (mal).
    /// Sin ese argumento no hace nada.
    /// </summary>
    public sealed class SmokeTest : MonoBehaviour
    {
        private const string Argument = "-smokeTest";
        private const int WarmupFrames = 30;
        private const int MinPixels = 200;

        [SerializeField] private Turntable turntable;

        private bool errorLogged;

        public void Configure(Turntable target) => turntable = target;

        private IEnumerator Start()
        {
            string path = GetArgument();
            if (path == null)
            {
                yield break;
            }

            Application.logMessageReceived += OnLog;
            if (turntable != null)
            {
                turntable.enabled = false;
                turntable.transform.rotation = Quaternion.identity;
            }

            for (int i = 0; i < WarmupFrames; i++)
            {
                yield return null;
            }

            yield return new WaitForEndOfFrame();
            Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(path, shot.EncodeToPNG());
            bool visible = MarkersVisible(shot.GetPixels32());
            Destroy(shot);

            Debug.Log($"[smoke] marcadores visibles: {visible}, errores: {errorLogged}, " +
                      $"GPU: {SystemInfo.graphicsDeviceName}");
            Application.Quit(visible && !errorLogged ? 0 : 3);
        }

        private void OnDestroy() => Application.logMessageReceived -= OnLog;

        private void OnLog(string message, string stackTrace, LogType type)
        {
            errorLogged |= type is LogType.Error or LogType.Exception or LogType.Assert;
        }

        private static bool MarkersVisible(Color32[] pixels)
        {
            int red = 0, green = 0, blue = 0;
            foreach (Color32 p in pixels)
            {
                if (p.r > 90 && p.r > 2 * p.g && p.r > 2 * p.b) red++;
                else if (p.g > 90 && p.g > 1.5f * p.r && p.g > 1.5f * p.b) green++;
                else if (p.b > 90 && p.b > 2 * p.r && p.b > 1.3f * p.g) blue++;
            }

            Debug.Log($"[smoke] píxeles rojo {red}, verde {green}, azul {blue}");
            return red >= MinPixels && green >= MinPixels && blue >= MinPixels;
        }

        private static string GetArgument()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, Argument);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }
    }
}
