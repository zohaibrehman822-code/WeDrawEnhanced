using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Owns presentation transforms only; brush selection keeps owning the inner pen transforms.</summary>
[DisallowMultipleComponent]
public sealed class PaintScreenAnimationController : MonoBehaviour
{
    [Serializable]
    public sealed class Piece
    {
        public RectTransform rect;
        public CanvasGroup group;
        [NonSerialized] public Vector2 position;
        [NonSerialized] public Vector3 scale;
        public void Cache() { position = rect.anchoredPosition; scale = rect.localScale; }
        public void Restore() { rect.anchoredPosition = position; rect.localScale = scale; group.alpha = 1f; }
    }

    [Header("Existing scene objects")]
    [SerializeField] RectTransform referenceContent;
    [SerializeField] CanvasGroup interactionGroup;
    [SerializeField] DrawingManager painting;
    [SerializeField] ImageFillManager filling;
    [SerializeField] Mode3Manager freeDrawing;
    [SerializeField] WeDraw.Coloring.ColoringModeBridge coloring;
    [SerializeField] Piece title, backButton, brushSize, settings, board, drawing, paletteBacking;
    [SerializeField] Piece[] palette, brushes, actions;
    [Tooltip("Optional reference previews: fade with the drawing, without moving their content.")]
    [SerializeField] Piece[] companionArt = Array.Empty<Piece>();
    [SerializeField] Piece[] completionButtons = Array.Empty<Piece>();

    [Header("Opening — seconds / design pixels")]
    [SerializeField] bool animationsEnabled = true;
    [SerializeField, Min(0.05f)] float titleDuration = 0.55f;
    [SerializeField, Min(0.05f)] float entranceDuration = 0.4f;
    [SerializeField, Min(0f)] float movementDistance = 80f;
    [SerializeField, Min(0f)] float paletteDelay = 0.12f;
    [SerializeField, Min(0f)] float paletteStagger = 0.012f;
    [SerializeField, Min(0f)] float brushDelay = 0.22f;
    [SerializeField, Min(0f)] float brushStagger = 0.07f;
    [SerializeField] Ease entranceEase = Ease.OutCubic;
    [SerializeField] Ease titleEase = Ease.OutBack;
    [SerializeField] Ease titleLandingEase = Ease.OutElastic;
    [SerializeField, Min(0.05f)] float elasticPeriod = 0.4f;
    [SerializeField] Ease bounceEase = Ease.OutBack;
    [SerializeField, Range(0f, 2f)] float bounceIntensity = 0.65f;
    [SerializeField, Range(0f, 0.1f)] float squashIntensity = 0.035f;
    [SerializeField, Range(0.8f, 1f)] float actionStartScale = 0.9f;

    [Header("Center board — calm, no bounce")]
    [SerializeField, Min(0.05f)] float boardDuration = 0.4f;
    [SerializeField, Min(0f)] float boardRise = 20f;
    [SerializeField, Range(0.8f, 1f)] float boardStartScale = 0.97f;
    [SerializeField, Min(0.05f)] float drawingRevealDuration = 0.2f;
    [Header("Closing")]
    [SerializeField, Min(0.05f)] float exitDuration = 0.26f;
    [SerializeField, Min(0f)] float exitStagger = 0.015f;
    [SerializeField] Ease exitEase = Ease.InCubic;
    [SerializeField, Min(0.05f)] float drawingHideDuration = 0.15f;
    [SerializeField, Min(0.05f)] float boardExitDuration = 0.22f;
    [SerializeField, Min(0f)] float boardDrop = 10f;
    [SerializeField, Range(0.8f, 1f)] float boardExitScale = 0.98f;

    Sequence transition;
    Piece[] fixedPieces;
    RectTransform viewport;
    UnityEngine.UI.Selectable[] selectables;
    UnityEngine.UI.ColorBlock[] selectableColors;
    readonly Vector3[] corners = new Vector3[4];
    readonly Vector3[] viewportCorners = new Vector3[4];
    bool initialized, closing;
    public bool IsReady { get; private set; }

