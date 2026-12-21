using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Owns the menu's DOTween Pro sequences, input gate and deferred navigation.</summary>
[DisallowMultipleComponent]
public sealed class MainMenuAnimationController : MonoBehaviour
{
    public enum EntryEdge { Left, Right, Top, Bottom }

    [Serializable]
    private sealed class EntranceSettings
    {
        [Min(0f)] public float delay;
        [Min(0.05f)] public float duration = 0.5f;
        [Min(0f)] public float stagger;
        [Range(0.5f, 1f)] public float startScale = 0.94f;
        public Ease moveEase = Ease.OutCubic;
        public Ease scaleEase = Ease.OutBack;
        [Range(0f, 3f)] public float bounceStrength = 1f;
        [Range(0f, 0.12f)] public float jellyIntensity = 0.04f;
        [Range(1f, 4f)] public float jellyOscillations = 2f;
    }

    [Serializable]
    private sealed class CardVariant
    {
        public string label;
        public EntryEdge edge;
        [Tooltip("Inner cards lead so cards entering from the same side do not cross.")]
        [Min(0)] public int staggerOrder;
        [Range(0.5f, 1.5f)] public float durationMultiplier = 1f;
        [Range(0f, 2f)] public float jellyMultiplier = 1f;
        [Range(0f, 2f)] public float bounceMultiplier = 1f;
        public CardVariant(string label, EntryEdge edge, float duration, float jelly, float bounce, int order = 0)
        {
            this.label = label; this.edge = edge; durationMultiplier = duration;
            jellyMultiplier = jelly; bounceMultiplier = bounce;
            staggerOrder = order;
        }
    }

    [Header("Scene references — preserve the existing Button actions")]
    [SerializeField] private RectTransform referenceContent;
    [SerializeField] private CanvasGroup interactionGroup;
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private MainMenuButtonMotion settingsButton;
    [SerializeField] private MainMenuButtonMotion[] modeCards;
    [SerializeField] private MainMenuButtonMotion[] footerButtons;
    [SerializeField] private PictureTileShine[] cardShines;

    [Header("Cinematic entrance — seconds, scale and landing")]
    [SerializeField] private EntranceSettings logoEntrance = new EntranceSettings
        { duration = 0.65f, startScale = 0.88f, bounceStrength = 0.9f, jellyIntensity = 0.035f };
    [SerializeField] private EntranceSettings settingsEntrance = new EntranceSettings
        { delay = 0.1f, duration = 0.42f, startScale = 0.96f, bounceStrength = 0.5f, jellyIntensity = 0f };
    [SerializeField] private EntranceSettings cardEntrance = new EntranceSettings
        { delay = 0.22f, duration = 0.58f, stagger = 0.085f, startScale = 0.92f,
            bounceStrength = 1.15f, jellyIntensity = 0.055f };
    [SerializeField] private EntranceSettings footerEntrance = new EntranceSettings
        { delay = 0.7f, duration = 0.42f, stagger = 0.065f, startScale = 0.98f,
            bounceStrength = 0.5f, jellyIntensity = 0f };
    [Tooltip("Paint/Color Fill enter left; Drawing/Learn enter right. Each has its own landing rhythm.")]
    [SerializeField] private CardVariant[] cardVariants =
    {
        new CardVariant("Paint", EntryEdge.Left, 1f, 1f, 1f, 2),
        new CardVariant("Color Fill", EntryEdge.Left, 1.05f, 0.9f, 0.9f, 0),
        new CardVariant("Drawing", EntryEdge.Right, 0.96f, 1.05f, 1.05f, 1),
        new CardVariant("Learn", EntryEdge.Right, 1.08f, 0.95f, 0.95f, 3)
    };
    [Tooltip("Clearance outside the actual viewport, in reference-design pixels.")]
    [SerializeField, Min(0f)] private float offscreenPadding = 32f;
    [SerializeField] private bool fadeOnFirstOpen = true;
    [SerializeField] private bool fadeOnReturn;

