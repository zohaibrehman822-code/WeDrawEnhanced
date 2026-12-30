using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Owned opening/closing motion over the existing Settings artwork and original Close action.</summary>
[DisallowMultipleComponent]
public sealed class SettingsPanelAnimationController : MonoBehaviour
{
    [Serializable]
    public sealed class Part
    {
        public RectTransform rect;
        public CanvasGroup group;
        Vector2 position;
        Vector3 scale;
        float alpha;
        RectTransform parent;

        public void Cache()
        {
            position = rect.anchoredPosition; scale = rect.localScale;
            parent = (RectTransform)rect.parent;
            if (group != null) alpha = group.alpha;
        }

        public void Apply(float panelScale, float panelY, float ownScale = 1f, float ownY = 0f)
        {
            // A shared virtual pivot keeps the sky still and the original hierarchy/anchors intact.
            Vector2 anchor = new Vector2(Mathf.Lerp(rect.anchorMin.x, rect.anchorMax.x, rect.pivot.x),
                Mathf.Lerp(rect.anchorMin.y, rect.anchorMax.y, rect.pivot.y));
            Vector2 centre = parent.rect.min + Vector2.Scale(parent.rect.size, anchor) + position;
            rect.anchoredPosition = position + centre * (panelScale - 1f) + Vector2.up * (panelY + ownY * panelScale);
            rect.localScale = scale * (panelScale * ownScale);
        }

        public void Restore()
        {
            rect.anchoredPosition = position; rect.localScale = scale;
            if (group != null) group.alpha = alpha;
        }
    }

    [Header("Existing authored artwork")]
    [SerializeField] Part frame = new Part(), heading = new Part(), music = new Part(), sound = new Part(), close = new Part();
    [SerializeField] Part[] backfillParts;
    [SerializeField] CanvasGroup contentGroup, skyGroup, interactionGroup, dimmer, backfill;
    [SerializeField] Image underlay;
    [SerializeField] Button[] controls;
    [Tooltip("Original Close Button actions, in their original order; invoked after the exit.")]
    [SerializeField] Button.ButtonClickedEvent m_OnClick = new Button.ButtonClickedEvent();

    [Header("Soft opening")]
    [SerializeField, Min(.05f)] float panelDuration = .35f;
    [SerializeField, Range(.7f, 1f)] float startScale = .88f;
    [SerializeField, Min(0f)] float rise = 20f;
    [SerializeField, Range(0f, 1f)] float overshoot = .55f;
    [SerializeField, Min(.05f)] float backgroundDuration = .2f;
    [SerializeField, Min(0f)] float headingDelay = .08f;
    [SerializeField, Min(.05f)] float headingDuration = .2f;
    [SerializeField, Min(0f)] float rowDelay = .18f;
    [SerializeField, Min(0f)] float rowStagger = .05f;
    [SerializeField, Min(.05f)] float rowDuration = .22f;
    [SerializeField, Min(0f)] float rowRise = 10f;
    [SerializeField, Min(0f)] float closeDelay = .30f;
    [SerializeField, Min(.05f)] float closeDuration = .2f;

    [Header("Close press and soft exit")]
    [SerializeField, Range(.8f, 1f)] float pressScale = .92f;
    [SerializeField, Min(.02f)] float pressDuration = .06f;
    [SerializeField, Min(.02f)] float releaseDuration = .08f;
    [SerializeField, Min(.05f)] float exitDuration = .22f;
    [SerializeField, Range(.8f, 1f)] float exitScale = .94f;
    [SerializeField, Min(0f)] float exitDrop = 10f;

    Sequence transition;
    float panelFactor = 1f, panelY, headingFactor = 1f, closeFactor = 1f, musicY, soundY;
    float contentAlpha, skyAlpha, dimAlpha, backfillAlpha;
    Color underlayColour;
    ColorBlock[] controlColours;
    bool initialized, closing, restInteractable, restRaycasts;
    public bool IsReady { get; private set; }
    public bool IsClosing => closing;

    void Awake() => Initialize();
    void Initialize()
    {
        if (initialized) return;
        frame.Cache(); heading.Cache(); music.Cache(); sound.Cache(); close.Cache();
        foreach (var part in backfillParts) part.Cache();
        contentAlpha = contentGroup.alpha; skyAlpha = skyGroup.alpha; dimAlpha = dimmer.alpha;
        backfillAlpha = backfill.alpha;
        underlayColour = underlay.color;
        controlColours = new ColorBlock[controls.Length];
        for (int i = 0; i < controls.Length; i++) controlColours[i] = controls[i].colors;
        restInteractable = interactionGroup.interactable; restRaycasts = interactionGroup.blocksRaycasts;
        initialized = true;
    }

    void OnEnable()
    {
        if (!Application.isPlaying) return;
        Initialize(); PlayOpening();
    }

    void Apply()
    {
        frame.Apply(panelFactor, panelY); heading.Apply(panelFactor, panelY, headingFactor);
        music.Apply(panelFactor, panelY, 1f, musicY); sound.Apply(panelFactor, panelY, 1f, soundY);
        close.Apply(panelFactor, panelY, closeFactor);
        foreach (var part in backfillParts) part.Apply(panelFactor, panelY);
    }

