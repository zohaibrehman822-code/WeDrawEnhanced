using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Owns only the main menu's foreground motion; the shared backdrop stays still.</summary>
[DisallowMultipleComponent]
public sealed class MainMenuMotion : MonoBehaviour
{
    [Serializable]
    private sealed class EntranceSettings
    {
        [Min(0f)] public float delay;
        [Min(0.05f)] public float duration;
        [Tooltip("Seconds between neighbouring buttons.")]
        [Min(0f)] public float stagger;
        [Range(0.1f, 1f)] public float startScale;
        [Tooltip("Design pixels: positive starts above, negative below.")]
        public float slidePixels;
        public Ease ease;
        [Range(0f, 5f)] public float overshoot;
        [Tooltip("Squash/stretch strength; zero gives a normal scale pop.")]
        [Range(0f, 0.15f)] public float jelly;

        public EntranceSettings(float delay, float duration, float stagger, float scale,
            float slide, Ease ease, float overshoot, float jelly = 0f)
        {
            this.delay = delay;
            this.duration = duration;
            this.stagger = stagger;
            startScale = scale;
            slidePixels = slide;
            this.ease = ease;
            this.overshoot = overshoot;
            this.jelly = jelly;
        }
    }

    [Serializable]
    private sealed class IdleSettings
    {
        public bool enabled = true;
        [Min(0f)] public float logoFloatPixels = 7f;
        [Min(0.1f)] public float logoHalfCycle = 2f;
        [Min(0f)] public float cardFloatPixels = 5f;
        [Min(0.1f)] public float cardHalfCycle = 2.2f;
        [Range(0f, 0.05f)] public float cardBreathing = 0.012f;
        [Range(0f, 0.05f)] public float footerBreathing = 0.02f;
        [Min(0.1f)] public float footerHalfCycle = 1.8f;
        [Min(0f)] public float phaseStagger = 0.17f;
    }

    [Header("Scene References")]
    [SerializeField] private RectTransform referenceContent;
    [SerializeField] private CanvasGroup interactionGroup;
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private MainMenuButtonMotion settingsButton;
    [SerializeField] private MainMenuButtonMotion[] modeCards;
    [SerializeField] private MainMenuButtonMotion[] footerButtons;
    [Header("Opening — expand each group to adjust seconds / bounce")]
    [SerializeField] private EntranceSettings logoEntrance = new EntranceSettings(0f, 0.45f, 0f, 0.94f, 32f, Ease.OutBack, 1.5f);
    [SerializeField] private EntranceSettings cardEntrance = new EntranceSettings(0f, 0.4f, 0.08f, 0.85f, 0f, Ease.OutBack, 2.4f, 0.09f);
    [SerializeField] private EntranceSettings settingsEntrance = new EntranceSettings(0.05f, 0.3f, 0f, 0.82f, 0f, Ease.OutBack, 1.7f);
    [SerializeField] private EntranceSettings footerEntrance = new EntranceSettings(0.24f, 0.35f, 0.04f, 0.96f, -26f, Ease.OutCubic, 1.7f);
    [Header("Closing — reverse card ripple")]
    [SerializeField, Min(0.1f)] private float closingDuration = 0.24f;
    [SerializeField, Min(0f)] private float closingCardStagger = 0.02f;
    [SerializeField] private float closingSlidePixels = -24f;
    [SerializeField, Range(0.5f, 1f)] private float closingScale = 0.96f;
    [SerializeField] private Ease closingEase = Ease.InCubic;
    [Header("Button Press")]
    [SerializeField, Range(0.5f, 1f)] private float pressScale = 0.94f;
    [SerializeField, Min(0.05f)] private float pressDuration = 0.18f;
    [Header("Idle — gentle motion after opening")]
    [SerializeField] private IdleSettings idleMotion = new IdleSettings();

    private Sequence transition;
    private readonly List<Tween> idleTweens = new List<Tween>();
    private Vector2 logoPosition;
    private Vector3 logoScale;
    private bool initialized;
    private bool hasOpened;
    private bool openingFade;
    public bool IsReady { get; private set; }
    public float PressScale => pressScale;
    public float PressDuration => Mathf.Max(0.05f, pressDuration);

    private void Awake() => Initialize();

    private void Initialize()
    {
        if (initialized) return;
        logoPosition = logo.anchoredPosition;
        logoScale = logo.localScale;
        settingsButton.CachePose();
        foreach (var item in modeCards) item.CachePose();
        foreach (var item in footerButtons) item.CachePose();
        initialized = true;
    }

    private void OnEnable()
    {
        Initialize();
        // Back replays the jelly motion while keeping every element fully opaque.
        PlayOpening(!hasOpened);
    }

    private void OnDisable()
    {
        IsReady = false;
        StopMotion();
        if (initialized) RestorePose();
    }

    private void StopMotion()
    {
        transition?.Kill();
        transition = null;
        foreach (var tween in idleTweens) tween.Kill();
        idleTweens.Clear();
        settingsButton.StopFeedback();
        foreach (var item in modeCards) item.StopFeedback();
        foreach (var item in footerButtons) item.StopFeedback();
    }

    private void RestorePose()
    {
        logo.anchoredPosition = logoPosition;
        logo.localScale = logoScale;
        logoGroup.alpha = 1f;
        settingsButton.RestorePose();
        foreach (var item in modeCards) item.RestorePose();
        foreach (var item in footerButtons) item.RestorePose();
        interactionGroup.alpha = 1f;
        interactionGroup.interactable = true;
        interactionGroup.blocksRaycasts = true;
    }

