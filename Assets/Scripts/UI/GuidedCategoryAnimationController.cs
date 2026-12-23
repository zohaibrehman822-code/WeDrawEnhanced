using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Soft category presentation; original navigation runs only after the panel closes.</summary>
[DisallowMultipleComponent]
public sealed class GuidedCategoryAnimationController : MonoBehaviour
{
    [Header("Existing scene objects")]
    [SerializeField] private RectTransform content;
    [SerializeField] private CanvasGroup contentGroup;
    [SerializeField] private CanvasGroup interactionGroup;
    [SerializeField] private RectTransform heading;
    [SerializeField] private GuidedCategoryButtonMotion[] categoryCards;
    [SerializeField] private GuidedCategoryButtonMotion closeButton;
    [SerializeField] private PictureTileShine[] cardShines;
    [SerializeField] private CanvasGroup[] headingAccents;

    [Header("Panel pop and rise — reference pixels / seconds")]
    [SerializeField, Min(0.05f)] private float panelDuration = 0.35f;
    [SerializeField, Range(0.5f, 1f)] private float panelStartScale = 0.92f;
    [SerializeField, Min(0f)] private float panelRise = 25f;
    [SerializeField, Range(0f, 2f)] private float panelOvershoot = 0.65f;
    [Header("Heading settle")]
    [SerializeField, Min(0f)] private float headingDelay = 0.08f;
    [SerializeField, Min(0.05f)] private float headingDuration = 0.25f;
    [SerializeField, Min(0f)] private float headingDrop = 10f;
    [Header("Alphabets then Numbers")]
    [SerializeField, Min(0f)] private float cardDelay = 0.18f;
    [SerializeField, Min(0.05f)] private float cardDuration = 0.3f;
    [SerializeField, Min(0f)] private float cardStagger = 0.08f;
    [SerializeField, Range(0.5f, 1f)] private float cardStartScale = 0.9f;
    [SerializeField, Min(0f)] private float cardRise = 14f;
    [Header("Close reveal")]
    [SerializeField, Min(0f)] private float closeDelay = 0.35f;
    [SerializeField, Min(0.05f)] private float closeDuration = 0.25f;
    [SerializeField, Range(0.5f, 1f)] private float closeStartScale = 0.7f;
    [SerializeField] private float closeStartAngle = -15f;
    [SerializeField, Range(0f, 2f)] private float closeOvershoot = 0.7f;
    [Header("Tap and close")]
    [SerializeField, Range(0.8f, 1f)] private float cardPressScale = 0.96f;
    [SerializeField, Range(1f, 1.1f)] private float cardReleaseScale = 1.02f;
    [SerializeField, Min(0.03f)] private float pressDuration = 0.08f;
    [SerializeField, Min(0.05f)] private float releaseDuration = 0.14f;
    [SerializeField, Min(0.05f)] private float exitDuration = 0.22f;
    [SerializeField, Range(0.5f, 1f)] private float exitScale = 0.95f;
    [SerializeField, Min(0f)] private float exitDrop = 15f;
    [Header("Sequential card shine — cards remain still")]
    [SerializeField] private bool shineEnabled = true;
    [SerializeField, Min(0.1f)] private float shineDuration = 0.6f;
    [SerializeField, Min(0.1f)] private float shineMinInterval = 6f;
    [SerializeField, Min(0.1f)] private float shineMaxInterval = 8f;
    [SerializeField, Range(0f, 0.3f)] private float shineOpacity = 0.12f;
    [Header("Heading accent twinkle — masked highlights only")]
    [SerializeField] private bool accentsEnabled = true;
    [SerializeField, Min(0.1f)] private float accentMinInterval = 4.5f;
    [SerializeField, Min(0.1f)] private float accentMaxInterval = 7.5f;
    [SerializeField, Min(0.05f)] private float accentRiseDuration = 0.3f;
    [SerializeField, Min(0.05f)] private float accentFallDuration = 0.45f;
    [SerializeField, Range(0f, 0.3f)] private float accentOpacity = 0.14f;

    private Sequence transition;
    private Tween shineTween, accentTween;
    private Vector2 contentPosition, headingPosition;
    private Vector3 contentScale;
    private bool initialized;
    private int nextShine, nextAccent;
    private readonly HashSet<GuidedCategoryButtonMotion> pressed = new HashSet<GuidedCategoryButtonMotion>();
    public bool IsReady { get; private set; }

