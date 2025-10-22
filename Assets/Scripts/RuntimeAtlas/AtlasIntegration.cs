using UnityEngine;

namespace RuntimeAtlas
{
    public static class AtlasIntegration
    {
        public static Sprite CreateSpriteFromHandle(in AtlasHandle handle, Vector2 pixelsPerUnit = default)
        {
            if (!handle.isValid || !(handle.texture is Texture2D tex)) return null;
            var r = new Rect(
                handle.uv.x * tex.width,
                handle.uv.y * tex.height,
                handle.uv.width * tex.width,
                handle.uv.height * tex.height
            );
            if (pixelsPerUnit == default) pixelsPerUnit = Vector2.one * 100f;
            return Sprite.Create(tex, r, handle.pivot, pixelsPerUnit.x, 0, SpriteMeshType.Tight, handle.border);
        }

        public static void ApplyToMaterial(in AtlasHandle handle, Material mat, string textureProperty = "_MainTex")
        {
            if (!handle.isValid) return;
            mat.SetTexture(textureProperty, handle.texture);
            if (handle.texture is Texture2D)
            {
                mat.SetTextureScale(textureProperty, new Vector2(handle.uv.width, handle.uv.height));
                mat.SetTextureOffset(textureProperty, new Vector2(handle.uv.x, handle.uv.y));
            }
        }
    }
}