    [Header("Reverse exit — every piece leaves through its entrance edge")]
    [SerializeField, Min(0.05f)] private float closingDuration = 0.3f;
    [SerializeField, Min(0f)] private float closingStagger = 0.018f;
    [SerializeField, Range(0.5f, 1f)] private float closingScale = 0.96f;
    [SerializeField] private Ease closingEase = Ease.InCubic;

    [Header("Click — squash, elastic release, then reverse exit")]
    [SerializeField, Range(0.8f, 1f)] private float pressScale = 0.96f;
    [SerializeField, Range(0f, 0.12f)] private float pressSquash = 0.045f;
    [SerializeField, Min(0.03f)] private float pressDuration = 0.07f;
    [SerializeField, Min(0.05f)] private float releaseDuration = 0.23f;
    [SerializeField, Range(0f, 3f)] private float releaseBounce = 1.6f;
    [SerializeField, Range(0f, 0.1f)] private float releaseJelly = 0.045f;
    [SerializeField, Range(0f, 0.08f)] private float releaseLift = 0.025f;

    [Header("Idle — restrained logo float")]
    [SerializeField] private bool logoFloatEnabled = true;
    [SerializeField, Min(0f)] private float logoFloatPixels = 5f;
    [SerializeField, Min(0.1f)] private float logoFloatHalfCycle = 2.5f;

    [Header("Gloss — existing sprite-clipped overlays, one at a time")]
    [SerializeField] private bool shineEnabled = true;
    [SerializeField, Min(0f)] private float shineFirstDelay = 2.2f;
    [SerializeField, Min(0.1f)] private float shineDuration = 0.75f;
    [SerializeField, Min(0f)] private float shineMinInterval = 4.5f;
    [SerializeField, Min(0f)] private float shineMaxInterval = 6f;
    [SerializeField, Range(0f, 0.3f)] private float shineOpacity = 0.16f;

    private Sequence transition;
    private Tween logoIdle;
    private Tween shineTween;
    private RectTransform viewport;
    private Vector2 logoPosition;
    private Vector3 logoScale;
    private Quaternion logoRotation;
    private readonly Vector3[] viewportCorners = new Vector3[4];
    private readonly Vector3[] localCorners = new Vector3[4];
    private readonly HashSet<MainMenuButtonMotion> pressedButtons = new HashSet<MainMenuButtonMotion>();
    private readonly CardVariant defaultVariant = new CardVariant("Card", EntryEdge.Right, 1f, 1f, 1f);
    private bool initialized;
    private bool hasOpened;
    private int nextShine;
    public bool IsReady { get; private set; }

    private void Awake() => Initialize();
    private void Initialize()
    {
        if (initialized) return;
        viewport = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        logoPosition = logo.anchoredPosition; logoScale = logo.localScale; logoRotation = logo.localRotation;
        settingsButton.CachePose();
        foreach (var item in modeCards) item.CachePose();
        foreach (var item in footerButtons) item.CachePose();
        initialized = true;
    }

    private void OnEnable() { Initialize(); PlayOpening(); }
    private void OnDisable()
    {
        IsReady = false;
        StopMotion();
        if (initialized) RestorePose();
        interactionGroup.blocksRaycasts = false;
    }
    private void OnDestroy() => StopMotion();

    private void StopMotion()
    {
        transition?.Kill(); transition = null;
        logoIdle?.Kill(); logoIdle = null;
        StopShine(); pressedButtons.Clear();
        if (settingsButton != null) settingsButton.StopFeedback();
        if (modeCards != null) foreach (var item in modeCards) if (item != null) item.StopFeedback();
        if (footerButtons != null) foreach (var item in footerButtons) if (item != null) item.StopFeedback();
    }

    private void StopShine()
    {
        shineTween?.Kill(); shineTween = null;
        if (cardShines != null) foreach (var shine in cardShines) if (shine != null) shine.Hide();
    }

    private void RestorePose()
    {
        logo.anchoredPosition = logoPosition; logo.localScale = logoScale; logo.localRotation = logoRotation;
        logoGroup.alpha = 1f;
        settingsButton.RestorePose();
        foreach (var item in modeCards) item.RestorePose();
        foreach (var item in footerButtons) item.RestorePose();
        interactionGroup.alpha = 1f;
        // Preserve Button tint; gate pointers and Submit through blocksRaycasts/IsReady.
        interactionGroup.interactable = true;
    }