    private void Awake() => Initialize();
    private void Initialize()
    {
        if (initialized) return;
        contentPosition = content.anchoredPosition; contentScale = content.localScale;
        headingPosition = heading.anchoredPosition;
        foreach (var card in categoryCards) card.CachePose();
        closeButton.CachePose(); initialized = true;
    }
    private void OnEnable() { Initialize(); PlayOpening(); }
    private void OnDisable()
    {
        IsReady = false; StopMotion();
        if (initialized) RestorePose();
        if (interactionGroup != null) interactionGroup.blocksRaycasts = false;
    }
    private void OnDestroy() => StopMotion();
    private void StopAmbient()
    {
        shineTween?.Kill(); shineTween = null; accentTween?.Kill(); accentTween = null;
        if (cardShines != null) foreach (var shine in cardShines) if (shine != null) shine.Hide();
        if (headingAccents != null) foreach (var accent in headingAccents) if (accent != null) accent.alpha = 0f;
    }
    private void StopMotion()
    {
        transition?.Kill(); transition = null; StopAmbient(); pressed.Clear();
        if (categoryCards != null) foreach (var card in categoryCards) if (card != null) card.StopFeedback();
        if (closeButton != null) closeButton.StopFeedback();
    }
    private void RestorePose()
    {
        content.anchoredPosition = contentPosition; content.localScale = contentScale; contentGroup.alpha = 1f;
        heading.anchoredPosition = headingPosition;
        foreach (var card in categoryCards) card.RestorePose();
        closeButton.RestorePose(); interactionGroup.alpha = 1f; interactionGroup.interactable = true;
    }
    private float Pixels(RectTransform rect, float value) => value * content.lossyScale.y / rect.parent.lossyScale.y;

