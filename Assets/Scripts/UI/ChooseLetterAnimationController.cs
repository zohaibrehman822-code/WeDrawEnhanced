using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Reusable selector motion. Idle tweens and mesh buffers are reused, not rebuilt each cycle.</summary>
[DisallowMultipleComponent]
public sealed class ChooseLetterAnimationController : MonoBehaviour
{
    [Header("Authored scene references — letters in reading order")]
    [SerializeField] private RectTransform referenceContent;
    [SerializeField] private CanvasGroup interactionGroup;
    [SerializeField] private RectTransform header;
    [SerializeField] private CanvasGroup headerGroup;
    [SerializeField] private RectTransform letterGrid;
    [SerializeField] private CanvasGroup gridGroup;
    [SerializeField] private CanvasGroup instructionGroup;
    [SerializeField] private ChooseLetterButtonMotion backButton;
    [SerializeField] private ChooseLetterButtonMotion[] letters;
    [Header("Animation switches — applied on opening / selection")]
    [SerializeField] private bool animationsEnabled = true;
    [SerializeField] private bool entranceEnabled = true;
    [SerializeField] private bool idleJellyEnabled = true;
    [SerializeField] private bool shimmerEnabled = true;
    [SerializeField] private bool selectionEnabled = true;
    [SerializeField] private bool exitEnabled = true;
    [Header("Entrance — seconds / scale")]
    [SerializeField, Min(0.05f)] private float backEntranceDuration = 0.36f;
    [SerializeField, Min(0.05f)] private float headerEntranceDuration = 0.52f;
    [SerializeField, Range(0f, 3f)] private float headerBounce = 0.9f;
    [SerializeField, Min(0.05f)] private float gridEntranceDuration = 0.38f;
    [SerializeField, Range(0.5f, 1f)] private float gridStartScale = 0.96f;
    [SerializeField, Min(0f)] private float letterEntranceDelay = 0.18f;
    [SerializeField, Min(0.05f)] private float letterEntranceDuration = 0.28f;
    [SerializeField, Min(0f)] private float letterStagger = 0.025f;
    [SerializeField, Range(0.1f, 1f)] private float letterStartScale = 0.45f;
    [SerializeField, Range(0f, 3f)] private float letterBounce = 1.2f;
    [SerializeField, Min(0f)] private float instructionDelay = 0.05f;
    [SerializeField, Min(0.05f)] private float instructionFadeDuration = 0.22f;
    [SerializeField, Min(0f)] private float offscreenPadding = 24f;
    [Header("Random jelly — one letter, no continuous breathing")]
    [SerializeField, Range(0f, 0.12f)] private float jellyIntensity = 0.035f;
    [SerializeField, Min(0.1f)] private float jellyDuration = 0.55f;
    [SerializeField, Min(0.1f)] private float idleMinInterval = 4f;
    [SerializeField, Min(0.1f)] private float idleMaxInterval = 7f;
    [Header("Sequential gloss — shares the idle gate with jelly")]
    [SerializeField, Min(0f)] private float shimmerFirstDelay = 2.5f;
    [SerializeField, Min(0.1f)] private float shimmerDuration = 0.55f;
    [SerializeField, Min(0f)] private float shimmerDelay = 0.9f;
    [SerializeField, Range(0f, 0.3f)] private float shimmerOpacity = 0.14f;
    [Header("Selection — squash, pop and glow")]
    [SerializeField, Range(0.8f, 1f)] private float pressScale = 0.96f;
    [SerializeField, Range(0f, 0.12f)] private float pressSquash = 0.045f;
    [SerializeField, Min(0.03f)] private float pressDuration = 0.07f;
    [SerializeField, Min(0.05f)] private float selectionDuration = 0.18f;
    [SerializeField, Range(1f, 1.15f)] private float selectionScale = 1.06f;
    [SerializeField, Range(0f, 3f)] private float selectionBounce = 1.25f;
    [SerializeField, Min(0f)] private float selectionHold = 0.05f;
    [SerializeField, Range(0f, 1f)] private float selectionGlow = 0.65f;
    [Header("Exit — reverse tile ripple")]
    [SerializeField, Min(0.05f)] private float exitDuration = 0.2f;
    [SerializeField, Min(0f)] private float exitStagger = 0.006f;
    [SerializeField, Range(0.1f, 1f)] private float exitTileScale = 0.68f;
    [SerializeField, Min(0.05f)] private float shellExitDuration = 0.3f;
    [Header("Selection sound — existing clip, current volume control")]
    [SerializeField] private bool soundEnabled = true;
    [SerializeField] private AudioSource selectionAudio;
    [SerializeField] private AudioClip selectionSound;
    [SerializeField] private Slider masterVolume;
    [SerializeField, Range(0f, 1f)] private float selectionVolume = 0.18f;

