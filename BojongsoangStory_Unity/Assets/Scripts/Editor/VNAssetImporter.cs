#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BojongsoangStory.EditorTools
{
    /// <summary>
    /// Automatically imports all backgrounds, splash arts, character sprites, and pixel-art HUD icons
    /// inside Assets/Resources/Images/ as crisp 2D UI Sprites.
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
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;

            if (normalized.StartsWith("Assets/Resources/Images/HUD/"))
            {
                // Crisp pixel-art HUD icons (icon_uang & 6 Love Heart states)
                importer.filterMode = FilterMode.Point;
                importer.maxTextureSize = 512;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }
            else
            {
                importer.filterMode = FilterMode.Bilinear;
                importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
            }
        }
    }
}
#endif
