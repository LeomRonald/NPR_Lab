using System.Collections.Generic;
using UnityEngine;

namespace RuntimeAtlas
{
    public sealed class AtlasManager : MonoBehaviour
    {
        private static AtlasManager _instance;
        public static AtlasManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("AtlasManager");
                    _instance = go.AddComponent<AtlasManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        private readonly Dictionary<string, AtlasGroup> groups = new Dictionary<string, AtlasGroup>();

        public void Configure(string groupName, AtlasOptions options)
        {
            if (groups.ContainsKey(groupName))
            {
                Debug.LogWarning($"Group {groupName} already configured.");
                return;
            }
            groups[groupName] = new AtlasGroup(groupName, options);
        }

        public AtlasHandle Request(string groupName, object key, Texture2D tex, Vector2 pivot, Vector4 border)
        {
            if (!groups.TryGetValue(groupName, out var g))
            {
                Debug.LogWarning($"Group {groupName} not found; creating with defaults.");
                var options = AtlasOptions.CreateAndroidUIDefaults();
                Configure(groupName, options);
                g = groups[groupName];
            }

            if (g.TryGet(key, out var handle))
            {
                return handle;
            }
            return g.Add(key, tex, pivot, border);
        }

        public void Release(in AtlasHandle handle, object key)
        {
            if (handle.isValid && groups.TryGetValue(handle.group, out var g))
            {
                g.Release(key);
            }
        }

        public IReadOnlyList<AtlasPage> GetPages(string groupName)
        {
            if (!groups.TryGetValue(groupName, out var g)) return System.Array.Empty<AtlasPage>();
            return (IReadOnlyList<AtlasPage>)g.Pages;
        }

        // Bootstrap some sensible defaults for Android GLES3.1 URP
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitDefaults()
        {
            var mgr = Instance;
            // UI group
            mgr.Configure("UI", AtlasOptions.CreateAndroidUIDefaults());
            // VFX group (Texture2DArray per page for stability)
            mgr.Configure("VFX", AtlasOptions.CreateAndroidVFXDefaults());
        }
    }
}
