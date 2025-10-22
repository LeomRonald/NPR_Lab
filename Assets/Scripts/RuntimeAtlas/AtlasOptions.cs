using UnityEngine;

namespace RuntimeAtlas
{
    public enum AtlasStorageKind
    {
        Texture2D,
        Texture2DArray
    }

    public sealed class AtlasOptions
    {
        // Page/setup
        public int pageWidth = 2048;
        public int pageHeight = 2048;
        public int maxPages = 8; // soft cap
        public int padding = 1;  // bleed will fill this padding
        public bool mipmaps = false;
        public bool sRGB = true;
        public bool allowRotation = false; // keep false for simplicity on GLES uploader
        public AtlasStorageKind storageKind = AtlasStorageKind.Texture2D;
        public TextureFormat textureFormat = TextureFormat.RGBA32; // runtime-writable
        public FilterMode filterMode = FilterMode.Bilinear;
        public TextureWrapMode wrapMode = TextureWrapMode.Clamp;

        // Debug label
        public string label = "Atlas";

        public static AtlasOptions CreateAndroidUIDefaults()
        {
            return new AtlasOptions
            {
                label = "UI",
                pageWidth = 2048,
                pageHeight = 2048,
                maxPages = 8,
                padding = 1,
                mipmaps = false,
                sRGB = true,
                allowRotation = false,
                storageKind = AtlasStorageKind.Texture2D,
                textureFormat = TextureFormat.RGBA32,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
        }

        public static AtlasOptions CreateAndroidVFXDefaults()
        {
            return new AtlasOptions
            {
                label = "VFX",
                pageWidth = 1024,
                pageHeight = 1024,
                maxPages = 16,
                padding = 1,
                mipmaps = true,
                sRGB = true,
                allowRotation = false,
                storageKind = AtlasStorageKind.Texture2D,
                textureFormat = TextureFormat.RGBA32,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
        }
    }
}
