using System;
using System.Collections.Generic;
using UnityEngine;

namespace WeDraw.Coloring
{
    // Serialized slot names retained; KidsBrushTexture maps these to the visible media.
    public enum ColoringBrush { Solid, Crayon, Spray, Marker, Pencil }

    // Shared region-locked painting/tap-fill backend; it creates no UI objects.
    public sealed class ColoringSurface : IDisposable
    {
        sealed class Change
        {
            public int[] indices;
            public Color32[] before, after;
        }

        readonly ColoringPicture picture;
        readonly bool fillMode;
        readonly Color32[] pixels;
        readonly Dictionary<int, Color32> pending = new Dictionary<int, Color32>();
        readonly KidsBrushStroke strokeInk = new KidsBrushStroke();
        readonly List<Change> undo = new List<Change>(), redo = new List<Change>();
        readonly Texture2D previousTexture;
        readonly Material ripple;
        Vector2 previousUv, displaySize = Vector2.one;
        bool dirtyTexture, dirtySave, segmentValid;
        int activeRegion;
        float radius = .025f, rippleRadius, rippleMaximum, saveAt;
        bool rippleActive;

        public Texture2D Texture { get; }
        public Material Material => ripple;
        public ColoringPicture Picture => picture;
        public Color Color { get; private set; } = new Color(.95f, .18f, .2f);
        public ColoringBrush Brush { get; private set; }
        public bool IsErasing { get; private set; }
        public bool IsStrokeActive => activeRegion > 0;
        public int ActiveRegion => activeRegion;
        public bool CanUndo => undo.Count > 0;
        public bool IsAnimating => rippleActive;
        public event Action StrokeStarted, StrokeEnded;
        public event Action<int> RegionFilled;

        public ColoringSurface(ColoringPicture data, bool tapFill)
        {
            picture = data;
            fillMode = tapFill;
            pixels = new Color32[data.Width * data.Height];
            ColoringProgressStore.Load(fillMode, picture, pixels);
            Texture = MakeTexture("WeDraw Paint");
            Texture.SetPixels32(pixels);
            Texture.Apply(false);
            if (fillMode)
            {
                Shader shader = Shader.Find("WeDraw/ColoringRipple");
                if (shader != null)
                {
                    previousTexture = MakeTexture("WeDraw Previous Fill");
                    ripple = data.fillMaterial != null ? new Material(data.fillMaterial) : new Material(shader);
                    ripple.SetTexture("_PreviousTex", previousTexture);
                    ripple.SetFloat("_Radius", 10f);
                }
            }
        }

        Texture2D MakeTexture(string name) => new Texture2D(picture.Width, picture.Height, TextureFormat.RGBA32, false)
        { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };

        public void SetDisplaySize(Vector2 size) => displaySize = new Vector2(Mathf.Max(1, size.x), Mathf.Max(1, size.y));
        public void SetRadius(float normalized) => radius = Mathf.Clamp(normalized, .005f, .08f);
        public void SetColor(Color color) { EndStroke(); Color = color; IsErasing = false; }
        public void SetBrush(ColoringBrush brush) { EndStroke(); Brush = brush; IsErasing = false; }
        public void SetEraser() { EndStroke(); IsErasing = true; }

        public bool BeginStroke(Vector2 uv)
        {
            EndStroke();
            FinishRipple();
            activeRegion = picture.Resolve(ref uv);
            if (activeRegion == 0) return false;
            pending.Clear(); strokeInk.Clear();
            previousUv = uv;
            segmentValid = true;
            Stamp(uv);
            StrokeStarted?.Invoke();
            return true;
        }

