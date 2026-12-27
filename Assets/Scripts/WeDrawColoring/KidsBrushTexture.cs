using System.Collections.Generic;
using UnityEngine;

namespace WeDraw.Coloring
{
    public enum KidsBrushMedium { Paint, Marker, Pastel, Pencil, Crayon }

    /// <summary>Dense, rounded children's brushes. Paper grain is fixed to the canvas, never random per dab.</summary>
    public static class KidsBrushTexture
    {
        public static KidsBrushMedium FromSlot(int slot) => (KidsBrushMedium)Mathf.Clamp(slot, 0, 4);

        // Retain serialized legacy enum values and existing pen-button callbacks.
        public static KidsBrushMedium FromBrush(ColoringBrush brush)
        {
            switch (brush)
            {
                case ColoringBrush.Crayon: return KidsBrushMedium.Marker;
                case ColoringBrush.Marker: return KidsBrushMedium.Pastel;
                case ColoringBrush.Spray: return KidsBrushMedium.Pencil;
                case ColoringBrush.Pencil: return KidsBrushMedium.Crayon;
                default: return KidsBrushMedium.Paint;
            }
        }

        // Approved kids-concept colours; matching swatches are authored in all three palettes.
        public static Color DefaultColor(KidsBrushMedium medium)
        {
            switch (medium)
            {
                case KidsBrushMedium.Marker: return new Color32(1, 144, 253, 255);
                case KidsBrushMedium.Pastel: return new Color32(253, 83, 161, 255);
                case KidsBrushMedium.Pencil: return new Color32(90, 196, 45, 255);
                case KidsBrushMedium.Crayon: return new Color32(253, 212, 11, 255);
                default: return new Color32(247, 35, 32, 255);
            }
        }

        public static float RadiusScale(KidsBrushMedium medium)
        {
            switch (medium)
            {
                case KidsBrushMedium.Marker: return .98f;
                case KidsBrushMedium.Pastel: return .94f;
                case KidsBrushMedium.Pencil: return .80f;
                case KidsBrushMedium.Crayon: return .96f;
                default: return 1f;
            }
        }

        static float Grain(int x, int y)
        {
            unchecked
            {
                uint h = (uint)x * 374761393u + (uint)y * 668265263u + 71u;
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 65535u) / 65535f;
            }
        }

        static float Paper(float x, float y)
        {
            int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
            float tx = x - ix, ty = y - iy;
            tx = tx * tx * (3f - 2f * tx); ty = ty * ty * (3f - 2f * ty);
            return Mathf.Lerp(Mathf.Lerp(Grain(ix, iy), Grain(ix + 1, iy), tx),
                Mathf.Lerp(Grain(ix, iy + 1), Grain(ix + 1, iy + 1), tx), ty);
        }

        public static float Coverage(KidsBrushMedium medium, int x, int y, float distance, float radius, bool fill = false)
        {
            if (!fill && distance >= 1f) return 0f;
            float coat, feather = 1.15f, rim = 0f;
            switch (medium)
            {
                case KidsBrushMedium.Marker:
                    coat = .92f;
                    break;
                case KidsBrushMedium.Pastel:
                    coat = .88f + .10f * Grain(x, y);
                    feather = Mathf.Max(1.3f, radius * .11f);
                    break;
                case KidsBrushMedium.Pencil:
                    coat = (.88f + .10f * Grain(x, y)) * (.97f + .03f * Paper(x * .65f, y * .65f));
                    feather = 1.3f;
                    break;
                case KidsBrushMedium.Crayon:
                    float wax = Paper(x * .48f, y * .48f);
                    coat = (.91f + .08f * wax) * (.98f + .02f * Grain(x, y));
                    feather = 1.3f;
                    rim = (wax - .5f) * .45f;
                    break;
                default:
                    coat = .97f + .025f * Paper(x * .055f, y * .055f);
                    break;
            }
            if (fill) return coat;
            float edge = Mathf.Clamp01(((1f - distance) * radius + rim) / feather);
            return coat * Mathf.SmoothStep(0f, 1f, edge);
        }

        // Straight-alpha source-over also works on the configured transparent artwork layer.
        public static Color Composite(Color paper, Color ink, float coverage)
        {
            float alpha = Mathf.Clamp01(coverage * ink.a);
            float outputAlpha = alpha + paper.a * (1f - alpha);
            if (outputAlpha <= 0f) return Color.clear;
            float underneath = paper.a * (1f - alpha);
            return new Color((ink.r * alpha + paper.r * underneath) / outputAlpha,
                (ink.g * alpha + paper.g * underneath) / outputAlpha,
                (ink.b * alpha + paper.b * underneath) / outputAlpha, outputAlpha);
        }
    }

    /// <summary>One reusable stroke cache: rounded dabs join without dark dots; distant marker revisits layer gently.</summary>
    public sealed class KidsBrushStroke
    {
        struct Ink
        {
            public Color baseline;
            public float coverage, lastTravel;
        }

        readonly Dictionary<int, Ink> ink = new Dictionary<int, Ink>();
        Vector2 previous;
        float travel, radius;
        bool hasPoint;

        public void Clear() { ink.Clear(); hasPoint = false; travel = 0f; }

        public void BeginSample(Vector2 centre, float nibRadius)
        {
            if (hasPoint) travel += Vector2.Distance(previous, centre);
            previous = centre; hasPoint = true; radius = Mathf.Max(1f, nibRadius);
        }

        public bool TryPaint(int index, Color current, Color colour, float coverage, KidsBrushMedium medium, out Color next)
        {
            next = current;
            if (coverage <= 0f) return false;
            if (!ink.TryGetValue(index, out Ink dab)) dab.baseline = current;
            else if (medium == KidsBrushMedium.Marker && travel - dab.lastTravel > Mathf.Max(3f, radius * 2.5f))
            { dab.baseline = current; dab.coverage = 0f; }
            dab.lastTravel = travel;
            if (dab.coverage >= coverage) { ink[index] = dab; return false; }
            dab.coverage = coverage;
            ink[index] = dab;
            next = KidsBrushTexture.Composite(dab.baseline, colour, coverage);
            return true;
        }
    }
}