    private Sequence transition;
    private Tweener jellyTween, shimmerTween;
    private int jellyIndex = -1, shimmerIndex = -1, nextShimmer, lastJelly = -1;
    private float nextJellyTime, nextShimmerTime, cachedJellyDuration, cachedShimmerDuration;
    private RectTransform viewport;
    private Vector2 headerPosition, gridPosition;
    private Vector3 headerScale, gridScale;
    private bool initialized;
    private readonly Vector3[] corners = new Vector3[4];
    private readonly Vector3[] viewportCorners = new Vector3[4];
    private readonly HashSet<ChooseLetterButtonMotion> held = new HashSet<ChooseLetterButtonMotion>();
    public bool IsReady { get; private set; }
    private void Awake() => Initialize();
    private void Initialize()
    {
        if (initialized) return;
        viewport = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        headerPosition = header.anchoredPosition; headerScale = header.localScale;
        gridPosition = letterGrid.anchoredPosition; gridScale = letterGrid.localScale;
        backButton.CachePose(); foreach (var letter in letters) letter.CachePose(); initialized = true;
    }
    private void OnEnable() { Initialize(); PlayOpening(); }
    private void OnDisable()
    {
        IsReady = false; StopMotion(); if (initialized) RestorePose();
        if (interactionGroup != null) interactionGroup.blocksRaycasts = gameObject.activeInHierarchy;
    }
    private void OnDestroy() => StopMotion();
    private void StopIdleVisuals()
    {
        jellyTween?.Pause(); shimmerTween?.Pause();
        if (jellyIndex >= 0 && letters[jellyIndex] != null) letters[jellyIndex].Rect.localScale = letters[jellyIndex].RestScale;
        if (shimmerIndex >= 0 && letters[shimmerIndex] != null && letters[shimmerIndex].Shine != null) letters[shimmerIndex].Shine.Hide();
        jellyIndex = shimmerIndex = -1;
    }
    private void StopMotion()
    {
        transition?.Kill(); transition = null; StopIdleVisuals();
        jellyTween?.Kill(); jellyTween = null; shimmerTween?.Kill(); shimmerTween = null; held.Clear();
        if (backButton != null) backButton.StopFeedback();
        if (letters != null) foreach (var letter in letters) if (letter != null) letter.StopFeedback();
    }
    private void RestorePose()
    {
        header.anchoredPosition = headerPosition; header.localScale = headerScale; headerGroup.alpha = 1f;
        letterGrid.anchoredPosition = gridPosition; letterGrid.localScale = gridScale; gridGroup.alpha = 1f;
        instructionGroup.alpha = 1f; backButton.RestorePose(); foreach (var letter in letters) letter.RestorePose();
        interactionGroup.alpha = 1f; interactionGroup.interactable = true;
    }
    public void PlayOpening()
    {
        if (!isActiveAndEnabled) return;
        Initialize(); IsReady = false; StopMotion(); RestorePose(); interactionGroup.blocksRaycasts = false;
        if (!animationsEnabled || !entranceEnabled) { Ready(); return; }
        Canvas.ForceUpdateCanvases();
        transition = DOTween.Sequence().SetUpdate(true).SetId(this);
        backButton.Rect.anchoredPosition = Outside(backButton.Rect, backButton.RestPosition, true);
        transition.Insert(0f, backButton.Rect.DOAnchorPos(backButton.RestPosition, backEntranceDuration).SetEase(Ease.OutCubic));
        header.anchoredPosition = Outside(header, headerPosition, false); header.localScale = headerScale * 0.95f;
        transition.Insert(0f, header.DOAnchorPos(headerPosition, headerEntranceDuration).SetEase(Ease.OutBack, headerBounce));
        transition.Insert(0f, header.DOScale(headerScale, headerEntranceDuration).SetEase(Ease.OutBack, headerBounce));
        letterGrid.localScale = gridScale * gridStartScale; gridGroup.alpha = 0f;
        transition.Insert(0.08f, letterGrid.DOScale(gridScale, gridEntranceDuration).SetEase(Ease.OutCubic));
        transition.Insert(0.08f, gridGroup.DOFade(1f, gridEntranceDuration).SetEase(Ease.OutCubic));
        for (int i = 0; i < letters.Length; i++)
        {
            var letter = letters[i]; float at = letterEntranceDelay + i * letterStagger;
            letter.Rect.localScale = letter.RestScale * letterStartScale; letter.Group.alpha = 0f;
            transition.Insert(at, letter.Rect.DOScale(letter.RestScale, letterEntranceDuration).SetEase(Ease.OutBack, letterBounce));
            transition.Insert(at, letter.Group.DOFade(1f, letterEntranceDuration * 0.6f).SetEase(Ease.OutCubic));
        }
        instructionGroup.alpha = 0f;
        float end = Mathf.Max(0.08f + gridEntranceDuration, Mathf.Max(headerEntranceDuration,
            Mathf.Max(backEntranceDuration, letterEntranceDelay + Mathf.Max(0, letters.Length - 1) * letterStagger + letterEntranceDuration)));
        transition.Insert(end + instructionDelay, instructionGroup.DOFade(1f, instructionFadeDuration).SetEase(Ease.OutCubic));
        transition.OnComplete(() => { transition = null; Ready(); });
    }
    private void Ready()
    {
        IsReady = true; interactionGroup.blocksRaycasts = true;
        if (!animationsEnabled) return;
        cachedJellyDuration = Mathf.Max(0.1f, jellyDuration); cachedShimmerDuration = Mathf.Max(0.1f, shimmerDuration);
        if (idleJellyEnabled) jellyTween = DOTween.To(Zero, UpdateJelly, 1f, cachedJellyDuration)
            .SetEase(Ease.Linear).SetUpdate(true).SetId(this).SetAutoKill(false).OnComplete(EndJelly).Pause();
        if (shimmerEnabled) shimmerTween = DOTween.To(Zero, UpdateShimmer, 1f, cachedShimmerDuration)
            .SetEase(Ease.Linear).SetUpdate(true).SetId(this).SetAutoKill(false).OnComplete(EndShimmer).Pause();
        nextJellyTime = Time.unscaledTime + IdleInterval(); nextShimmerTime = Time.unscaledTime + shimmerFirstDelay;
    }
    private static float Zero() => 0f;
    private float IdleInterval() => Random.Range(idleMinInterval, Mathf.Max(idleMinInterval, idleMaxInterval));
    private void Update()
    {
        if (!IsReady || held.Count > 0 || !animationsEnabled || letters.Length == 0 || jellyIndex >= 0 || shimmerIndex >= 0) return;
        float now = Time.unscaledTime;
        if (idleJellyEnabled && jellyTween != null && now >= nextJellyTime)
        {
            jellyIndex = Random.Range(0, letters.Length);
            if (letters.Length > 1 && jellyIndex == lastJelly) jellyIndex = (jellyIndex + 1) % letters.Length;
            lastJelly = jellyIndex; jellyTween.timeScale = cachedJellyDuration / Mathf.Max(0.1f, jellyDuration); jellyTween.Restart();
        }
        else if (shimmerEnabled && shimmerTween != null && now >= nextShimmerTime)
        {
            shimmerIndex = nextShimmer++ % letters.Length;
            var shine = letters[shimmerIndex].Shine;
            if (shine == null) { shimmerIndex = -1; nextShimmerTime = now + shimmerDelay; return; }
            Color tint = shine.color; tint.a = shimmerOpacity; shine.color = tint; shine.Progress = 0f;
            shimmerTween.timeScale = cachedShimmerDuration / Mathf.Max(0.1f, shimmerDuration); shimmerTween.Restart();
        }
    }
    private void UpdateJelly(float progress)
    {
        if (jellyIndex < 0) return;
        float wobble = Mathf.Sin(progress * Mathf.PI * 4f) * Mathf.Sin(progress * Mathf.PI) * jellyIntensity;
        var letter = letters[jellyIndex]; letter.Rect.localScale = Vector3.Scale(letter.RestScale, new Vector3(1f + wobble, 1f - wobble, 1f));
    }
    private void EndJelly()
    {
        if (jellyIndex >= 0) letters[jellyIndex].Rect.localScale = letters[jellyIndex].RestScale;
        jellyIndex = -1; nextJellyTime = Time.unscaledTime + IdleInterval();
    }
    private void UpdateShimmer(float progress) { if (shimmerIndex >= 0) letters[shimmerIndex].Shine.Progress = progress; }
    private void EndShimmer()
    {
        if (shimmerIndex >= 0) letters[shimmerIndex].Shine.Hide();
        shimmerIndex = -1; nextShimmerTime = Time.unscaledTime + shimmerDelay;
    }
    public void PauseIdle(ChooseLetterButtonMotion letter) { if (IsReady && held.Add(letter)) StopIdleVisuals(); }
    public void ResumeIdle(ChooseLetterButtonMotion letter)
    {
        if (!held.Remove(letter) || held.Count > 0 || !IsReady) return;
        nextJellyTime = Time.unscaledTime + IdleInterval(); nextShimmerTime = Time.unscaledTime + shimmerFirstDelay;
    }
    private Vector3 Squash(ChooseLetterButtonMotion letter) => Vector3.Scale(letter.RestScale,
        new Vector3(pressScale * (1f + pressSquash), pressScale * (1f - pressSquash), 1f));
    public Tween Press(ChooseLetterButtonMotion letter) => letter.Rect.DOScale(Squash(letter), pressDuration)
        .SetEase(Ease.OutCubic).SetUpdate(true).SetId(letter);
    public Tween Release(ChooseLetterButtonMotion letter) => letter.Rect.DOScale(letter.RestScale, selectionDuration)
        .SetEase(Ease.OutBack, 0.6f).SetUpdate(true).SetId(letter);
    public void Select(ChooseLetterButtonMotion selected, UnityAction afterClose)
    {
        if (!IsReady || !isActiveAndEnabled) return;
        IsReady = false; StopMotion(); interactionGroup.blocksRaycasts = false;
        if (selected != backButton) PlaySound();
        if (!animationsEnabled || (!selectionEnabled && !exitEnabled)) { InvokeDestination(afterClose); return; }
        transition = DOTween.Sequence().SetUpdate(true).SetId(this); float start = 0f;
        if (selectionEnabled)
        {
            bool isBack = selected == backButton; float down = isBack ? 0.05f : pressDuration, up = isBack ? 0.1f : selectionDuration;
            transition.Append(selected.Rect.DOScale(Squash(selected), down).SetEase(Ease.OutCubic));
            transition.Append(selected.Rect.DOScale(selected.RestScale * (isBack ? 1f : selectionScale), up).SetEase(Ease.OutBack, selectionBounce));
            if (!isBack && selected.Glow != null) transition.Insert(down, selected.Glow.DOFade(selectionGlow, up).SetEase(Ease.OutSine));
            start = down + up + (isBack ? 0f : selectionHold); transition.AppendInterval(isBack ? 0f : selectionHold);
        }
        if (exitEnabled) AppendExit(start);
        transition.OnComplete(() => { transition = null; InvokeDestination(afterClose); });
    }
    public void Close(UnityAction afterClose)
    {
        if (!IsReady || !isActiveAndEnabled) return;
        IsReady = false; StopMotion(); interactionGroup.blocksRaycasts = false;
        if (!animationsEnabled || !exitEnabled) { InvokeDestination(afterClose); return; }
        transition = DOTween.Sequence().SetUpdate(true).SetId(this); AppendExit(0f);
        transition.OnComplete(() => { transition = null; InvokeDestination(afterClose); });
    }
    private void InvokeDestination(UnityAction action)
    {
        try { action?.Invoke(); }
        finally { if (this != null && isActiveAndEnabled) PlayOpening(); }
    }
    private void PlaySound()
    {
        if (!soundEnabled || selectionAudio == null || selectionSound == null || !selectionAudio.isActiveAndEnabled) return;
        float volume = selectionVolume * (masterVolume != null ? Mathf.Clamp01(masterVolume.value) : 1f);
        if (volume > 0f) selectionAudio.PlayOneShot(selectionSound, volume);
    }
    private void AppendExit(float start)
    {
        float total = Mathf.Max(shellExitDuration, exitDuration + Mathf.Max(0, letters.Length - 1) * exitStagger);
        for (int i = 0; i < letters.Length; i++)
        {
            var letter = letters[i]; float at = start + (letters.Length - 1 - i) * exitStagger;
            transition.Insert(at, letter.Rect.DOScale(letter.RestScale * exitTileScale, exitDuration).SetEase(Ease.InCubic));
            transition.Insert(at, letter.Group.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
        }
        transition.Insert(start, letterGrid.DOScale(gridScale * 0.97f, total).SetEase(Ease.InCubic));
        transition.Insert(start, gridGroup.DOFade(0f, total).SetEase(Ease.InCubic));
        transition.Insert(start, header.DOAnchorPos(Outside(header, headerPosition, false), shellExitDuration).SetEase(Ease.InCubic));
        transition.Insert(start, backButton.Rect.DOAnchorPos(Outside(backButton.Rect, backButton.RestPosition, true), shellExitDuration).SetEase(Ease.InCubic));
        transition.Insert(start, instructionGroup.DOFade(0f, Mathf.Min(0.18f, total)).SetEase(Ease.InCubic));
    }
    private Vector2 Outside(RectTransform rect, Vector2 rest, bool left)
    {
        viewport.GetWorldCorners(viewportCorners); rect.GetWorldCorners(corners);
        float edge = left ? float.PositiveInfinity : float.NegativeInfinity;
        float bound = left ? float.NegativeInfinity : float.PositiveInfinity;
        foreach (var c in viewportCorners)
        {
            var p = rect.parent.InverseTransformPoint(c); edge = left ? Mathf.Min(edge, p.x) : Mathf.Max(edge, p.y);
        }
        foreach (var c in corners)
        {
            var p = rect.parent.InverseTransformPoint(c); bound = left ? Mathf.Max(bound, p.x) : Mathf.Min(bound, p.y);
        }
        float padding = offscreenPadding * (left ? referenceContent.lossyScale.x / rect.parent.lossyScale.x
            : referenceContent.lossyScale.y / rect.parent.lossyScale.y);
        return rect.anchoredPosition + (left ? Vector2.right * (edge - bound - padding) : Vector2.up * (edge - bound + padding));
    }
}
