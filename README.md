# Jueguito Fushibol

Fútbol 7 en 3D para Windows, una persona contra la máquina. Hecho con Unity 6.3 LTS; los
modelos y animaciones se generan con scripts de Blender en la nube.

Estado actual: **Etapa 0, base técnica**. Todavía no hay partido: el ejecutable muestra un cubo
de prueba. Ver [docs/ESTADO.md](docs/ESTADO.md).

## Probar el ejecutable

1. En GitHub, abre Actions > build-windows y la última ejecución correcta.
2. Descarga el artefacto `JueguitoFushibol-win64` y descomprime el ZIP completo.
3. Abre `JueguitoFushibol.exe`. El .exe no funciona si lo separas de sus carpetas.

Windows puede mostrar una advertencia de SmartScreen porque el ejecutable no está firmado:
"Más información" > "Ejecutar de todas formas".

## Desarrollo

- [Cómo compilar](docs/COMO_COMPILAR.md)
- [Decisiones técnicas](docs/DECISIONES.md)
- [Recursos de terceros](THIRD_PARTY.md)
