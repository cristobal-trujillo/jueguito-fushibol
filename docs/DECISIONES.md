# Decisiones técnicas

1. **Versiones fijas.** Unity 6000.3.31f1, Blender 5.2.6 LTS, unity-builder v6.0.1,
   unity-test-runner v4.4.1 y game-ci/cli v0.1.86. Las acciones se fijan por SHA de commit. La
   imagen `unityci/editor:ubuntu-6000.3.31f1-windows-mono-4.0.0` existe en Docker Hub.
2. **Ejes.** En Blender el frente es -Y, arriba +Z y la derecha -X. La exportación hornea la
   conversión en la malla: en Unity queda frente +Z, arriba +Y, derecha +X, escala 1, sin rotación.
3. **FBX reproducibles.** El exportador de Blender escribe la hora y usa `hash()` con sal
   aleatoria. `common.py` fija ambos, así dos corridas dan archivos idénticos.
4. **Licencia sin .ulf.** El plan pedía `UNITY_LICENSE`. Unity ya no permite la activación manual
   de licencias Personal, y un .ulf queda atado al PC que lo pidió. GameCI activa la licencia
   Personal con `UNITY_EMAIL` y `UNITY_PASSWORD`, y la devuelve al terminar. Fuente:
   `dist/platforms/ubuntu/steps/activate.sh` de game-ci/cli v0.1.86.
5. **Escenas y ajustes por código.** `ProjectSetup.EnsureAll` crea URP, ajustes y escena. La
   compilación y las pruebas lo ejecutan siempre.
6. **GUID estables.** `tools/make_metas.py` crea los .meta que falten a partir de la ruta.
7. **Prueba del ejecutable.** Un runner de Windows abre el .exe con `-smokeTest`, guarda una
   captura y exige ver los tres marcadores. Usa Direct3D 11 por software porque no hay GPU, así
   que no sirve para medir rendimiento.
8. **Forks.** Los pull requests de forks no ejecutan Unity, porque no reciben secretos.
9. **Repositorio público y cuotas.** Cristobal decidió dejarlo público. En repositorios públicos los
   minutos de los runners estándar de GitHub Actions son gratuitos; Git LFS incluye 10 GB. Los
   artefactos caducan entre 3 y 14 días. Los secretos no se muestran ni llegan a los forks.