    public void PlayOpening()
    {
        if (!isActiveAndEnabled) return;
        Initialize(); IsReady = false; StopMotion(); RestorePose();
        interactionGroup.blocksRaycasts = false;
        Canvas.ForceUpdateCanvases();
        bool fade = hasOpened ? fadeOnReturn : fadeOnFirstOpen;
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        Enter(logo, logoGroup, logoPosition, logoScale, EntryEdge.Top, logoEntrance, 0, fade);
        Enter(settingsButton, EntryEdge.Left, settingsEntrance, 0, fade);
        for (int i = 0; i < modeCards.Length; i++)
        {
            var variant = Variant(i);
            Enter(modeCards[i], variant.edge, cardEntrance, variant.staggerOrder, fade,
                variant.durationMultiplier, variant.jellyMultiplier, variant.bounceMultiplier);
        }
        for (int i = 0; i < footerButtons.Length; i++) Enter(footerButtons[i], EntryEdge.Bottom, footerEntrance, i, fade);
        transition.OnComplete(() =>
        {
            transition = null; hasOpened = true; IsReady = true;
            interactionGroup.blocksRaycasts = true; StartIdle();
        });
    }

    private CardVariant Variant(int index) => cardVariants != null && cardVariants.Length > 0
        ? cardVariants[index % cardVariants.Length] ?? defaultVariant : defaultVariant;

    private void Enter(MainMenuButtonMotion item, EntryEdge edge, EntranceSettings settings,
        int index, bool fade, float duration = 1f, float jelly = 1f, float bounce = 1f) =>
        Enter(item.Rect, item.Group, item.RestPosition, item.RestScale, edge, settings, index, fade, duration, jelly, bounce);

    private void Enter(RectTransform rect, CanvasGroup group, Vector2 position, Vector3 scale,
        EntryEdge edge, EntranceSettings settings, int index, bool fade,
        float durationMultiplier = 1f, float jellyMultiplier = 1f, float bounceMultiplier = 1f)
    {
        Vector3 start = new Vector3(settings.startScale, settings.startScale, 1f);
        rect.localScale = Vector3.Scale(scale, start);
        rect.anchoredPosition = OffscreenPosition(rect, position, rect.localScale, edge);
        group.alpha = fade ? 0f : 1f;
        float delay = settings.delay + index * settings.stagger;
        float duration = Mathf.Max(0.05f, settings.duration * durationMultiplier);
        transition.Insert(delay, rect.DOAnchorPos(position, duration).SetEase(settings.moveEase));
        transition.Insert(delay, ScaleLanding(rect, scale, start, duration, settings.scaleEase,
            settings.bounceStrength * bounceMultiplier, settings.jellyIntensity * jellyMultiplier, settings.jellyOscillations));
        if (fade) transition.Insert(delay, group.DOFade(1f, duration * 0.65f).SetEase(Ease.OutCubic));
    }

    // One scale writer combines the spring landing and opposing X/Y deformation.
    private Tween ScaleLanding(RectTransform rect, Vector3 rest, Vector3 start, float duration,
        Ease ease, float bounce, float jelly, float oscillations, float lift = 0f)
    {
        return DOTween.To(() => 0f, progress =>
        {
            float eased = DOVirtual.EasedValue(0f, 1f, progress, ease, bounce);
            float wobble = Mathf.Sin(progress * Mathf.PI * 2f * oscillations)
                * Mathf.Sin(progress * Mathf.PI) * (1f - progress) * jelly;
            float rise = Mathf.Sin(progress * Mathf.PI) * lift;
            rect.localScale = Vector3.Scale(rest, new Vector3(
                Mathf.LerpUnclamped(start.x, 1f, eased) + wobble + rise,
                Mathf.LerpUnclamped(start.y, 1f, eased) - wobble + rise, 1f));
        }, 1f, duration).SetEase(Ease.Linear);
    }

