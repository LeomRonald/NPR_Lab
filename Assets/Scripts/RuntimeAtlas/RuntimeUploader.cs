using UnityEngine;

namespace RuntimeAtlas
{
    internal static class RuntimeUploader
    {
        // Copy src into dest page with 1px bleed padding. Rotation not implemented.
        public static void Upload(Texture2D src, Texture dest, int destLayer, RectInt dstRect, int padding, bool rotated)
        {
            if (rotated)
            {
                Debug.LogWarning("Rotation upload is not implemented; rotation disabled in options is recommended.");
            }

            int dstX = dstRect.x + padding;
            int dstY = dstRect.y + padding;

            // Core copy
            Graphics.CopyTexture(src, 0, 0, 0, 0, src.width, src.height, dest, destLayer, 0, dstX, dstY);

            if (padding <= 0) return;

            // Bleed edges by 1px using CopyTexture of strips
            int w = src.width;
            int h = src.height;

            // Left column -> left padding
            Graphics.CopyTexture(src, 0, 0, 0, 0, 1, h, dest, destLayer, 0, dstX - 1, dstY);
            // Right column -> right padding
            Graphics.CopyTexture(src, 0, 0, w - 1, 0, 1, h, dest, destLayer, 0, dstX + w, dstY);
            // Bottom row -> bottom padding
            Graphics.CopyTexture(src, 0, 0, 0, 0, w, 1, dest, destLayer, 0, dstX, dstY - 1);
            // Top row -> top padding
            Graphics.CopyTexture(src, 0, 0, 0, h - 1, w, 1, dest, destLayer, 0, dstX, dstY + h);

            // Corners - copy single pixels
            Graphics.CopyTexture(src, 0, 0, 0, 0, 1, 1, dest, destLayer, 0, dstX - 1, dstY - 1);                 // bottom-left
            Graphics.CopyTexture(src, 0, 0, w - 1, 0, 1, 1, dest, destLayer, 0, dstX + w, dstY - 1);           // bottom-right
            Graphics.CopyTexture(src, 0, 0, 0, h - 1, 1, 1, dest, destLayer, 0, dstX - 1, dstY + h);           // top-left
            Graphics.CopyTexture(src, 0, 0, w - 1, h - 1, 1, 1, dest, destLayer, 0, dstX + w, dstY + h);       // top-right
        }
    }
}
