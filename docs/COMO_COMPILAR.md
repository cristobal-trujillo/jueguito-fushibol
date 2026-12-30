# Cómo compilar

## En la nube (camino principal)

1. En GitHub: Settings > Secrets and variables > Actions > New repository secret.
2. Crea `UNITY_EMAIL` y `UNITY_PASSWORD` con los datos de una cuenta de Unity que cumpla las
   condiciones de Unity Personal y **no tenga verificación en dos pasos**. GameCI no puede
   responder un código. Si tu cuenta principal la usa, no la desactives: crea otra para esto.
3. Actions > build-windows > Run workflow. El ZIP queda en el artefacto `JueguitoFushibol-win64`.

Con Unity Pro agrega también `UNITY_SERIAL`; GameCI pasa a usar la licencia por número de serie.

`UNITY_LICENSE` (archivo .ulf) no se usa: ver DECISIONES.md, punto 4.

| Flujo | Cuándo corre | Qué entrega |
|---|---|---|
| `art` | Pull requests que tocan `art/`, o a mano | FBX validados y vistas previas |
| `tests` | Cada pull request, o a mano | Resultados de EditMode y PlayMode |
| `build-windows` | Cambios de `game/` en `main`, o a mano | ZIP, y captura del .exe abierto en Windows |

## Arte en local

Con el Blender indicado en `art/blender/blender.env`:

    blender --background --factory-startup --python-exit-code 1 --python art/blender/build_all.py -- --out build/art
    blender --background --factory-startup --python-exit-code 1 --python art/tests/validate_fbx.py -- --dir build/art/models

También sirve el módulo `bpy` 5.2.6 de PyPI con Python 3.13: se cambia `blender ... --python` por `python`.

## Juego en local

Con Unity 6000.3.31f1 y el módulo Windows Build Support (Mono):

    Unity -batchmode -quit -projectPath game -buildTarget StandaloneWindows64 -executeMethod JueguitoFushibol.EditorTools.BuildScript.BuildWindows -logFile -

El resultado queda en `build/StandaloneWindows64`. Desde el editor, el menú
"Jueguito Fushibol > Preparar proyecto" regenera ajustes y escena.
