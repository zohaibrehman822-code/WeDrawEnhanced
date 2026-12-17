using System.Collections.Generic;
using UnityEngine;

namespace WeDraw.Coloring
{
    // The existing Fill mode's Crayon button selects its glitter effect.
    internal sealed class FillGlitter
    {
        const int Cell = 12;
        struct Sparkle { public int x, y; public float radius, brightness; }
        readonly Sparkle[] sparkles;
        readonly List<int>[] grid;
        readonly int columns;

        public FillGlitter(int width, int height)
        {
            columns = Mathf.CeilToInt(width / (float)Cell);
            int rows = Mathf.CeilToInt(height / (float)Cell);
            grid = new List<int>[columns * rows];
            for (int i = 0; i < grid.Length; i++) grid[i] = new List<int>();
            sparkles = new Sparkle[Mathf.Max(width * height / 200, 40)];
            for (int i = 0; i < sparkles.Length; i++)
            {
                var point = new Sparkle { x = Random.Range(0, width), y = Random.Range(0, height),
                    radius = Random.Range(2f, 7f), brightness = Random.Range(.55f, 1f) };
                sparkles[i] = point;
                for (int gy = Mathf.Max(0, (point.y - 8) / Cell); gy <= Mathf.Min(rows - 1, (point.y + 8) / Cell); gy++)
                for (int gx = Mathf.Max(0, (point.x - 8) / Cell); gx <= Mathf.Min(columns - 1, (point.x + 8) / Cell); gx++)
                    grid[gy * columns + gx].Add(i);
            }
        }

        public Color Sample(int x, int y, Color color)
        {
            float strongest = 0;
            foreach (int id in grid[(y / Cell) * columns + x / Cell])
            {
                var point = sparkles[id];
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(point.x, point.y));
                if (distance > point.radius) continue;
                float strength = Mathf.Pow(1 - distance / point.radius, 2) * point.brightness;
                strongest = Mathf.Max(strongest, strength);
            }
            return Color.Lerp(color, Color.white, strongest * .8f);
        }
    }
}
