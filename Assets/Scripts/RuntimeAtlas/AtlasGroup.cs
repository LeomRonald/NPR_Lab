using System.Collections.Generic;
using UnityEngine;

namespace RuntimeAtlas
{
    internal sealed class AtlasGroup
    {
        public readonly string GroupName;
        public readonly AtlasOptions Options;
        private readonly List<AtlasPage> pages = new List<AtlasPage>();

        private class Entry
        {
            public AtlasPage page;
            public RectInt rect; // including padding
            public int refCount;
            public bool rotated;
            public Vector2 pivot;
            public Vector4 border;
        }

        private readonly Dictionary<object, Entry> keyToEntry = new Dictionary<object, Entry>();

        public AtlasGroup(string groupName, AtlasOptions options)
        {
            GroupName = groupName;
            Options = options;
        }

        private AtlasPage CreatePage()
        {
            var page = new AtlasPage(pages.Count, Options);
            pages.Add(page);
            return page;
        }

        public bool TryGet(object key, out AtlasHandle handle)
        {
            if (keyToEntry.TryGetValue(key, out var e))
            {
                e.refCount++;
                handle = MakeHandle(e);
                return true;
            }
            handle = default;
            return false;
        }

        public AtlasHandle Add(object key, Texture2D tex, Vector2 pivot, Vector4 border)
        {
            if (keyToEntry.TryGetValue(key, out var existed))
            {
                existed.refCount++;
                return MakeHandle(existed);
            }

            AtlasPage target = null;
            RectInt rect = new RectInt();
            bool rotated = false;

            for (int i = 0; i < pages.Count; i++)
            {
                if (pages[i].TryAlloc(tex, out rect, out rotated))
                {
                    target = pages[i];
                    break;
                }
            }

            if (target == null)
            {
                if (pages.Count >= Options.maxPages)
                {
                    Debug.LogWarning($"AtlasGroup {GroupName} reached max pages {Options.maxPages}");
                    return default;
                }
                target = CreatePage();
                if (!target.TryAlloc(tex, out rect, out rotated))
                {
                    Debug.LogWarning("Failed to allocate even on a fresh page. Too big?");
                    return default;
                }
            }

            // Upload texture to page
            int layer = target.GetLayerForArray();
            RuntimeUploader.Upload(tex, target.Texture, layer, rect, Options.padding, rotated);

            var entry = new Entry
            {
                page = target,
                rect = rect,
                refCount = 1,
                rotated = rotated,
                pivot = pivot,
                border = border
            };
            keyToEntry[key] = entry;

            return MakeHandle(entry);
        }

        public void Release(object key)
        {
            if (!keyToEntry.TryGetValue(key, out var e)) return;
            e.refCount--;
            if (e.refCount <= 0)
            {
                e.page.Free(e.rect);
                keyToEntry.Remove(key);
            }
        }

        private AtlasHandle MakeHandle(Entry e)
        {
            var uv = new Rect(
                (float)(e.rect.x + Options.padding) / Options.pageWidth,
                (float)(e.rect.y + Options.padding) / Options.pageHeight,
                (float)(e.rect.width - Options.padding * 2) / Options.pageWidth,
                (float)(e.rect.height - Options.padding * 2) / Options.pageHeight
            );

            return new AtlasHandle
            {
                texture = e.page.Texture,
                uv = uv,
                layer = e.page.GetLayerForArray(),
                pivot = e.pivot,
                border = e.border,
                rotated = e.rotated,
                pageIndex = e.page.PageIndex,
                group = GroupName
            };
        }

        public IReadOnlyList<AtlasPage> Pages => pages;
    }
}
