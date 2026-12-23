using UnityEditor;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    public class DzAssetPostprocessor : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/Resources/Art/Converted/")) return;
            var importer = (ModelImporter)assetImporter;
            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.importAnimation = true;
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.meshCompression = ModelImporterMeshCompression.Medium;
            importer.isReadable = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        }

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Art/Textures/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.mipmapEnabled = true;
            ti.maxTextureSize = assetPath.Contains("2k") ? 2048 : 1024;
            ti.textureCompression = TextureImporterCompression.Compressed;
            ti.wrapMode = TextureWrapMode.Repeat;
            // Tangent-space normal maps must import as NormalMap so UnpackNormalScale is correct.
            bool isNormal = assetPath.Contains("_nor_gl") || assetPath.Contains("_normal");
            if (isNormal)
            {
                ti.textureType = TextureImporterType.NormalMap;
            }
            else if (assetPath.Contains("_arm") || assetPath.Contains("_orm"))
            {
                ti.sRGBTexture = false;
            }
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Audio/Authored/")) return;
            var ai = (AudioImporter)assetImporter;
            var s = ai.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = 0.72f;
            ai.defaultSampleSettings = s;
        }
    }
}