        public void ContinueStroke(Vector2 uv)
        {
            if (!IsStrokeActive) return;
            if (!segmentValid) { Stamp(uv); previousUv = uv; segmentValid = true; return; }
            float distance = Vector2.Scale(uv - previousUv, displaySize).magnitude;
            float scale = IsErasing ? 1f : KidsBrushTexture.RadiusScale(KidsBrushTexture.FromBrush(Brush));
            float spacing = Mathf.Max(.25f, Mathf.Min(displaySize.x, displaySize.y) * radius * scale * .3f);
            int steps = Mathf.Max(1, Mathf.CeilToInt(distance / spacing));
            for (int i = 1; i <= steps; i++) Stamp(Vector2.Lerp(previousUv, uv, i / (float)steps));
            previousUv = uv;
        }

        public void BreakSegment() { segmentValid = false; }

        public void EndStroke()
        {
            if (!IsStrokeActive) return;
            activeRegion = 0;
            Commit();
            StrokeEnded?.Invoke();
        }

        void SetPixel(int index, Color color)
        {
            Color32 next = color;
            Color32 old = pixels[index];
            if (next.Equals(old)) return;
            if (!pending.ContainsKey(index)) pending.Add(index, old);
            pixels[index] = next;
            dirtyTexture = dirtySave = true;
            saveAt = Time.unscaledTime + .6f;
        }