    private void PlayOpening(bool fade)
    {
        StopMotion();
        RestorePose();
        IsReady = false;
        // Disabling interactability also applies every Button's grey/half-alpha
        // disabled tint. Gate pointer input without changing its visual state.
        interactionGroup.interactable = true;
        interactionGroup.blocksRaycasts = false;
        openingFade = fade;
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);

        Enter(logo, logoGroup, logoPosition, logoScale, logoEntrance, 0);
        Enter(settingsButton, settingsEntrance, 0);
        for (int i = 0; i < modeCards.Length; i++)
            Enter(modeCards[i], cardEntrance, i);
        for (int i = 0; i < footerButtons.Length; i++)
            Enter(footerButtons[i], footerEntrance, i);

        transition.OnComplete(() =>
        {
            transition = null;
            hasOpened = true;
            IsReady = true;
            interactionGroup.blocksRaycasts = true;
            StartIdle();
        });
    }

    private void Enter(MainMenuButtonMotion item, EntranceSettings settings, int index)
    {
        Enter(item.Rect, item.Group, item.RestPosition, item.RestScale,
            settings, index);
    }

    private void Enter(RectTransform rect, CanvasGroup group, Vector2 position,
        Vector3 scale, EntranceSettings settings, int index)
    {
        // Footer buttons retain their original smaller coordinate frame.
        float localOffset = LocalPixels(rect, settings.slidePixels);
        rect.anchoredPosition = position + Vector2.up * localOffset;
        rect.localScale = Vector3.Scale(scale, new Vector3(settings.startScale, settings.startScale, 1f));
        group.alpha = openingFade ? 0f : 1f;
        float delay = settings.delay + index * settings.stagger;
        float duration = Mathf.Max(0.05f, settings.duration);
        transition.Insert(delay, rect.DOAnchorPos(position, duration).SetEase(settings.ease, settings.overshoot));
        // A single scale writer combines OutBack with a damped squash/stretch wobble.
        // Separate scale tweens on the same transform would fight one another.
        transition.Insert(delay, DOTween.To(() => 0f, progress =>
        {
            float size = DOVirtual.EasedValue(settings.startScale, 1f, progress, settings.ease, settings.overshoot);
            float wobble = Mathf.Sin(progress * Mathf.PI * 3f) * Mathf.Sin(progress * Mathf.PI)
                * (1f - progress) * settings.jelly;
            rect.localScale = Vector3.Scale(scale, new Vector3(size + wobble, size - wobble, 1f));
        }, 1f, duration).SetEase(Ease.Linear));
        if (openingFade)
            transition.Insert(delay, group.DOFade(1f, duration * 0.55f).SetEase(Ease.OutQuad));
    }

    private float LocalPixels(RectTransform rect, float pixels)
    {
        return pixels * referenceContent.lossyScale.y / rect.parent.lossyScale.y;
    }

    private void StartIdle()
    {
        if (!idleMotion.enabled) return;
        idleTweens.Add(logo.DOAnchorPosY(logoPosition.y + idleMotion.logoFloatPixels, idleMotion.logoHalfCycle)
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetId(this));
        for (int i = 0; i < modeCards.Length; i++)
        {
            var item = modeCards[i];
            idleTweens.Add(item.Rect.DOAnchorPosY(item.RestPosition.y + LocalPixels(item.Rect, idleMotion.cardFloatPixels), idleMotion.cardHalfCycle)
                .SetDelay(i * idleMotion.phaseStagger).SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetId(this));
            item.StartIdleScale(idleMotion.cardBreathing, idleMotion.cardHalfCycle, i * idleMotion.phaseStagger);
        }
        for (int i = 0; i < footerButtons.Length; i++)
            footerButtons[i].StartIdleScale(idleMotion.footerBreathing, idleMotion.footerHalfCycle, i * idleMotion.phaseStagger);
    }

    /// <summary>Runs the existing destination callbacks only after the foreground has exited.</summary>
    public void Close(UnityAction afterClose)
    {
        if (!IsReady || !isActiveAndEnabled) return;
        IsReady = false;
        StopMotion();
        interactionGroup.interactable = true;
        interactionGroup.blocksRaycasts = false;
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        Exit(logo, logoGroup, logoPosition, logoScale);
        Exit(settingsButton.Rect, settingsButton.Group, settingsButton.RestPosition, settingsButton.RestScale);
        for (int i = 0; i < modeCards.Length; i++)
        {
            var item = modeCards[i];
            Exit(item.Rect, item.Group, item.RestPosition, item.RestScale,
                (modeCards.Length - 1 - i) * closingCardStagger);
        }
        foreach (var item in footerButtons) Exit(item.Rect, item.Group, item.RestPosition, item.RestScale);
        transition.OnComplete(() =>
        {
            transition = null;
            afterClose?.Invoke();
            // An empty/reconfigured action must never leave an invisible, locked menu.
            if (this != null && isActiveAndEnabled) PlayOpening(!hasOpened);
        });
    }

    private void Exit(RectTransform rect, CanvasGroup group, Vector2 position, Vector3 scale, float delay = 0f)
    {
        float offset = LocalPixels(rect, closingSlidePixels);
        transition.Insert(delay, rect.DOAnchorPos(position + Vector2.up * offset, closingDuration).SetEase(closingEase));
        transition.Insert(delay, rect.DOScale(scale * closingScale, closingDuration).SetEase(closingEase));
        transition.Insert(delay, group.DOFade(0f, closingDuration).SetEase(Ease.InQuad));
    }
}