    void Initialize()
    {
        if (initialized) return;
        viewport = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        fixedPieces = new[] { title, backButton, brushSize, settings, board, drawing, paletteBacking };
        foreach (var p in fixedPieces) p.Cache();
        foreach (var p in palette) p.Cache();
        foreach (var p in brushes) p.Cache();
        foreach (var p in actions) p.Cache();
        foreach (var p in companionArt) p.Cache();
        foreach (var p in completionButtons) p.Cache();
        selectables = GetComponentsInChildren<UnityEngine.UI.Selectable>(true);
        selectableColors = new UnityEngine.UI.ColorBlock[selectables.Length];
        for (int i = 0; i < selectables.Length; i++) selectableColors[i] = selectables[i].colors;
        initialized = true;
    }
    void OnEnable() { if (Application.isPlaying) PlayOpening(); }
    void OnDisable()
    {
        Kill(); IsReady = false; closing = false;
        if (!initialized) return;
        Restore(); SetBlocked(false);
    }
    void OnDestroy() => Kill();
    void Kill() { transition?.Kill(); transition = null; }
    void Restore()
    {
        foreach (var p in fixedPieces) p.Restore();
        foreach (var p in palette) p.Restore();
        foreach (var p in brushes) p.Restore();
        foreach (var p in actions) p.Restore();
        foreach (var p in companionArt) p.Restore();
        foreach (var p in completionButtons) p.Restore();
    }
    void SetBlocked(bool blocked)
    {
        // Input locking must not turn the colourful artwork grey during its entrance/exit.
        for (int i = 0; i < selectables.Length; i++)
        {
            var colors = selectableColors[i];
            if (blocked) colors.disabledColor = colors.normalColor;
            selectables[i].colors = colors;
        }
        interactionGroup.interactable = !blocked; interactionGroup.blocksRaycasts = !blocked;
        if (painting != null) painting.SetPresentationBlocked(blocked);
        if (filling != null) filling.SetPresentationBlocked(blocked);
        if (freeDrawing != null) freeDrawing.SetPresentationBlocked(blocked);
        if (coloring != null) coloring.SetPresentationBlocked(blocked);
    }
    float Pixels(RectTransform rect, float value) => value * referenceContent.lossyScale.y / rect.parent.lossyScale.y;

