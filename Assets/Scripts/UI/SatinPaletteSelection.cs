using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using WeDraw.Coloring;

/// <summary>Shows authored selection decorations without changing paint colours or button actions.</summary>
[DisallowMultipleComponent]
public sealed class SatinPaletteSelection : MonoBehaviour
{
    [Serializable]
    public sealed class Swatch
    {
        public Button button;
        public Image colourSource;
        public GameObject selectionRoot;
        [NonSerialized] public Vector3 restScale;
        [NonSerialized] public bool poseCaptured;
    }

    [SerializeField] ColoringModeBridge coloring;
    [SerializeField] DrawingManager painting;
    [SerializeField] ImageFillManager filling;
    [SerializeField] Mode3Manager drawing;
    [SerializeField] Swatch[] swatches;
    [Header("Selected colour — soft pop")]
    [SerializeField, Range(1f, 1.25f)] float selectedScale = 1.1f;
    [SerializeField] bool animateSelection = true;
    [SerializeField, Min(.05f)] float popDuration = .24f;
    [SerializeField, Range(0f, 1f)] float popOvershoot = .5f;
    Tween selectionPop;
    UnityAction[] clickObservers;
    int lastClicked = -1, active = -1;
    public int ActiveSwatchIndex => active;

    void OnEnable()
    {
        CapturePoses();
        ResetScales();
        HideAll();
        if (!Application.isPlaying || swatches == null) return;
        if (clickObservers == null)
        {
            clickObservers = new UnityAction[swatches.Length];
            for (int i = 0; i < swatches.Length; i++)
            {
                int index = i;
                clickObservers[i] = () => lastClicked = index;
            }
        }
        for (int i = 0; i < swatches.Length; i++)
            if (swatches[i].button != null) swatches[i].button.onClick.AddListener(clickObservers[i]);
        RefreshSelection();
    }

    void LateUpdate() { if (Application.isPlaying) RefreshSelection(); }

    bool ReadColour(out Color colour)
    {
        if (coloring != null && coloring.OwnsDrawing)
        { colour = coloring.SelectedColor; return !coloring.IsErasing; }
        if (painting != null)
        { colour = painting.brushColor; return !painting.IsEraserSelected; }
        if (filling != null)
        { colour = filling.brushColor; return filling.currentMarkerType != ImageFillManager.MarkerType.Eraser; }
        if (drawing != null)
        { colour = drawing.brushColor; return !drawing.IsEraserSelected; }
        colour = default; return false;
    }

    bool Matches(int index, Color colour)
    {
        if (index < 0 || index >= swatches.Length) return false;
        var swatch = swatches[index];
        if (swatch.colourSource == null || !swatch.colourSource.isActiveAndEnabled) return false;
        Color c = swatch.colourSource.color;
        return Mathf.Abs(c.r-colour.r)<.00001f && Mathf.Abs(c.g-colour.g)<.00001f &&
               Mathf.Abs(c.b-colour.b)<.00001f && Mathf.Abs(c.a-colour.a)<.00001f;
    }

    public void RefreshSelection()
    {
        if (swatches == null) return;
        int next = -1;
        if (ReadColour(out var colour))
        {
            if (Matches(lastClicked, colour)) next = lastClicked;
            else for (int i=0; i<swatches.Length; i++) if (Matches(i, colour)) { next=i; break; }
        }
        if (next == active) return;
        selectionPop?.Kill(); selectionPop = null;
        if (active >= 0) RestoreScale(swatches[active]);
        if (active >= 0 && swatches[active].selectionRoot != null) swatches[active].selectionRoot.SetActive(false);
        active = next;
        if (active >= 0 && swatches[active].selectionRoot != null) swatches[active].selectionRoot.SetActive(true);
        if (active >= 0)
        {
            CapturePoses();
            var swatch = swatches[active];
            var target = Vector3.Scale(swatch.restScale, new Vector3(selectedScale, selectedScale, 1f));
            if (Application.isPlaying && animateSelection)
                selectionPop = swatch.colourSource.rectTransform.DOScale(target, popDuration)
                    .SetEase(Ease.OutBack, popOvershoot).SetUpdate(true).SetTarget(this);
            else swatch.colourSource.rectTransform.localScale = target;
        }
    }

    void CapturePoses()
    {
        if (swatches == null) return;
        foreach (var swatch in swatches)
            if (!swatch.poseCaptured && swatch.colourSource != null)
            { swatch.restScale = swatch.colourSource.rectTransform.localScale; swatch.poseCaptured = true; }
    }

    static void RestoreScale(Swatch swatch)
    {
        if (swatch.poseCaptured && swatch.colourSource != null)
            swatch.colourSource.rectTransform.localScale = swatch.restScale;
    }

    void ResetScales()
    {
        selectionPop?.Kill(); selectionPop = null;
        if (swatches != null) foreach (var swatch in swatches) RestoreScale(swatch);
    }

    void HideAll()
    {
        active = -1;
        if (swatches != null) foreach (var swatch in swatches)
            if (swatch.selectionRoot != null) swatch.selectionRoot.SetActive(false);
    }

    void OnDisable()
    {
        ResetScales();
        if (clickObservers != null && swatches != null)
            for (int i=0; i<swatches.Length; i++)
                if (swatches[i].button != null) swatches[i].button.onClick.RemoveListener(clickObservers[i]);
        HideAll();
    }

    void OnDestroy() { ResetScales(); }
}
