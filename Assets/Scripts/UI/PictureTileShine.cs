using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A soft diagonal band clipped to a rounded tile, without touching its picture/material.</summary>
[AddComponentMenu("UI/Picture Tile Shine")]
public sealed class PictureTileShine : MaskableGraphic
{
    [SerializeField, Range(0.03f, 0.4f)] private float bandWidth = 0.23f;
    [SerializeField, Range(0f, 0.3f)] private float cornerRadius = 0.12f;
    private float progress = -1f;
    public float Progress { get => progress; set { progress = value; SetVerticesDirty(); } }
    public void Hide() => Progress = -1f;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (progress < 0f || progress > 1f) return;
        Rect rect = GetPixelAdjustedRect();
        float radius = Mathf.Min(rect.width, rect.height) * cornerRadius;
        float halfWidth = rect.width * bandWidth * 0.5f;
        float low = rect.xMin + rect.yMin * 0.6f;
        float high = rect.xMax + rect.yMax * 0.6f;
        float centre = Mathf.Lerp(low - halfWidth, high + halfWidth, progress);
        var outline = new List<Vector2>(28);
        var centres = new[] { new Vector2(rect.xMax - radius, rect.yMax - radius),
            new Vector2(rect.xMin + radius, rect.yMax - radius),
            new Vector2(rect.xMin + radius, rect.yMin + radius),
            new Vector2(rect.xMax - radius, rect.yMin + radius) };
        for (int corner = 0; corner < 4; corner++) for (int step = 0; step <= 6; step++)
        {
            float angle = (corner * 90f + step * 15f) * Mathf.Deg2Rad;
            outline.Add(centres[corner] + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
        }
        float[] edges = { -1f, -0.65f, -0.2f, 0.2f, 0.65f, 1f };
        float[] opacity = { 0f, 0.12f, 0.85f, 0.85f, 0.12f, 0f };
        for (int strip = 0; strip < edges.Length - 1; strip++)
        {
            float min = centre + edges[strip] * halfWidth;
            float max = centre + edges[strip + 1] * halfWidth;
            var polygon = Clip(Clip(outline, min, true), max, false);
            int start = vh.currentVertCount;
            foreach (var point in polygon)
            {
                float weight = Mathf.InverseLerp(min, max, point.x + point.y * 0.6f);
                Color tint = color;
                tint.a *= Mathf.Lerp(opacity[strip], opacity[strip + 1], weight);
                vh.AddVert(new Vector3(point.x, point.y), tint, Vector2.zero);
            }
            for (int i = 1; i < polygon.Count - 1; i++) vh.AddTriangle(start, start + i, start + i + 1);
        }
    }

    private static List<Vector2> Clip(List<Vector2> polygon, float boundary, bool keepAbove)
    {
        var result = new List<Vector2>(polygon.Count + 2);
        if (polygon.Count == 0) return result;
        Vector2 previous = polygon[polygon.Count - 1];
        float previousDistance = previous.x + previous.y * 0.6f - boundary;
        foreach (var current in polygon)
        {
            float distance = current.x + current.y * 0.6f - boundary;
            bool inside = keepAbove ? distance >= 0f : distance <= 0f;
            bool previousInside = keepAbove ? previousDistance >= 0f : previousDistance <= 0f;
            if (inside != previousInside) result.Add(Vector2.Lerp(previous, current, previousDistance / (previousDistance - distance)));
            if (inside) result.Add(current);
            previous = current;
            previousDistance = distance;
        }
        return result;
    }
}
