using System.Collections.Generic;
using UnityEngine;

namespace WeDraw.Coloring
{
    [CreateAssetMenu(menuName = "WeDraw/Coloring Picture")]
    public sealed class ColoringPicture : ScriptableObject
    {
        public string saveId;
        public Sprite originalSprite;
        public Texture2D regions;
        public Material fillMaterial;
        public int backgroundRegion;
        public int[] completionRegions;
        public Rect artworkUv = new Rect(0, 0, 1, 1);
        public ColoringPicture previousArtwork;
        public Texture2D thumbnailInk, blankPreview;
        [System.NonSerialized] int[] labels;
        [System.NonSerialized] int[][] cells;

        public bool CountsForCompletion(int region) => region > 0 && region != backgroundRegion &&
            (completionRegions == null || completionRegions.Length == 0 || System.Array.IndexOf(completionRegions, region) >= 0);
        public int CompletionRegionCount => completionRegions != null && completionRegions.Length > 0
            ? completionRegions.Length : Cells.Length - (backgroundRegion > 0 ? 1 : 0);
        public int Width => regions.width;
        public int Height => regions.height;
        public int[][] Cells { get { Prepare(); return cells; } }
        public int LabelAt(int index) { Prepare(); return labels[index]; }

        public void InvalidateRegionCache() { labels = null; cells = null; }
        void OnValidate() { InvalidateRegionCache(); }

        void Prepare()
        {
            if (labels != null && cells != null) return;
            var colors = regions.GetPixels32();
            labels = new int[colors.Length];
            int count = 0;
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = colors[i].r | (colors[i].g << 8);
                count = Mathf.Max(count, labels[i]);
            }
            var lists = new List<int>[count];
            for (int i = 0; i < count; i++) lists[i] = new List<int>();
            for (int i = 0; i < labels.Length; i++)
                if (labels[i] > 0) lists[labels[i] - 1].Add(i);
            cells = new int[count][];
            for (int i = 0; i < count; i++) cells[i] = lists[i].ToArray();
        }

        public int Resolve(ref Vector2 uv)
        {
            if (uv.x < 0 || uv.y < 0 || uv.x > 1 || uv.y > 1) return 0;
            Prepare();
            int x = Mathf.Min((int)(uv.x * Width), Width - 1);
            int y = Mathf.Min((int)(uv.y * Height), Height - 1);
            int label = labels[y * Width + x];
            if (label > 0) return label;
            int radius = Mathf.Clamp(Mathf.CeilToInt(Mathf.Min(Width, Height) * .018f), 1, 14);
            int best = -1, distance = radius * radius + 1;
            for (int py = Mathf.Max(0, y - radius); py <= Mathf.Min(Height - 1, y + radius); py++)
            for (int px = Mathf.Max(0, x - radius); px <= Mathf.Min(Width - 1, x + radius); px++)
            {
                int square = (px - x) * (px - x) + (py - y) * (py - y);
                if (labels[py * Width + px] > 0 && square < distance)
                { best = py * Width + px; distance = square; }
            }
            if (best < 0) return 0;
            uv = new Vector2((best % Width + .5f) / Width, (best / Width + .5f) / Height);
            return labels[best];
        }
    }
}
