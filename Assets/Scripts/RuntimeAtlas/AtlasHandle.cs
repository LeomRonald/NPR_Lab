using UnityEngine;

namespace RuntimeAtlas
{
    public struct AtlasHandle
    {
        public Texture texture;     // Texture2D or Texture2DArray
        public Rect uv;             // For Texture2D atlases
        public int layer;           // For Texture2DArray
        public Vector2 pivot;       // Optional metadata
        public Vector4 border;      // Optional nine-slice
        public bool rotated;
        public int pageIndex;
        public string group;        // Owning group id

        public bool isValid => texture != null;
    }
}
