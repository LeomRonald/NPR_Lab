using System;
using System.Collections.Generic;
using UnityEngine;

namespace RuntimeAtlas
{
    // A light-weight MaxRects implementation with Best Short Side Fit heuristic.
    internal sealed class MaxRectsPacker
    {
        public int Width { get; }
        public int Height { get; }
        public int Padding { get; }
        public bool AllowRotation { get; }

        private readonly List<RectInt> freeRects = new List<RectInt>();
        private readonly List<RectInt> usedRects = new List<RectInt>();

        public MaxRectsPacker(int width, int height, int padding, bool allowRotation)
        {
            if (width <= 0 || height <= 0) throw new ArgumentException("Invalid page size");
            Width = width;
            Height = height;
            Padding = Mathf.Max(0, padding);
            AllowRotation = allowRotation;
            freeRects.Add(new RectInt(0, 0, width, height));
        }

        public bool TryInsert(int w, int h, out RectInt placed, out bool rotated)
        {
            // Include padding around content
            int reqW = w + Padding * 2;
            int reqH = h + Padding * 2;

            int bestShortSide = int.MaxValue;
            int bestLongSide = int.MaxValue;
            int bestIndex = -1;
            bool bestRot = false;
            RectInt bestNode = new RectInt();

            for (int i = 0; i < freeRects.Count; i++)
            {
                var r = freeRects[i];

                if (r.width >= reqW && r.height >= reqH)
                {
                    int leftoverHoriz = r.width - reqW;
                    int leftoverVert = r.height - reqH;
                    int shortSide = Mathf.Min(leftoverHoriz, leftoverVert);
                    int longSide = Mathf.Max(leftoverHoriz, leftoverVert);
                    if (shortSide < bestShortSide || (shortSide == bestShortSide && longSide < bestLongSide))
                    {
                        bestNode = new RectInt(r.x, r.y, reqW, reqH);
                        bestShortSide = shortSide;
                        bestLongSide = longSide;
                        bestIndex = i;
                        bestRot = false;
                    }
                }

                if (AllowRotation && r.width >= reqH && r.height >= reqW)
                {
                    int leftoverHoriz = r.width - reqH;
                    int leftoverVert = r.height - reqW;
                    int shortSide = Mathf.Min(leftoverHoriz, leftoverVert);
                    int longSide = Mathf.Max(leftoverHoriz, leftoverVert);
                    if (shortSide < bestShortSide || (shortSide == bestShortSide && longSide < bestLongSide))
                    {
                        bestNode = new RectInt(r.x, r.y, reqH, reqW);
                        bestShortSide = shortSide;
                        bestLongSide = longSide;
                        bestIndex = i;
                        bestRot = true;
                    }
                }
            }

            if (bestIndex == -1)
            {
                placed = default;
                rotated = false;
                return false;
            }

            PlaceRect(bestNode);
            placed = bestNode;
            rotated = bestRot;
            return true;
        }

        public void Free(RectInt rect)
        {
            if (rect.width <= 0 || rect.height <= 0) return;
            // Clip to page bounds to be safe
            rect = RectIntIntersection(rect, new RectInt(0, 0, Width, Height));
            if (rect.width <= 0 || rect.height <= 0) return;

            freeRects.Add(rect);
            MergeFreeList();
        }

        private void PlaceRect(RectInt node)
        {
            for (int i = 0; i < freeRects.Count; i++)
            {
                if (SplitFreeNode(freeRects[i], node))
                {
                    freeRects.RemoveAt(i);
                    i--;
                }
            }

            PruneFreeList();
            usedRects.Add(node);
        }

        private static bool IsIntersecting(in RectInt a, in RectInt b)
        {
            return !(b.x >= a.xMax || b.xMax <= a.x || b.y >= a.yMax || b.yMax <= a.y);
        }

        private bool SplitFreeNode(RectInt freeNode, RectInt usedNode)
        {
            if (!IsIntersecting(freeNode, usedNode))
                return false;

            if (usedNode.x > freeNode.x && usedNode.x < freeNode.xMax)
            {
                var newRect = new RectInt(freeNode.x, freeNode.y, usedNode.x - freeNode.x, freeNode.height);
                freeRects.Add(newRect);
            }
            if (usedNode.xMax < freeNode.xMax)
            {
                var newRect = new RectInt(usedNode.xMax, freeNode.y, freeNode.xMax - usedNode.xMax, freeNode.height);
                freeRects.Add(newRect);
            }
            if (usedNode.y > freeNode.y && usedNode.y < freeNode.yMax)
            {
                var newRect = new RectInt(freeNode.x, freeNode.y, freeNode.width, usedNode.y - freeNode.y);
                freeRects.Add(newRect);
            }
            if (usedNode.yMax < freeNode.yMax)
            {
                var newRect = new RectInt(freeNode.x, usedNode.yMax, freeNode.width, freeNode.yMax - usedNode.yMax);
                freeRects.Add(newRect);
            }

            return true;
        }

        private void PruneFreeList()
        {
            for (int i = 0; i < freeRects.Count; i++)
            {
                var a = freeRects[i];
                for (int j = i + 1; j < freeRects.Count; j++)
                {
                    var b = freeRects[j];
                    if (Contains(a, b))
                    {
                        freeRects.RemoveAt(j);
                        j--;
                    }
                    else if (Contains(b, a))
                    {
                        freeRects.RemoveAt(i);
                        i--;
                        break;
                    }
                }
            }
        }

        private void MergeFreeList()
        {
            bool merged;
            do
            {
                merged = false;
                for (int i = 0; i < freeRects.Count; i++)
                {
                    for (int j = i + 1; j < freeRects.Count; j++)
                    {
                        var a = freeRects[i];
                        var b = freeRects[j];
                        if (a.x == b.x && a.width == b.width && (a.yMax == b.y || b.yMax == a.y))
                        {
                            // Vertical merge
                            var y = Math.Min(a.y, b.y);
                            var h = a.height + b.height;
                            freeRects[i] = new RectInt(a.x, y, a.width, h);
                            freeRects.RemoveAt(j);
                            merged = true;
                            goto Outer;
                        }
                        if (a.y == b.y && a.height == b.height && (a.xMax == b.x || b.xMax == a.x))
                        {
                            // Horizontal merge
                            var x = Math.Min(a.x, b.x);
                            var w = a.width + b.width;
                            freeRects[i] = new RectInt(x, a.y, w, a.height);
                            freeRects.RemoveAt(j);
                            merged = true;
                            goto Outer;
                        }
                    }
                }
            Outer: ;
            } while (merged);

            PruneFreeList();
        }

        private static bool Contains(in RectInt a, in RectInt b)
        {
            return b.x >= a.x && b.y >= a.y && b.xMax <= a.xMax && b.yMax <= a.yMax;
        }

        private static RectInt RectIntIntersection(in RectInt a, in RectInt b)
        {
            int x1 = Math.Max(a.x, b.x);
            int y1 = Math.Max(a.y, b.y);
            int x2 = Math.Min(a.xMax, b.xMax);
            int y2 = Math.Min(a.yMax, b.yMax);
            return x2 > x1 && y2 > y1 ? new RectInt(x1, y1, x2 - x1, y2 - y1) : new RectInt(0, 0, 0, 0);
        }
    }
}