    public void PlayOpening()
    {
        if (!isActiveAndEnabled) return;
        Initialize(); IsReady = false; StopMotion(); RestorePose(); interactionGroup.blocksRaycasts = false;
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        // Root content is authored in reference-design pixels, independent of the Canvas scaler.
        content.anchoredPosition = contentPosition + Vector2.down * panelRise;
        content.localScale = contentScale * panelStartScale; contentGroup.alpha = 0f;
        transition.Insert(0f, content.DOAnchorPos(contentPosition, panelDuration).SetEase(Ease.OutBack, panelOvershoot));
        transition.Insert(0f, content.DOScale(contentScale, panelDuration).SetEase(Ease.OutBack, panelOvershoot));
        transition.Insert(0f, contentGroup.DOFade(1f, panelDuration).SetEase(Ease.OutCubic));
        heading.anchoredPosition = headingPosition + Vector2.up * Pixels(heading, headingDrop);
        transition.Insert(headingDelay, heading.DOAnchorPos(headingPosition, headingDuration).SetEase(Ease.OutCubic));
        for (int i = 0; i < categoryCards.Length; i++)
        {
            var card = categoryCards[i]; float delay = cardDelay + i * cardStagger;
            card.Rect.anchoredPosition = card.RestPosition + Vector2.down * Pixels(card.Rect, cardRise);
            card.Rect.localScale = card.RestScale * cardStartScale; card.Group.alpha = 0f;
            transition.Insert(delay, card.Rect.DOAnchorPos(card.RestPosition, cardDuration).SetEase(Ease.OutCubic));
            transition.Insert(delay, card.Rect.DOScale(card.RestScale, cardDuration).SetEase(Ease.OutCubic));
            transition.Insert(delay, card.Group.DOFade(1f, cardDuration).SetEase(Ease.OutCubic));
        }
        closeButton.Rect.localScale = closeButton.RestScale * closeStartScale; closeButton.Group.alpha = 0f;
        closeButton.Rect.localRotation = closeButton.RestRotation * Quaternion.Euler(0f, 0f, closeStartAngle);
        transition.Insert(closeDelay, closeButton.Rect.DOScale(closeButton.RestScale, closeDuration).SetEase(Ease.OutBack, closeOvershoot));
        transition.Insert(closeDelay, closeButton.Rect.DOLocalRotateQuaternion(closeButton.RestRotation, closeDuration).SetEase(Ease.OutCubic));
        transition.Insert(closeDelay, closeButton.Group.DOFade(1f, closeDuration).SetEase(Ease.OutCubic));
        transition.OnComplete(() => { transition = null; IsReady = true; interactionGroup.blocksRaycasts = true; StartAmbient(); });
    }
    private void StartAmbient() { ScheduleShine(); ScheduleAccent(); }
    private void ScheduleShine(bool afterSweep = false)
    {
        if (!shineEnabled || !IsReady || pressed.Count > 0 || cardShines == null || cardShines.Length == 0) return;
        float delay = Random.Range(shineMinInterval, Mathf.Max(shineMinInterval, shineMaxInterval));
        if (afterSweep) delay = Mathf.Max(0f, delay - shineDuration);
        shineTween = DOVirtual.DelayedCall(delay, () =>
        {
            if (!IsReady || pressed.Count > 0 || !isActiveAndEnabled) return;
            var shine = cardShines[nextShine++ % cardShines.Length];
            if (shine == null) { ScheduleShine(); return; }
            var tint = shine.color; tint.a = shineOpacity; shine.color = tint; shine.Progress = 0f;
            shineTween = DOTween.To(() => shine.Progress, x => shine.Progress = x, 1f, shineDuration)
                .SetEase(Ease.Linear).SetUpdate(true).SetId(this)
                .OnComplete(() => { shine.Hide(); ScheduleShine(true); });
        }, true).SetId(this);
    }
    private void ScheduleAccent()
    {
        if (!accentsEnabled || !IsReady || pressed.Count > 0 || headingAccents == null || headingAccents.Length == 0) return;
        accentTween = DOVirtual.DelayedCall(Random.Range(accentMinInterval, Mathf.Max(accentMinInterval, accentMaxInterval)), () =>
        {
            if (!IsReady || pressed.Count > 0 || !isActiveAndEnabled) return;
            var accent = headingAccents[nextAccent++ % headingAccents.Length];
            if (accent == null) { ScheduleAccent(); return; }
            accentTween = DOTween.Sequence().SetUpdate(true).SetId(this)
                .Append(accent.DOFade(accentOpacity, accentRiseDuration).SetEase(Ease.InOutSine))
                .Append(accent.DOFade(0f, accentFallDuration).SetEase(Ease.InOutSine)).OnComplete(ScheduleAccent);
        }, true).SetId(this);
    }
    public void PauseIdle(GuidedCategoryButtonMotion card)
    {
        if (IsReady && pressed.Add(card)) StopAmbient();
    }
    public void ResumeIdle(GuidedCategoryButtonMotion card)
    {
        if (pressed.Remove(card) && pressed.Count == 0 && IsReady && isActiveAndEnabled) StartAmbient();
    }
    public Tween Press(GuidedCategoryButtonMotion card) => card.Rect.DOScale(card.RestScale * cardPressScale, pressDuration)
        .SetEase(Ease.OutCubic).SetUpdate(true).SetId(card);
    public Tween Release(GuidedCategoryButtonMotion card) => card.Rect.DOScale(card.RestScale, releaseDuration)
        .SetEase(Ease.OutBack, 0.6f).SetUpdate(true).SetId(card);

    public void Activate(GuidedCategoryButtonMotion selected, UnityAction afterClose)
    {
        if (!IsReady || !isActiveAndEnabled) return;
        BeginClose(); bool isClose = selected == closeButton;
        float down = isClose ? 0.06f : pressDuration, up = isClose ? 0.1f : releaseDuration;
        transition.Append(selected.Rect.DOScale(selected.RestScale * cardPressScale, down).SetEase(Ease.OutCubic));
        transition.Append(selected.Rect.DOScale(selected.RestScale * (isClose ? 1f : cardReleaseScale), up).SetEase(Ease.OutCubic));
        AppendExit(down + up); Finish(afterClose);
    }
    public void Close(UnityAction afterClose)
    {
        if (!IsReady || !isActiveAndEnabled) return;
        BeginClose(); AppendExit(0f); Finish(afterClose);
    }
    private void BeginClose()
    {
        IsReady = false; StopMotion(); interactionGroup.blocksRaycasts = false;
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
    }
    private void AppendExit(float delay)
    {
        transition.Insert(delay, content.DOScale(contentScale * exitScale, exitDuration).SetEase(Ease.InCubic));
        transition.Insert(delay, content.DOAnchorPos(contentPosition + Vector2.down * exitDrop, exitDuration).SetEase(Ease.InCubic));
        transition.Insert(delay, contentGroup.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
    }
    private void Finish(UnityAction afterClose)
    {
        transition.OnComplete(() =>
        {
            transition = null;
            try { afterClose?.Invoke(); }
            finally { if (this != null && isActiveAndEnabled) PlayOpening(); }
        });
    }
}