    // Viewport edges in the element's parent frame also cover the legacy footer scale.
    private Vector2 OffscreenPosition(RectTransform rect, Vector2 rest, Vector3 scale, EntryEdge edge)
    {
        viewport.GetWorldCorners(viewportCorners);
        float left = float.PositiveInfinity, right = float.NegativeInfinity;
        float bottom = float.PositiveInfinity, top = float.NegativeInfinity;
        foreach (var corner in viewportCorners)
        {
            var local = rect.parent.InverseTransformPoint(corner);
            left = Mathf.Min(left, local.x); right = Mathf.Max(right, local.x);
            bottom = Mathf.Min(bottom, local.y); top = Mathf.Max(top, local.y);
        }
        rect.GetLocalCorners(localCorners);
        Vector2 anchor = (Vector2)rect.localPosition - rect.anchoredPosition;
        float minX = float.PositiveInfinity, maxX = float.NegativeInfinity;
        float minY = float.PositiveInfinity, maxY = float.NegativeInfinity;
        foreach (var corner in localCorners)
        {
            Vector2 local = (Vector2)(rect.localRotation * Vector3.Scale(corner, scale)) + anchor;
            minX = Mathf.Min(minX, local.x); maxX = Mathf.Max(maxX, local.x);
            minY = Mathf.Min(minY, local.y); maxY = Mathf.Max(maxY, local.y);
        }
        float padX = offscreenPadding * referenceContent.lossyScale.x / rect.parent.lossyScale.x;
        float padY = offscreenPadding * referenceContent.lossyScale.y / rect.parent.lossyScale.y;
        switch (edge)
        {
            case EntryEdge.Left: return new Vector2(left - maxX - padX, rest.y);
            case EntryEdge.Right: return new Vector2(right - minX + padX, rest.y);
            case EntryEdge.Top: return new Vector2(rest.x, top - minY + padY);
            default: return new Vector2(rest.x, bottom - maxY - padY);
        }
    }

    private void StartIdle()
    {
        if (logoFloatEnabled && logoFloatPixels > 0f)
            logoIdle = logo.DOAnchorPosY(logoPosition.y + logoFloatPixels, Mathf.Max(0.1f, logoFloatHalfCycle))
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetId(this);
        ScheduleShine(shineFirstDelay);
    }

    private void ScheduleShine(float delay)
    {
        if (!shineEnabled || cardShines == null || cardShines.Length == 0 || !IsReady || pressedButtons.Count > 0) return;
        shineTween = DOVirtual.DelayedCall(Mathf.Max(0f, delay), () =>
        {
            if (!IsReady || !isActiveAndEnabled || pressedButtons.Count > 0) return;
            var shine = cardShines[nextShine++ % cardShines.Length];
            if (shine == null) { ScheduleShine(shineMinInterval); return; }
            Color tint = shine.color; tint.a = shineOpacity; shine.color = tint;
            shine.Progress = 0f;
            shineTween = DOTween.To(() => shine.Progress, x => shine.Progress = x, 1f, Mathf.Max(0.1f, shineDuration))
                .SetEase(Ease.Linear).SetUpdate(true).SetId(this).OnComplete(() =>
                {
                    shine.Hide();
                    ScheduleShine(UnityEngine.Random.Range(shineMinInterval, Mathf.Max(shineMinInterval, shineMaxInterval)));
                });
        }, true).SetId(this);
    }

    public void PauseIdle(MainMenuButtonMotion item)
    {
        if (!IsReady || !pressedButtons.Add(item)) return;
        logoIdle?.Pause(); StopShine();
    }

    public void ResumeIdle(MainMenuButtonMotion item)
    {
        if (!pressedButtons.Remove(item) || pressedButtons.Count > 0 || !IsReady || !isActiveAndEnabled) return;
        logoIdle?.Play(); ScheduleShine(shineFirstDelay);
    }

