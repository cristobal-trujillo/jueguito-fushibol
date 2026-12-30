# Estado

**Etapa 0, en curso.**

| Criterio | Estado |
|---|---|
| Cubo de Blender llega a Unity con escala y orientación correctas | FBX generado y validado en Blender. Falta ejecutar las pruebas de importación en Unity |
| La nube genera un ZIP cuyo .exe muestra el cubo | Flujo escrito, sin ejecutar |
| Las pruebas corren en cada pull request | Flujo escrito, sin ejecutar |

Comprobado: el C# compila contra las DLL de Unity 6000.3.31f1. Eso no equivale a ejecutarlo.

## Cómo continuar

1. Crear los secretos (ver COMO_COMPILAR.md) y abrir el primer pull request.
2. Con `tests` en verde, ejecutar `build-windows`.
3. Incorporar al repositorio el artefacto `proyecto-generado` (ajustes, escena, URP y .meta).
4. Cristobal abre el .exe en su PC y aprueba la etapa.
5. Seguir con la Etapa 1.
