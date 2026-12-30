using UnityEditor;

namespace JueguitoFushibol.EditorTools
{
    /// <summary>
    /// Configura la importación de los FBX generados por Blender. Los materiales URP los
    /// asigna el propio paquete de URP cuando el proyecto ya usa ese pipeline.
    /// Al cambiar una regla hay que subir la versión para que Unity reimporte.
    /// </summary>
    public sealed class ModelImportSettings : AssetPostprocessor
    {
        public override uint GetVersion() => 1;

        private void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(ProjectPaths.Models + "/"))
            {
                return;
            }

            var importer = (ModelImporter)assetImporter;
            importer.globalScale = 1f;
            importer.useFileScale = true;
            // La conversión de ejes ya viene aplicada en la malla desde Blender.
            importer.bakeAxisConversion = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importVisibility = false;
            importer.importBlendShapes = false;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.isReadable = false;
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.importNormals = ModelImporterNormals.Import;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
        }
    }
}
