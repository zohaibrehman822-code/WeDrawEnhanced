using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public sealed class PictureSelectionMotion : MonoBehaviour
{
    [Serializable]
    public sealed class Piece
    {
        public RectTransform rect;
        public CanvasGroup group;
        [NonSerialized] public Vector2 position;
        [NonSerialized] public Vector3 scale;
        public void Cache() { position = rect.anchoredPosition; scale = rect.localScale; }
        public void Reset() { rect.anchoredPosition = position; rect.localScale = scale; group.alpha = 1f; }
    }

    [Serializable]
    public sealed class Page
    {
        public GameObject root;
        public PictureSelectionButtonMotion[] tiles;
    }

    [Header("Scene References")]
    [SerializeField] private RectTransform referenceContent;
    [SerializeField] private CanvasGroup interactionGroup;
    [SerializeField] private Piece header, board, drawings, leftArrow, rightArrow, backButton, closeButton;
    [SerializeField] private Page[] pages;
    [SerializeField] private bool animationsEnabled = true;
    [SerializeField] private Ease entranceEase = Ease.OutCubic;
    [SerializeField] private Ease landingEase = Ease.OutBack;
    [SerializeField] private Ease exitEase = Ease.InCubic;
    [SerializeField, Range(0f, 2f)] private float shellOvershoot = 0.6f;
    [SerializeField, Min(0f)] private float pictureRise = 18f;
    [SerializeField, Range(1f, 1.1f)] private float selectionScale = 1.025f;
    [Header("Opening (seconds / design pixels)")]
    [SerializeField, Min(0.05f)] private float headerDuration = 0.42f;
    [SerializeField] private float headerDistance = 80f;
    [SerializeField, Min(0.05f)] private float boardDuration = 0.42f;
    [SerializeField] private float boardDistance = 110f;
    [SerializeField, Min(0.05f)] private float arrowDuration = 0.34f;
    [SerializeField] private float arrowDistance = 140f;
    [Header("Picture Spawn / Category Change")]
    [SerializeField, Min(0f)] private float pictureDelay = 0.18f;
    [SerializeField, Min(0.05f)] private float pictureDuration = 0.28f;
    [SerializeField, Min(0f)] private float pictureStagger = 0.035f;
    [SerializeField, Range(0.05f, 1f)] private float pictureStartScale = 0.25f;
    [SerializeField, Range(0f, 4f)] private float pictureOvershoot = 1.7f;
    [SerializeField, Range(0f, 0.15f)] private float pictureJelly = 0.075f;
    [SerializeField, Min(0.05f)] private float categoryExitDuration = 0.1f;
    [SerializeField, Range(0.1f, 1f)] private float categoryExitScale = 0.6f;
    [Header("Idle Header / Arrow Attention")]
    [SerializeField, Range(0f, 0.06f)] private float headerPulse = 0.022f;
    [SerializeField, Min(0.1f)] private float headerHalfCycle = 1.7f;
    [SerializeField, Min(0.5f)] private float arrowAttentionInterval = 3.2f;
    [SerializeField, Range(0f, 0.3f)] private float arrowPunch = 0.16f;
    [SerializeField, Min(0.1f)] private float arrowPunchDuration = 0.46f;
    [Header("Sequential Tile Shine")]
    [SerializeField] private bool shineEnabled = true;
    [SerializeField, Min(0f)] private float shineStartDelay = 0.5f;
    [SerializeField, Min(0.1f)] private float shineDuration = 0.42f;
    [SerializeField, Min(0f)] private float shineGap = 0.12f;
    [Header("Press / Closing")]
    [SerializeField, Range(0.6f, 1f)] private float pressScale = 0.94f;
    [SerializeField, Min(0.05f)] private float pressDuration = 0.14f;
    [SerializeField, Min(0.1f)] private float closingDuration = 0.28f;
    [SerializeField, Min(0f)] private float closingPictureStagger = 0.01f;

    private Piece[] pieces;
    private PictureSelectionButtonMotion[] buttons;
    private readonly List<Tween> ambient = new List<Tween>();
    private Sequence shineSequence;
    private Sequence transition;
    private bool initialized;
    private RectTransform viewport;
    private readonly Vector3[] corners = new Vector3[4];
    private readonly Vector3[] viewportCorners = new Vector3[4];
    public bool IsReady { get; private set; }
    public float PressScale => pressScale;
    public bool CanAnimateFeedback => animationsEnabled;

    private void Awake() => Initialize();
    private void Initialize()
    {
        if (initialized) return;
        pieces = new[] { header, board, drawings, leftArrow, rightArrow, backButton, closeButton };
        foreach (var piece in pieces) piece.Cache();
        buttons = GetComponentsInChildren<PictureSelectionButtonMotion>(true);
        viewport = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        foreach (var button in buttons) button.CachePose();
        initialized = true;
    }

    private Page ActivePage()
    {
        foreach (var page in pages) if (page.root.activeSelf) return page;
        return null;
    }

    private void OnEnable() => PlayOpening();

    public void PlayOpening()
    {
        Initialize();
        StopMotion();
        RestorePose();
        SetReady(false);
        if (!animationsEnabled) { FinishTransition(); return; }
        Canvas.ForceUpdateCanvases();
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        Enter(header, OutsideOffset(header, Vector2.up, headerDistance), headerDuration, 0f, 0.96f);
        Enter(board, Vector2.down * boardDistance, boardDuration, 0.04f, 0.97f);
        MoveDrawings(Vector2.down * boardDistance, boardDuration, false, 0.04f);
        drawings.group.alpha = 0f;
        transition.Insert(0.12f, drawings.group.DOFade(1f, 0.22f).SetEase(entranceEase));
        Enter(leftArrow, Vector2.left * arrowDistance, arrowDuration, 0.12f, 0.94f);
        Enter(rightArrow, Vector2.right * arrowDistance, arrowDuration, 0.16f, 0.94f);
        Enter(backButton, OutsideOffset(backButton, Vector2.left, arrowDistance), 0.3f, 0.08f, 0.94f);
        Enter(closeButton, OutsideOffset(closeButton, Vector2.right, arrowDistance), 0.3f, 0.14f, 0.9f);
        SpawnTiles(ActivePage(), pictureDelay);
        transition.OnComplete(FinishTransition);
    }

    // Return design-space offsets from the actual viewport, including wide/tablet layouts.
    private Vector2 OutsideOffset(Piece piece, Vector2 direction, float padding)
    {
        piece.rect.GetWorldCorners(corners); viewport.GetWorldCorners(viewportCorners);
        float minX = float.PositiveInfinity, maxX = float.NegativeInfinity, minY = float.PositiveInfinity;
        float left = float.PositiveInfinity, right = float.NegativeInfinity, top = float.NegativeInfinity;
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = referenceContent.InverseTransformPoint(corners[i]);
            Vector3 v = referenceContent.InverseTransformPoint(viewportCorners[i]);
            minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x); minY = Mathf.Min(minY, p.y);
            left = Mathf.Min(left, v.x); right = Mathf.Max(right, v.x); top = Mathf.Max(top, v.y);
        }
        float distance = direction.x < 0f ? maxX - left : direction.x > 0f ? right - minX : top - minY;
        return direction * (Mathf.Max(0f, distance) + padding);
    }

    private Vector2 LocalOffset(Piece piece, Vector2 offset)
    {
        return offset * referenceContent.lossyScale.x / piece.rect.parent.lossyScale.x;
    }

    private void Enter(Piece piece, Vector2 offset, float duration, float delay, float startScale)
    {
        piece.rect.anchoredPosition = piece.position + LocalOffset(piece, offset);
        piece.rect.localScale = piece.scale * startScale;
        piece.group.alpha = 0f;
        transition.Insert(delay, piece.rect.DOAnchorPos(piece.position, duration).SetEase(entranceEase));
        transition.Insert(delay, piece.rect.DOScale(piece.scale, duration).SetEase(piece == board ? Ease.OutCubic : landingEase, shellOvershoot));
        transition.Insert(delay, piece.group.DOFade(1f, duration * 0.55f).SetEase(Ease.OutQuad));
    }

    private void MoveDrawings(Vector2 offset, float duration, bool closing, float delay = 0f)
    {
        Vector2 target = drawings.position + LocalOffset(drawings, offset);
        if (closing) transition.Insert(delay, drawings.rect.DOAnchorPos(target, duration).SetEase(exitEase));
        else
        {
            drawings.rect.anchoredPosition = target;
            transition.Insert(delay, drawings.rect.DOAnchorPos(drawings.position, duration).SetEase(entranceEase));
        }
    }

    private void SpawnTiles(Page page, float delay)
    {
        if (page == null) return;
        for (int i = 0; i < page.tiles.Length; i++)
        {
            var tile = page.tiles[i];
            tile.RestorePose();
            tile.Rect.localScale = Vector3.Scale(tile.RestScale, new Vector3(pictureStartScale, pictureStartScale, 1f));
            tile.Group.alpha = 0f;
            var rise = Vector2.up * pictureRise * referenceContent.lossyScale.y / tile.Rect.parent.lossyScale.y;
            tile.Rect.anchoredPosition = tile.RestPosition - rise;
            float start = delay + i * pictureStagger;
            transition.Insert(start, DOTween.To(() => 0f, progress =>
            {
                float size = DOVirtual.EasedValue(pictureStartScale, 1f, progress, Ease.OutBack, pictureOvershoot);
                float wobble = Mathf.Sin(progress * Mathf.PI * 3f) * Mathf.Sin(progress * Mathf.PI)
                    * (1f - progress) * pictureJelly;
                tile.Rect.localScale = Vector3.Scale(tile.RestScale, new Vector3(size + wobble, size - wobble, 1f));
            }, 1f, pictureDuration).SetEase(Ease.Linear));
            transition.Insert(start, tile.Group.DOFade(1f, pictureDuration * 0.45f).SetEase(Ease.OutQuad));
            transition.Insert(start, tile.Rect.DOAnchorPos(tile.RestPosition, pictureDuration).SetEase(entranceEase));
        }
    }

    private void SetReady(bool ready)
    {
        IsReady = ready;
        // Keep the shell bright during category changes. Button callbacks are
        // also gated by IsReady, including keyboard/controller Submit events.
        interactionGroup.interactable = true;
        interactionGroup.blocksRaycasts = ready;
    }

    private void FinishTransition()
    {
        transition = null;
        SetReady(true);
        StartAmbient();
    }

    public void PauseAmbientForPress()
    {
        foreach (var tween in ambient) tween.Pause();
        StopShine();
    }

    public void ResumeAmbientAfterPress()
    {
        if (!IsReady || !isActiveAndEnabled) return;
        if (ambient.Count == 0) StartAmbient();
        else
        {
            foreach (var tween in ambient) tween.Play();
            StartShine();
        }
    }

    private void StartAmbient()
    {
        StopAmbient();
        if (!animationsEnabled) return;
        ambient.Add(header.rect.DOScale(header.scale * (1f + headerPulse), headerHalfCycle)
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetId(this));
        Attention(leftArrow, 0f);
        Attention(rightArrow, 0.65f);
        StartShine();
    }

    private void StartShine()
    {
        StopShine();
        var page = ActivePage();
        if (!shineEnabled || page == null) return;
        var sweep = DOTween.Sequence().SetUpdate(true).SetId(this);
        sweep.AppendInterval(shineStartDelay);
        foreach (var tile in page.tiles)
        {
            var shine = tile.Shine;
            if (shine == null) continue;
            sweep.AppendCallback(() => shine.Progress = 0f);
            sweep.Append(DOTween.To(() => 0f, value => shine.Progress = value, 1f, shineDuration).SetEase(Ease.InOutSine));
            sweep.AppendCallback(shine.Hide);
            sweep.AppendInterval(shineGap);
        }
        shineSequence = sweep.SetLoops(-1);
    }

    private void Attention(Piece piece, float phase)
    {
        ambient.Add(DOTween.Sequence().SetUpdate(true).SetId(this)
            .AppendInterval(arrowAttentionInterval + phase)
            .Append(piece.rect.DOPunchScale(Vector3.one * arrowPunch, arrowPunchDuration, 4, 0.5f))
            .SetLoops(-1));
    }

    private void StopShine()
    {
        shineSequence?.Kill();
        shineSequence = null;
        foreach (var page in pages) foreach (var tile in page.tiles) if (tile.Shine != null) tile.Shine.Hide();
    }

    private void StopAmbient(bool resetShell = true)
    {
        foreach (var tween in ambient) tween.Kill();
        ambient.Clear();
        if (resetShell)
        {
            header.rect.localScale = header.scale;
            leftArrow.rect.localScale = leftArrow.scale;
            rightArrow.rect.localScale = rightArrow.scale;
        }
        StopShine();
    }

    public void Submit(PictureSelectionButtonMotion button, UnityAction action, bool changeCategory)
    {
        if (!IsReady || !isActiveAndEnabled) return;
        SetReady(false);
        button.StopFeedback();
        if (!animationsEnabled)
        {
            try { action?.Invoke(); }
            finally { if (this != null && isActiveAndEnabled) { RestorePose(); FinishTransition(); } }
            return;
        }
        if (changeCategory)
        {
            // Freeze the shell's current idle pose/phase; only the cards animate.
            PauseAmbientForPress();
            ChangeCategory(action);
            return;
        }
        StopAmbient(false);
        transition = DOTween.Sequence().SetUpdate(true).SetId(this)
            .Append(button.Rect.DOScale(button.RestScale * pressScale, pressDuration / 3f).SetEase(Ease.OutQuad))
            .Append(button.Rect.DOScale(button.RestScale * selectionScale, pressDuration * 2f / 3f).SetEase(entranceEase))
            .OnComplete(() =>
            {
                transition = null;
                Close(action);
            });
    }

    private void ChangeCategory(UnityAction action)
    {
        var oldPage = ActivePage();
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        if (oldPage != null) foreach (var tile in oldPage.tiles)
        {
            transition.Join(tile.Rect.DOScale(tile.RestScale * categoryExitScale, categoryExitDuration).SetEase(Ease.InQuad));
            transition.Join(tile.Group.DOFade(0f, categoryExitDuration));
        }
        if (oldPage == null) transition.AppendInterval(categoryExitDuration);
        transition.OnComplete(() =>
        {
            transition = null;
            action?.Invoke();
            if (!isActiveAndEnabled) return;
            if (oldPage != null) foreach (var tile in oldPage.tiles) tile.RestorePose();
            transition = DOTween.Sequence().SetUpdate(true).SetId(this);
            SpawnTiles(ActivePage(), 0f);
            transition.OnComplete(() =>
            {
                transition = null;
                SetReady(true);
                ResumeAmbientAfterPress();
            });
        });
    }

    private void Close(UnityAction action)
    {
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        Exit(header, OutsideOffset(header, Vector2.up, headerDistance), 0.08f);
        Exit(board, Vector2.down * boardDistance, 0.04f);
        MoveDrawings(Vector2.down * boardDistance, closingDuration, true, 0.04f);
        transition.Insert(0.04f, drawings.group.DOFade(0f, closingDuration));
        Exit(leftArrow, Vector2.left * arrowDistance, 0.04f);
        Exit(rightArrow, Vector2.right * arrowDistance, 0.07f);
        Exit(backButton, OutsideOffset(backButton, Vector2.left, arrowDistance), 0.08f);
        Exit(closeButton, OutsideOffset(closeButton, Vector2.right, arrowDistance), 0.05f);
        var page = ActivePage();
        if (page != null) for (int i = 0; i < page.tiles.Length; i++)
        {
            var tile = page.tiles[i];
            float delay = (page.tiles.Length - 1 - i) * closingPictureStagger;
            transition.Insert(delay, tile.Rect.DOScale(tile.RestScale * 0.94f, closingDuration * 0.8f).SetEase(exitEase));
            transition.Insert(delay, tile.Rect.DOAnchorPos(tile.RestPosition - Vector2.up * pictureRise * referenceContent.lossyScale.y / tile.Rect.parent.lossyScale.y, closingDuration * 0.8f).SetEase(exitEase));
            transition.Insert(delay, tile.Group.DOFade(0f, closingDuration * 0.8f));
        }
        transition.OnComplete(() =>
        {
            transition = null;
            action?.Invoke();
            if (this != null && isActiveAndEnabled)
            {
                RestorePose();
                FinishTransition();
            }
        });
    }

    private void Exit(Piece piece, Vector2 offset, float delay)
    {
        transition.Insert(delay, piece.rect.DOAnchorPos(piece.position + LocalOffset(piece, offset), closingDuration).SetEase(exitEase));
        transition.Insert(delay, piece.rect.DOScale(piece.scale * 0.97f, closingDuration).SetEase(exitEase));
        transition.Insert(delay, piece.group.DOFade(0f, closingDuration));
    }

    private void StopMotion()
    {
        transition?.Kill();
        transition = null;
        StopAmbient();
        foreach (var button in buttons) button.StopFeedback();
    }

    private void RestorePose()
    {
        foreach (var piece in pieces) piece.Reset();
        foreach (var page in pages) foreach (var tile in page.tiles) tile.RestorePose();
        interactionGroup.alpha = 1f;
    }

    private void OnDisable()
    {
        if (!initialized) return;
        SetReady(false);
        StopMotion();
        RestorePose();
    }
    private void OnDestroy()
    {
        // OnDisable restores poses; destruction only releases owned handles (children may be gone).
        transition?.Kill(); shineSequence?.Kill();
        foreach (var tween in ambient) tween.Kill();
        ambient.Clear();
    }
}