    void Restore()
    {
        panelFactor = headingFactor = closeFactor = 1f; panelY = musicY = soundY = 0f;
        frame.Restore(); heading.Restore(); music.Restore(); sound.Restore(); close.Restore();
        foreach (var part in backfillParts) part.Restore();
        contentGroup.alpha = contentAlpha; skyGroup.alpha = skyAlpha; dimmer.alpha = dimAlpha;
        backfill.alpha = backfillAlpha;
        underlay.color = underlayColour;
        interactionGroup.interactable = restInteractable; interactionGroup.blocksRaycasts = restRaycasts;
        for (int i = 0; i < controls.Length; i++) controls[i].colors = controlColours[i];
    }

    void BlockInput()
    {
        // Keep the artwork's normal tint while the modal temporarily suppresses interaction.
        for (int i = 0; i < controls.Length; i++)
        {
            var colours = controlColours[i]; colours.disabledColor = colours.normalColor;
            controls[i].colors = colours;
        }
        interactionGroup.interactable = false; interactionGroup.blocksRaycasts = true;
    }

    void StopTransition() { transition?.Kill(false); transition = null; }

    public void PlayOpening()
    {
        if (!isActiveAndEnabled) return;
        Initialize(); StopTransition(); Restore(); closing = false; IsReady = false;
        BlockInput(); // The modal continues to catch taps while fading.
        panelFactor = startScale; panelY = -rise; headingFactor = 1.03f; closeFactor = 1f;
        musicY = soundY = -rowRise;
        contentGroup.alpha = skyGroup.alpha = music.group.alpha = sound.group.alpha = 0f;
        Color transparent = underlayColour; transparent.a = 0f; underlay.color = transparent; dimmer.alpha = 0f;
        backfill.alpha = 1f;
        Apply();
        transition = DOTween.Sequence().SetUpdate(true).SetTarget(this);
        transition.Insert(0f, underlay.DOFade(underlayColour.a, backgroundDuration));
        transition.Insert(0f, skyGroup.DOFade(skyAlpha, backgroundDuration));
        transition.Insert(0f, dimmer.DOFade(1f, .1f));
        transition.Insert(.1f, dimmer.DOFade(dimAlpha, .2f));
        transition.Insert(0f, contentGroup.DOFade(contentAlpha, Mathf.Min(panelDuration, backgroundDuration)));
        transition.Insert(0f, DOTween.To(() => panelFactor, v => panelFactor = v, 1f, panelDuration).SetEase(Ease.OutBack, overshoot));
        transition.Insert(0f, DOTween.To(() => panelY, v => panelY = v, 0f, panelDuration).SetEase(Ease.OutCubic));
        transition.Insert(headingDelay, DOTween.To(() => headingFactor, v => headingFactor = v, 1f, headingDuration).SetEase(Ease.OutCubic));
        transition.Insert(rowDelay, music.group.DOFade(1f, rowDuration));
        transition.Insert(rowDelay, DOTween.To(() => musicY, v => musicY = v, 0f, rowDuration).SetEase(Ease.OutCubic));
        transition.Insert(rowDelay + rowStagger, sound.group.DOFade(1f, rowDuration));
        transition.Insert(rowDelay + rowStagger, DOTween.To(() => soundY, v => soundY = v, 0f, rowDuration).SetEase(Ease.OutCubic));
        transition.Insert(closeDelay, DOTween.To(() => closeFactor, v => closeFactor = v, 1.04f, closeDuration * .4f).SetEase(Ease.OutQuad));
        transition.Insert(closeDelay + closeDuration * .4f, DOTween.To(() => closeFactor, v => closeFactor = v, 1f, closeDuration * .6f).SetEase(Ease.OutCubic));
        transition.OnUpdate(Apply).OnComplete(() =>
        {
            transition = null; Restore(); IsReady = true;
        });
    }

    public void Close()
    {
        if (!isActiveAndEnabled || closing) return;
        Initialize(); StopTransition(); closing = true; IsReady = false;
        backfill.alpha = 1f;
        BlockInput();
        float exitAt = pressDuration + releaseDuration;
        transition = DOTween.Sequence().SetUpdate(true).SetTarget(this);
        transition.Append(DOTween.To(() => closeFactor, v => closeFactor = v, pressScale, pressDuration).SetEase(Ease.OutQuad));
        transition.Append(DOTween.To(() => closeFactor, v => closeFactor = v, 1f, releaseDuration).SetEase(Ease.OutCubic));
        transition.InsertCallback(exitAt, () => dimmer.alpha = 1f);
        transition.Insert(exitAt, DOTween.To(() => panelFactor, v => panelFactor = v, exitScale, exitDuration).SetEase(Ease.InCubic));
        transition.Insert(exitAt, DOTween.To(() => panelY, v => panelY = v, -exitDrop, exitDuration).SetEase(Ease.InCubic));
        transition.Insert(exitAt, contentGroup.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
        transition.Insert(exitAt, skyGroup.DOFade(0f, exitDuration));
        transition.Insert(exitAt, underlay.DOFade(0f, exitDuration));
        transition.Insert(exitAt, dimmer.DOFade(0f, exitDuration));
        transition.OnUpdate(Apply).OnComplete(() =>
        {
            transition = null;
            try { m_OnClick.Invoke(); }
            finally { if (this != null && gameObject.activeSelf) gameObject.SetActive(false); }
        });
    }

    void OnDisable()
    {
        IsReady = closing = false; StopTransition();
        if (initialized) Restore();
    }

    void OnDestroy() => StopTransition();
}
