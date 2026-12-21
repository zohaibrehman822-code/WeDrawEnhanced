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
    public bool IsReady { get; private set; }
    public float PressScale => pressScale;

    private void Awake() => Initialize();
    private void Initialize()
    {
        if (initialized) return;
        pieces = new[] { header, board, drawings, leftArrow, rightArrow, backButton, closeButton };
        foreach (var piece in pieces) piece.Cache();
        buttons = GetComponentsInChildren<PictureSelectionButtonMotion>(true);
        foreach (var button in buttons) button.CachePose();
        initialized = true;
    }

    private Page ActivePage()
    {
        foreach (var page in pages) if (page.root.activeSelf) return page;
        return null;
    }

    private void OnEnable()
    {
        Initialize();
        StopMotion();
        RestorePose();
        SetReady(false);
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        Enter(header, Vector2.up * headerDistance, headerDuration, 0f, 0.96f);
        Enter(board, Vector2.down * boardDistance, boardDuration, 0f, 0.98f);
        MoveDrawings(Vector2.down * boardDistance, boardDuration, false);
        Enter(leftArrow, Vector2.left * arrowDistance, arrowDuration, 0.06f, 0.88f);
        Enter(rightArrow, Vector2.right * arrowDistance, arrowDuration, 0.06f, 0.88f);
        Enter(backButton, Vector2.zero, 0.25f, 0.12f, 0.85f);
        Enter(closeButton, Vector2.zero, 0.25f, 0.12f, 0.85f);
        SpawnTiles(ActivePage(), pictureDelay);
        transition.OnComplete(FinishTransition);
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
        transition.Insert(delay, piece.rect.DOAnchorPos(piece.position, duration).SetEase(Ease.OutCubic));
        transition.Insert(delay, piece.rect.DOScale(piece.scale, duration).SetEase(Ease.OutBack, 1.2f));
        transition.Insert(delay, piece.group.DOFade(1f, duration * 0.55f).SetEase(Ease.OutQuad));
    }

    private void MoveDrawings(Vector2 offset, float duration, bool closing)
    {
        Vector2 target = drawings.position + LocalOffset(drawings, offset);
        if (closing) transition.Insert(0f, drawings.rect.DOAnchorPos(target, duration).SetEase(Ease.InCubic));
        else
        {
            drawings.rect.anchoredPosition = target;
            transition.Insert(0f, drawings.rect.DOAnchorPos(drawings.position, duration).SetEase(Ease.OutCubic));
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
            float start = delay + i * pictureStagger;
            transition.Insert(start, DOTween.To(() => 0f, progress =>
            {
                float size = DOVirtual.EasedValue(pictureStartScale, 1f, progress, Ease.OutBack, pictureOvershoot);
                float wobble = Mathf.Sin(progress * Mathf.PI * 3f) * Mathf.Sin(progress * Mathf.PI)
                    * (1f - progress) * pictureJelly;
                tile.Rect.localScale = Vector3.Scale(tile.RestScale, new Vector3(size + wobble, size - wobble, 1f));
            }, 1f, pictureDuration).SetEase(Ease.Linear));
            transition.Insert(start, tile.Group.DOFade(1f, pictureDuration * 0.45f).SetEase(Ease.OutQuad));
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
            .Append(button.Rect.DOScale(button.RestScale, pressDuration * 2f / 3f).SetEase(Ease.OutBack, 0.7f))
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
        Exit(header, Vector2.up * headerDistance);
        Exit(board, Vector2.down * boardDistance);
        MoveDrawings(Vector2.down * boardDistance, closingDuration, true);
        transition.Join(drawings.group.DOFade(0f, closingDuration));
        Exit(leftArrow, Vector2.left * arrowDistance);
        Exit(rightArrow, Vector2.right * arrowDistance);
        Exit(backButton, Vector2.zero);
        Exit(closeButton, Vector2.zero);
        var page = ActivePage();
        if (page != null) for (int i = 0; i < page.tiles.Length; i++)
        {
            var tile = page.tiles[i];
            float delay = (page.tiles.Length - 1 - i) * closingPictureStagger;
            transition.Insert(delay, tile.Rect.DOScale(tile.RestScale * 0.7f, closingDuration * 0.65f).SetEase(Ease.InCubic));
            transition.Insert(delay, tile.Group.DOFade(0f, closingDuration * 0.65f));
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

    private void Exit(Piece piece, Vector2 offset)
    {
        transition.Insert(0f, piece.rect.DOAnchorPos(piece.position + LocalOffset(piece, offset), closingDuration).SetEase(Ease.InCubic));
        transition.Insert(0f, piece.rect.DOScale(piece.scale * 0.95f, closingDuration).SetEase(Ease.InCubic));
        transition.Insert(0f, piece.group.DOFade(0f, closingDuration));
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
}
