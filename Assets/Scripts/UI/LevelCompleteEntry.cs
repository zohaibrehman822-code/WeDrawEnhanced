using UnityEngine;
using UnityEngine.UI;

/// <summary>Authored entry point on Paint/Color Fill only. Progress and existing navigation remain owned by their modes.</summary>
public sealed class LevelCompleteEntry : MonoBehaviour
{
    [SerializeField] LevelCompletePanel panel;
    [SerializeField] PaintScreenAnimationController motion;
    [SerializeField] CanvasGroup interaction;
    [SerializeField] DrawingManager paint;
    [SerializeField] ImageFillManager fill;
    [SerializeField] WeDraw.Coloring.ColoringModeBridge coloring;
    [SerializeField] PaintScreenNavigation back;
    [SerializeField] RectTransform paper;
    [SerializeField] Button next;
    bool blocked;
    public RawImage Artwork => paint != null ? paint.CurrentArtwork : fill != null ? fill.CurrentArtwork : null;
    public Image Outline => coloring != null && coloring.OwnsDrawing && coloring.ActiveInput != null ? coloring.ActiveInput.originalOutline : null;
    public RectTransform Paper => paper;
    public bool CanOpen => isActiveAndEnabled && !blocked && !panel.IsOpen && motion.IsReady && interaction.interactable && Artwork != null && Artwork.texture != null;
    void Update() { if (next.interactable != CanOpen) next.interactable = CanOpen; }
    public void Open()
    {
        if (!CanOpen) return;
        if ((paint != null && !paint.HasVisibleDrawing) || (fill != null && !fill.IsPictureFullyFilled))
        {
            SelectPicture();
            return;
        }
        panel.Show(this);
    }
    public void PrepareArtwork()
    {
        // Upload the latest stroke/fill without resetting, saving or rebuilding the player's artwork.
        if (coloring != null && coloring.OwnsDrawing) coloring.Surface?.Upload();
        else if (paint != null) paint.FlushArtwork();
    }
    public void SetBlocked(bool value)
    {
        blocked = value; interaction.interactable = !value;
        if (paint != null) paint.SetPresentationBlocked(value);
        if (fill != null) fill.SetPresentationBlocked(value);
        if (coloring != null) coloring.SetPresentationBlocked(value);
    }
    public void SelectPicture() { SetBlocked(false); back.Click(); }
    void OnDisable()
    {
        if (blocked) SetBlocked(false);
        if (panel != null) panel.SourceHidden(this);
    }
}