    public bool IsModeCard(MainMenuButtonMotion item) => Array.IndexOf(modeCards, item) >= 0;
    private Vector3 PressedScale(MainMenuButtonMotion item)
    {
        float squash = IsModeCard(item) ? pressSquash : 0f;
        return new Vector3(pressScale * (1f + squash), pressScale * (1f - squash), 1f);
    }
    public Tween CreatePressTween(MainMenuButtonMotion item) =>
        item.Rect.DOScale(Vector3.Scale(item.RestScale, PressedScale(item)), Mathf.Max(0.03f, pressDuration))
            .SetEase(Ease.OutCubic).SetUpdate(true).SetId(item);

    public Tween CreateReleaseTween(MainMenuButtonMotion item)
    {
        int index = Array.IndexOf(modeCards, item);
        float variation = index >= 0 ? Variant(index).jellyMultiplier : 0f;
        Vector3 start = new Vector3(item.Rect.localScale.x / item.RestScale.x, item.Rect.localScale.y / item.RestScale.y, 1f);
        return ScaleLanding(item.Rect, item.RestScale, start, Mathf.Max(0.05f, releaseDuration),
            Ease.OutBack, releaseBounce, releaseJelly * variation, 2f, index >= 0 ? releaseLift : 0f).SetUpdate(true).SetId(item);
    }

    public void Select(MainMenuButtonMotion selected, UnityAction afterClose)
    {
        if (!IsReady || !isActiveAndEnabled || !IsModeCard(selected)) return;
        BeginClose();
        transition.Append(CreatePressTween(selected));
        var variant = Variant(Array.IndexOf(modeCards, selected));
        transition.Append(ScaleLanding(selected.Rect, selected.RestScale, PressedScale(selected), releaseDuration,
            Ease.OutBack, releaseBounce * variant.bounceMultiplier, releaseJelly * variant.jellyMultiplier, 2f, releaseLift));
        AppendReverseExit(pressDuration + releaseDuration);
        FinishClose(afterClose);
    }

    public void Close(UnityAction afterClose)
    {
        if (!IsReady || !isActiveAndEnabled) return;
        BeginClose(); AppendReverseExit(0f); FinishClose(afterClose);
    }
    private void BeginClose()
    {
        IsReady = false; StopMotion(); interactionGroup.blocksRaycasts = false;
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
    }
    private void AppendReverseExit(float start)
    {
        int order = 0;
        for (int i = footerButtons.Length - 1; i >= 0; i--)
            Exit(footerButtons[i], EntryEdge.Bottom, start + order++ * closingStagger);
        var orderedCards = new List<int>(modeCards.Length);
        for (int i = 0; i < modeCards.Length; i++) orderedCards.Add(i);
        orderedCards.Sort((a, b) => Variant(b).staggerOrder.CompareTo(Variant(a).staggerOrder));
        foreach (int i in orderedCards)
            Exit(modeCards[i], Variant(i).edge, start + order++ * closingStagger);
        Exit(settingsButton, EntryEdge.Left, start + order++ * closingStagger);
        Exit(logo, logoGroup, logoPosition, logoScale, EntryEdge.Top, start + order * closingStagger);
    }
    private void Exit(MainMenuButtonMotion item, EntryEdge edge, float delay) =>
        Exit(item.Rect, item.Group, item.RestPosition, item.RestScale, edge, delay);
    private void Exit(RectTransform rect, CanvasGroup group, Vector2 rest, Vector3 scale, EntryEdge edge, float delay)
    {
        Vector3 targetScale = Vector3.Scale(scale, new Vector3(closingScale, closingScale, 1f));
        transition.Insert(delay, rect.DOAnchorPos(OffscreenPosition(rect, rest, targetScale, edge), closingDuration).SetEase(closingEase));
        transition.Insert(delay, rect.DOScale(targetScale, closingDuration).SetEase(closingEase));
        transition.Insert(delay, group.DOFade(0f, closingDuration).SetEase(closingEase));
    }
    private void FinishClose(UnityAction afterClose)
    {
        transition.OnComplete(() =>
        {
            transition = null;
            try { afterClose?.Invoke(); }
            finally
            {
                if (this != null && isActiveAndEnabled) PlayOpening();
            }
        });
    }
}