        void Stamp(Vector2 uv)
        {
            if (uv.x < 0 || uv.y < 0 || uv.x > 1 || uv.y > 1) return;
            float cx = uv.x * picture.Width - .5f, cy = uv.y * picture.Height - .5f;
            var medium = KidsBrushTexture.FromBrush(Brush);
            float localRadius = Mathf.Min(displaySize.x, displaySize.y) * radius;
            float scale = IsErasing ? 1f : KidsBrushTexture.RadiusScale(medium);
            float rx = Mathf.Max(1f, localRadius / displaySize.x * picture.Width * scale);
            float ry = Mathf.Max(1f, localRadius / displaySize.y * picture.Height * scale);
            float pixelRadius = Mathf.Min(rx, ry);
            strokeInk.BeginSample(new Vector2(cx, cy), Mathf.Max(rx, ry));
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - ry)); y <= Mathf.Min(picture.Height - 1, Mathf.CeilToInt(cy + ry)); y++)
            for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - rx)); x <= Mathf.Min(picture.Width - 1, Mathf.CeilToInt(cx + rx)); x++)
            {
                float dx = (x - cx) / rx, dy = (y - cy) / ry;
                float square = dx * dx + dy * dy;
                int at = y * picture.Width + x;
                if (square > 1f || picture.LabelAt(at) != activeRegion) continue;
                if (IsErasing) { SetPixel(at, UnityEngine.Color.clear); continue; }
                float coverage = KidsBrushTexture.Coverage(medium, x, y, Mathf.Sqrt(square), pixelRadius);
                if (strokeInk.TryPaint(at, pixels[at], Color, coverage, medium, out Color next)) SetPixel(at, next);
            }
        }

        public bool Fill(Vector2 uv)
        {
            EndStroke();
            FinishRipple();
            int region = picture.Resolve(ref uv);
            if (region == 0) return false;
            if (previousTexture != null)
            { previousTexture.SetPixels32(pixels); previousTexture.Apply(false); }
            pending.Clear(); strokeInk.Clear();
            float maximum = 0;
            foreach (int at in picture.Cells[region - 1])
            {
                Color next = IsErasing ? UnityEngine.Color.clear : KidsBrushTexture.Composite(pixels[at], Color,
                    KidsBrushTexture.Coverage(KidsBrushTexture.FromBrush(Brush), at % picture.Width, at / picture.Width, 0f, 1f, true));
                SetPixel(at, next);
                Vector2 delta = new Vector2((at % picture.Width + .5f) / picture.Width - uv.x,
                    (at / picture.Width + .5f) / picture.Height - uv.y);
                delta.x *= displaySize.x / displaySize.y;
                maximum = Mathf.Max(maximum, delta.magnitude);
            }
            bool changed = pending.Count > 0;
            Commit();
            Upload();
            if (changed && ripple != null)
            {
                rippleActive = true; rippleRadius = 0; rippleMaximum = maximum + .025f;
                ripple.SetVector("_Center", uv);
                ripple.SetFloat("_Aspect", displaySize.x / displaySize.y);
                ripple.SetFloat("_Radius", 0);
            }
            if (changed) RegionFilled?.Invoke(region);
            return true;
        }

        void Commit()
        {
            if (pending.Count == 0) return;
            var change = new Change { indices = new int[pending.Count], before = new Color32[pending.Count], after = new Color32[pending.Count] };
            int i = 0;
            foreach (var pair in pending)
            { change.indices[i] = pair.Key; change.before[i] = pair.Value; change.after[i++] = pixels[pair.Key]; }
            undo.Add(change); if (undo.Count > 10) undo.RemoveAt(0);
            redo.Clear(); pending.Clear(); strokeInk.Clear();
        }

        void Apply(Change change, Color32[] values)
        {
            for (int i = 0; i < change.indices.Length; i++) pixels[change.indices[i]] = values[i];
            dirtyTexture = dirtySave = true; saveAt = Time.unscaledTime + .6f;
        }

        public bool IsRegionColored(int region)
        {
            foreach (int index in picture.Cells[region - 1]) if (pixels[index].a > 0) return true;
            return false;
        }

        public bool HasVisibleInk
        {
            get
            {
                foreach (var region in picture.Cells)
                    foreach (int index in region)
                        if (pixels[index].a > 0) return true;
                return false;
            }
        }

        // Next in tap-fill mode requires every colorable area, including the background.
        // Check coverage, not opacity: the softer media are intentionally translucent.
        public bool IsFullyFilledIncludingBackground
        {
            get
            {
                var regions = picture.Cells;
                int background = picture.backgroundRegion;
                if (!fillMode || background <= 0 || background > regions.Length || regions[background - 1].Length == 0)
                    return false;
                foreach (var region in regions)
                    foreach (int index in region)
                        if (pixels[index].a == 0) return false;
                return true;
            }
        }

        public void Undo()
        {
            EndStroke(); FinishRipple();
            if (undo.Count == 0) return;
            var change = undo[undo.Count - 1]; undo.RemoveAt(undo.Count - 1);
            Apply(change, change.before); redo.Add(change);
        }

        public void Redo()
        {
            EndStroke(); FinishRipple();
            if (redo.Count == 0) return;
            var change = redo[redo.Count - 1]; redo.RemoveAt(redo.Count - 1);
            Apply(change, change.after); undo.Add(change);
        }

        public void Clear()
        {
            EndStroke(); FinishRipple(); pending.Clear(); strokeInk.Clear();
            for (int i = 0; i < pixels.Length; i++)
                if (picture.LabelAt(i) > 0) SetPixel(i, UnityEngine.Color.clear);
            Commit();
        }

        public void Tick(float deltaTime)
        {
            if (rippleActive)
            {
                rippleRadius += deltaTime * 1.4f;
                ripple.SetFloat("_Radius", rippleRadius);
                if (rippleRadius >= rippleMaximum) FinishRipple();
            }
            if (dirtySave && Time.unscaledTime >= saveAt) Save();
        }

        public void Upload()
        {
            if (!dirtyTexture) return;
            Texture.SetPixels32(pixels); Texture.Apply(false); dirtyTexture = false;
        }

        void FinishRipple()
        {
            rippleActive = false;
            if (ripple != null) ripple.SetFloat("_Radius", 10f);
        }

        public void Save()
        {
            // Autosave must not end a finger that is still down.
            if (!dirtySave) return;
            ColoringProgressStore.Queue(fillMode, picture, pixels);
            dirtySave = false;
        }

        public void Dispose()
        {
            Save();
            UnityEngine.Object.Destroy(Texture);
            if (previousTexture != null) UnityEngine.Object.Destroy(previousTexture);
            if (ripple != null) UnityEngine.Object.Destroy(ripple);
        }
    }
}
