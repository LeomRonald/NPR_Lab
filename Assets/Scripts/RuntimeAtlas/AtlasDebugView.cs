using UnityEngine;
using UnityEngine.UI;

namespace RuntimeAtlas
{
    // Simple overlay to visualize current atlas pages for a group
    public sealed class AtlasDebugView : MonoBehaviour
    {
        public string groupName = "UI";
        public RawImage targetImage;
        public Text pageLabel;
        private int pageIdx = 0;

        private void Update()
        {
            var pages = AtlasManager.Instance.GetPages(groupName);
            if (pages.Count == 0) return;

            if (pageIdx >= pages.Count) pageIdx = pages.Count - 1;
            if (pageIdx < 0) pageIdx = 0;

            if (targetImage != null)
            {
                targetImage.texture = pages[pageIdx].Texture;
            }
            if (pageLabel != null)
            {
                pageLabel.text = $"{groupName} Page {pageIdx} ({pages[pageIdx].Texture.width}x{pages[pageIdx].Texture.height})";
            }
        }

        public void NextPage()
        {
            pageIdx++;
        }

        public void PrevPage()
        {
            pageIdx--;
        }
    }
}