    // Recomputed against the real viewport on every transition, including wide/tablet resolutions.
    Vector2 Outside(Piece p, Vector2 direction)
    {
        var r = p.rect; var parent = r.parent;
        r.GetWorldCorners(corners); viewport.GetWorldCorners(viewportCorners);
        float minX = float.PositiveInfinity, maxX = float.NegativeInfinity;
        float maxY = float.NegativeInfinity, viewMinX = float.PositiveInfinity;
        float viewMaxX = float.NegativeInfinity, viewMaxY = float.NegativeInfinity;
        for (int i = 0; i < 4; i++)
        {
            var a = parent.InverseTransformPoint(corners[i]);
            var b = parent.InverseTransformPoint(viewportCorners[i]);
            minX = Mathf.Min(minX, a.x); maxX = Mathf.Max(maxX, a.x); maxY = Mathf.Max(maxY, a.y);
            viewMinX = Mathf.Min(viewMinX, b.x); viewMaxX = Mathf.Max(viewMaxX, b.x); viewMaxY = Mathf.Max(viewMaxY, b.y);
        }
        float pad = Pixels(r, movementDistance);
        float distance = direction.x < 0f ? maxX - viewMinX + pad :
            direction.x > 0f ? viewMaxX - minX + pad : viewMaxY - maxY + r.rect.height * r.localScale.y + pad;
        return p.position + direction * Mathf.Max(pad, distance);
    }
    void Enter(Piece p, Vector2 edge, float at, float duration, Ease ease, float startScale, bool squash)
    {
        var outside = Outside(p, edge);
        p.rect.anchoredPosition = outside; p.group.alpha = 0f;
        p.rect.localScale = Vector3.Scale(p.scale, squash ? new Vector3(1f + squashIntensity, 1f - squashIntensity, 1f) : new Vector3(startScale, startScale, 1f));
        transition.Insert(at, p.rect.DOAnchorPos(p.position, duration).SetEase(ease, bounceIntensity));
        transition.Insert(at, p.group.DOFade(1f, Mathf.Min(duration, 0.26f)).SetEase(entranceEase));
        var scaleTween = p.rect.DOScale(p.scale, duration);
        if (p == title) scaleTween.SetEase(titleLandingEase, 1f + bounceIntensity * 0.1f, elasticPeriod);
        else scaleTween.SetEase(squash ? bounceEase : Ease.OutCubic, bounceIntensity);
        transition.Insert(at, scaleTween);
    }
    public void PlayOpening()
    {
        Initialize(); Kill(); Restore(); IsReady = false; closing = false; SetBlocked(true);
        if (!animationsEnabled) { Ready(); return; }
        Canvas.ForceUpdateCanvases();
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        Enter(title, Vector2.up, 0f, titleDuration, titleEase, 0.96f, false);
        Enter(backButton, Vector2.left, 0.04f, entranceDuration, entranceEase, 1f, false);
        Enter(paletteBacking, Vector2.left, 0.06f, entranceDuration, entranceEase, 1f, false);
        Enter(brushSize, Vector2.left, 0.1f, entranceDuration, entranceEase, 1f, false);
        Enter(settings, Vector2.right, 0.14f, entranceDuration, entranceEase, actionStartScale, false);
        foreach (var p in completionButtons) Enter(p, Vector2.right, 0.58f, entranceDuration, entranceEase, actionStartScale, false);
        for (int i = 0; i < palette.Length; i++) Enter(palette[i], Vector2.left, paletteDelay + i * paletteStagger, entranceDuration, entranceEase, 1f, false);
        for (int i = 0; i < brushes.Length; i++) Enter(brushes[i], Vector2.right, brushDelay + i * brushStagger, entranceDuration, bounceEase, 1f, true);
        for (int i = 0; i < actions.Length; i++) Enter(actions[i], Vector2.right, brushDelay + brushes.Length * brushStagger + i * brushStagger, entranceDuration, bounceEase, actionStartScale, false);
        board.rect.anchoredPosition = board.position + Vector2.down * Pixels(board.rect, boardRise);
        board.rect.localScale = board.scale * boardStartScale; board.group.alpha = 0f; drawing.group.alpha = 0f;
        transition.Insert(0f, board.rect.DOAnchorPos(board.position, boardDuration).SetEase(Ease.OutCubic));
        transition.Insert(0f, board.rect.DOScale(board.scale, boardDuration).SetEase(Ease.OutCubic));
        transition.Insert(0f, board.group.DOFade(1f, boardDuration).SetEase(Ease.OutCubic));
        transition.Insert(boardDuration, drawing.group.DOFade(1f, drawingRevealDuration).SetEase(Ease.OutCubic));
        foreach (var p in companionArt)
        {
            p.group.alpha = 0f;
            transition.Insert(boardDuration, p.group.DOFade(1f, drawingRevealDuration).SetEase(Ease.OutCubic));
        }
        transition.OnComplete(() => { transition = null; Ready(); });
    }
    void Ready() { IsReady = true; closing = false; SetBlocked(false); }
    void Exit(Piece p, Vector2 edge, float at)
    {
        transition.Insert(at, p.rect.DOAnchorPos(Outside(p, edge), exitDuration).SetEase(exitEase));
        transition.Insert(at, p.group.DOFade(0f, exitDuration).SetEase(exitEase));
    }
    public void Close(UnityAction navigate)
    {
        if (!IsReady || closing) return;
        Kill(); IsReady = false; closing = true; SetBlocked(true);
        if (!animationsEnabled) { FinishClose(navigate); return; }
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        for (int i = actions.Length - 1; i >= 0; i--) Exit(actions[i], Vector2.right, (actions.Length - 1 - i) * exitStagger);
        for (int i = brushes.Length - 1; i >= 0; i--) Exit(brushes[i], Vector2.right, (brushes.Length - 1 - i) * exitStagger);
        Exit(settings, Vector2.right, 0.09f);
        for (int i = palette.Length - 1; i >= 0; i--) Exit(palette[i], Vector2.left, 0.08f + (palette.Length - 1 - i) * exitStagger * 0.35f);
        Exit(brushSize, Vector2.left, 0.1f); Exit(backButton, Vector2.left, 0.12f); Exit(title, Vector2.up, 0.12f);
        Exit(paletteBacking, Vector2.left, 0.16f);
        foreach (var p in completionButtons) Exit(p, Vector2.right, 0.04f);
        transition.Insert(0f, drawing.group.DOFade(0f, drawingHideDuration).SetEase(exitEase));
        foreach (var p in companionArt) transition.Insert(0f, p.group.DOFade(0f, drawingHideDuration).SetEase(exitEase));
        transition.Insert(drawingHideDuration, board.rect.DOAnchorPos(board.position + Vector2.down * Pixels(board.rect, boardDrop), boardExitDuration).SetEase(Ease.InCubic));
        transition.Insert(drawingHideDuration, board.rect.DOScale(board.scale * boardExitScale, boardExitDuration).SetEase(Ease.InCubic));
        transition.Insert(drawingHideDuration, board.group.DOFade(0f, boardExitDuration).SetEase(Ease.InCubic));
        transition.OnComplete(() => { transition = null; FinishClose(navigate); });
    }
    void FinishClose(UnityAction navigate)
    {
        try { navigate?.Invoke(); }
        finally { if (this != null && isActiveAndEnabled) { Restore(); Ready(); } }
    }
}
