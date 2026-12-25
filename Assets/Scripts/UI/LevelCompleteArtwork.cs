using UnityEngine;
using UnityEngine.UI;

/// <summary>Reuses authored UI and the existing ink/outline textures. No snapshots, sprites or UI are created.</summary>
public sealed class LevelCompleteArtwork : MonoBehaviour
{
    [SerializeField] AspectRatioFitter aspect;
    [SerializeField] RawImage ink;
    [SerializeField] Image outline;
    [SerializeField] WeDraw.Coloring.ColoringBoardMesh mesh;
    [SerializeField] RectTransform frame, frameLimit;
    readonly Vector3[] corners = new Vector3[4];
    float contentAspect;
    bool fittingFrame;
    public void Display(LevelCompleteEntry source)
    {
        source.PrepareArtwork();
        Canvas.ForceUpdateCanvases();
        var original = source.Artwork;
        var originalMesh = original.GetComponent<WeDraw.Coloring.ColoringBoardMesh>();
        var line = source.Outline;
        bool layered = (originalMesh != null && originalMesh.enabled) || line != null;
        Rect inkBounds = default, lineBounds = default, canvas = source.Paper.rect;
        if (layered)
        {
            // Fit the complete source composition, including any ink/outline extending past the paper.
            inkBounds = Bounds(original.rectTransform, source.Paper);
            canvas = Enclose(canvas, inkBounds);
            if (line != null)
            {
                lineBounds = Bounds(line.rectTransform, source.Paper);
                canvas = Enclose(canvas, lineBounds);
            }
        }
        else
        {
            // Legacy RawImages can be stretched on their original board. Display their full UV image naturally.
            canvas = new Rect(0, 0, Mathf.Abs(original.texture.width * original.uvRect.width),
                Mathf.Abs(original.texture.height * original.uvRect.height));
        }
        contentAspect = canvas.width / Mathf.Max(.0001f, canvas.height);
        FitFrame();
        aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = contentAspect;
        aspect.SetLayoutHorizontal(); aspect.SetLayoutVertical();
        ink.texture = original.texture; ink.uvRect = original.uvRect; ink.color = original.color;
        var material = original.material;
        // The working texture already contains the complete fill; do not copy an in-flight ripple reveal.
        ink.material = material != null && material.shader.name == "WeDraw/ColoringRipple" ? null : material;
        CopyRect(layered ? inkBounds : canvas, canvas, ink.rectTransform);
        mesh.enabled = originalMesh != null && originalMesh.enabled;
        if (mesh.enabled) mesh.artworkUv = originalMesh.artworkUv;
        ink.SetVerticesDirty();
        outline.gameObject.SetActive(line != null);
        if (line != null)
        {
            outline.sprite = line.sprite; outline.material = line.material; outline.color = line.color;
            outline.preserveAspect = line.preserveAspect;
            outline.type = line.type;
            CopyRect(lineBounds, canvas, outline.rectTransform);
        }
        Canvas.ForceUpdateCanvases();
    }
    void OnRectTransformDimensionsChange() { if (contentAspect > 0f) FitFrame(); }
    void FitFrame()
    {
        if (fittingFrame || frame == null || frameLimit == null) return;
        fittingFrame = true;
        // Shrink the frame to the contained image, instead of leaving side/top letterbox strips.
        var area = (RectTransform)transform;
        Vector2 padding = area.offsetMin - area.offsetMax;
        Vector2 maximum = frameLimit.rect.size;
        Vector2 size = maximum;
        if (contentAspect > 0f)
        {
            Vector2 available = Vector2.Max(Vector2.one, maximum - padding);
            Vector2 image = available.x / available.y > contentAspect
                ? new Vector2(available.y * contentAspect, available.y)
                : new Vector2(available.x, available.x / contentAspect);
            size = image + padding;
        }
        if ((frame.rect.size - size).sqrMagnitude > .0001f)
        {
            frame.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
            frame.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
        }
        fittingFrame = false;
    }
    Rect Bounds(RectTransform original, RectTransform paper)
    {
        original.GetWorldCorners(corners);
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
        foreach (var corner in corners) { Vector2 p = paper.InverseTransformPoint(corner); min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }
    static Rect Enclose(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin),
        Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));
    static void CopyRect(Rect bounds, Rect canvas, RectTransform copy)
    {
        copy.pivot = new Vector2(.5f, .5f);
        copy.anchorMin = (bounds.min - canvas.min) / canvas.size;
        copy.anchorMax = (bounds.max - canvas.min) / canvas.size;
        copy.offsetMin = copy.offsetMax = Vector2.zero; copy.localScale = Vector3.one; copy.localRotation = Quaternion.identity;
    }
    public void Clear()
    {
        contentAspect = 0f; FitFrame();
        ink.texture = null; ink.material = null; mesh.enabled = false;
        outline.sprite = null; outline.material = null; outline.gameObject.SetActive(false);
    }
}
