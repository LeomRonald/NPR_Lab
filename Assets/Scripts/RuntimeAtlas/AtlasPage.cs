using UnityEngine;

namespace RuntimeAtlas
{
    internal sealed class AtlasPage
    {
        public readonly int PageIndex;
        public readonly AtlasOptions Options;
        public readonly Texture Texture;
        public readonly MaxRectsPacker Packer;

        public AtlasPage(int pageIndex, AtlasOptions options)
        {
            PageIndex = pageIndex;
            Options = options;
            Packer = new MaxRectsPacker(options.pageWidth, options.pageHeight, options.padding, options.allowRotation);

            if (options.storageKind == AtlasStorageKind.Texture2D)
            {
                var tex2D = new Texture2D(options.pageWidth, options.pageHeight, options.textureFormat, options.mipmaps, !options.sRGB);
                tex2D.filterMode = options.filterMode;
                tex2D.wrapMode = options.wrapMode;
                tex2D.Apply(false, false);
                Texture = tex2D;
            }
            else
            {
                var texArray = new Texture2DArray(options.pageWidth, options.pageHeight, 1, options.textureFormat, options.mipmaps, !options.sRGB);
                texArray.filterMode = options.filterMode;
                texArray.wrapMode = options.wrapMode;
                Texture = texArray;
            }
        }

        public int GetLayerForArray()
        {
            if (Texture is Texture2DArray) return 0; // Single-layer per page in this simple model
            return 0;
        }

        public bool TryAlloc(Texture2D src, out RectInt rect, out bool rotated)
        {
            return Packer.TryInsert(src.width, src.height, out rect, out rotated);
        }

        public void Free(RectInt rect)
        {
            Packer.Free(rect);
        }
    }
}
