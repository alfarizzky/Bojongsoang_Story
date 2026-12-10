#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BojongsoangStory.EditorTools
{
    /// <summary>
    /// Automatically imports all backgrounds and character sprites inside
    /// Assets/Resources/Images/ as crisp 2D UI Sprites without mipmap blur.
    /// </summary>
    public class VNAssetImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (string.IsNullOrEmpty(assetPath)) return;
            string normalized = assetPath.Replace('\\', '/');
            if (!normalized.StartsWith("Assets/Resources/Images/")) return;

            TextureImporter importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}
#endif
