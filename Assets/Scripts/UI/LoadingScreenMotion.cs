using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Presentation for the authored splash layers; the loader owns readiness and scene activation.</summary>
[DisallowMultipleComponent]
public sealed class LoadingScreenMotion : MonoBehaviour
{
    [Header("Saved scene layers")]
    [SerializeField] CanvasGroup screenGroup;
    [SerializeField] RectTransform logo;
    [SerializeField] CanvasGroup logoGroup;
    [SerializeField] RectTransform[] clouds;
    [SerializeField] RectTransform rainbow;
    [SerializeField] Graphic[] stars;
    [SerializeField] RectTransform[] splashes;
    [SerializeField] RectTransform loadingTitle;
    [SerializeField] Image progressFill;
    [SerializeField] TMP_Text percentageText;
    [SerializeField] Image shineClip;
    [SerializeField] PictureTileShine fillShine;
    [SerializeField] Image barGlow;

    [Header("Logo entrance")]
    [SerializeField, Min(.1f)] float openingSeconds = .6f;
    [SerializeField, Range(.7f, 1f)] float openingScale = .9f;
    [SerializeField, Range(0f, 2f)] float openingOvershoot = .45f;
    [SerializeField, Min(0f)] float openingSlide = 12f;
    [Header("Gentle idle motion — design pixels")]
    [SerializeField, Min(0f)] float logoFloat = 7f;
    [SerializeField, Range(0f, .03f)] float logoBreathing = .012f;
    [SerializeField, Min(.5f)] float logoHalfCycle = 2.8f;
    [SerializeField, Min(0f)] float cloudDrift = 22f;
    [SerializeField, Min(1f)] float cloudHalfCycle = 5.2f;
    [SerializeField, Min(0f)] float rainbowSway = 5f;
    [SerializeField, Min(1f)] float rainbowHalfCycle = 3.5f;
    [SerializeField, Range(0f, .03f)] float captionBreathing = .012f;
    [SerializeField, Min(.4f)] float captionHalfCycle = 1.35f;
    [SerializeField, Range(0f, .03f)] float splashSquash = .012f;
    [SerializeField, Min(1f)] float splashInterval = 3.5f;
    [Header("Twinkle")]
    [SerializeField, Range(0f, 1f)] float starDimAlpha = .35f;
    [SerializeField, Range(1f, 1.2f)] float starPeakScale = 1.1f;
    [SerializeField, Min(.2f)] float starHalfCycle = .95f;
    [Header("Progress follows actual loader progress")]
    [SerializeField, Min(.02f)] float progressSmoothSeconds = .12f;
    [SerializeField, Min(.5f)] float shineInterval = 1.8f;
    [SerializeField, Min(.1f)] float shineSeconds = .65f;
    [Header("Ready — show 100%, soft pulse, then fade")]
    [SerializeField, Min(.05f)] float completionSettleSeconds = .12f;
    [SerializeField, Min(.05f)] float completionPulseSeconds = .1f;
    [SerializeField, Range(1f, 1.05f)] float completionLogoScale = 1.018f;
    [SerializeField, Range(0f, .3f)] float completionGlowAlpha = .12f;
    [SerializeField, Min(.05f)] float fadeSeconds = .25f;

    struct Pose
    {
        public Vector2 position;
        public Vector3 scale;
        public Pose(RectTransform rect) { position = rect.anchoredPosition; scale = rect.localScale; }
    }
    readonly Dictionary<RectTransform, Pose> poses = new Dictionary<RectTransform, Pose>();
    readonly List<Tween> idleTweens = new List<Tween>();
    Color[] starColors;
    Sequence opening, completion;
    Tweener progressTween;
    bool initialized;
    float displayedProgress, targetProgress;
    public bool CanPresent => isActiveAndEnabled && progressFill != null && percentageText != null;
    public bool IsCompleting { get; private set; }
    public bool OpeningFinished { get; private set; }
    public float DisplayedProgress => displayedProgress;
    public float TargetProgress => targetProgress;

    void Awake() => Initialize();

    void Initialize()
    {
        if (initialized) return;
        Cache(logo); Cache(rainbow); Cache(loadingTitle);
        if (clouds != null) foreach (var cloud in clouds) Cache(cloud);
        if (splashes != null) foreach (var splash in splashes) Cache(splash);
        starColors = new Color[stars == null ? 0 : stars.Length];
        for (int i = 0; i < starColors.Length; i++) if (stars[i] != null)
        { Cache(stars[i].rectTransform); starColors[i] = stars[i].color; }
        initialized = true;
    }

    void Cache(RectTransform rect)
    { if (rect != null && !poses.ContainsKey(rect)) poses.Add(rect, new Pose(rect)); }

    void OnEnable()
    {
        if (!Application.isPlaying) return;
        Initialize(); StopMotion(); RestorePose();
        displayedProgress = targetProgress = 0f;
        IsCompleting = OpeningFinished = false;
        ApplyProgress(0f);
        opening = DOTween.Sequence().SetUpdate(true).SetTarget(this);
        if (logo != null)
        {
            var rest = poses[logo];
            logo.localScale = rest.scale * openingScale;
            logo.anchoredPosition = rest.position - Vector2.up * openingSlide;
            opening.Join(logo.DOScale(rest.scale, openingSeconds).SetEase(Ease.OutBack, openingOvershoot));
            opening.Join(logo.DOAnchorPos(rest.position, openingSeconds).SetEase(Ease.OutCubic));
        }
        if (logoGroup != null)
        { logoGroup.alpha = .7f; opening.Join(logoGroup.DOFade(1f, openingSeconds * .7f)); }
        if (splashes != null) for (int i = 0; i < splashes.Length; i++)
        {
            var splash = splashes[i]; if (splash == null) continue;
            splash.localScale = poses[splash].scale * .94f;
            opening.Insert(.1f + i * .07f, splash.DOScale(poses[splash].scale, .42f).SetEase(Ease.OutBack, .3f));
        }
        opening.OnComplete(() => { OpeningFinished = true; if (!IsCompleting) StartIdle(); });
    }

    void StartIdle()
    {
        if (logo != null)
        {
            var rest = poses[logo];
            Loop(logo.DOAnchorPosY(rest.position.y + logoFloat, logoHalfCycle).SetEase(Ease.InOutSine));
            Loop(logo.DOScale(rest.scale * (1f + logoBreathing), logoHalfCycle).SetEase(Ease.InOutSine));
        }
        if (clouds != null) for (int i = 0; i < clouds.Length; i++)
        {
            var cloud = clouds[i]; if (cloud == null) continue;
            float direction = i % 2 == 0 ? 1f : -1f;
            float distance = cloudDrift * (i < 2 ? 1f : .65f);
            Loop(cloud.DOAnchorPosX(poses[cloud].position.x + direction * distance,
                cloudHalfCycle + i * .45f).SetEase(Ease.InOutSine));
        }
        if (rainbow != null) Loop(rainbow.DOAnchorPosY(poses[rainbow].position.y - rainbowSway,
            rainbowHalfCycle).SetEase(Ease.InOutSine));
        if (loadingTitle != null) Loop(loadingTitle.DOScale(poses[loadingTitle].scale * (1f + captionBreathing),
            captionHalfCycle).SetEase(Ease.InOutSine));
        if (stars != null) for (int i = 0; i < stars.Length; i++)
        {
            var star = stars[i]; if (star == null) continue;
            float duration = starHalfCycle + i * .13f, delay = i * .19f;
            Loop(star.DOFade(starColors[i].a * starDimAlpha, duration).SetDelay(delay).SetEase(Ease.InOutSine));
            Loop(star.rectTransform.DOScale(poses[star.rectTransform].scale * starPeakScale, duration)
                .SetDelay(delay).SetEase(Ease.InOutSine));
        }
        if (splashes != null) for (int i = 0; i < splashes.Length; i++)
        {
            var splash = splashes[i]; if (splash == null) continue;
            var rest = poses[splash].scale;
            // Multiply the saved pose: the right corner's negative X scale stays mirrored.
            var squash = Vector3.Scale(rest, new Vector3(1f + splashSquash, 1f - splashSquash, 1f));
            var tween = DOTween.Sequence().SetUpdate(true).SetTarget(this)
                .AppendInterval(splashInterval + i * .8f)
                .Append(splash.DOScale(squash, .24f).SetEase(Ease.InOutSine))
                .Append(splash.DOScale(rest, .38f).SetEase(Ease.InOutSine)).SetLoops(-1);
            idleTweens.Add(tween);
        }
        if (fillShine != null)
        {
            var tween = DOTween.Sequence().SetUpdate(true).SetTarget(this)
                .AppendInterval(shineInterval).AppendCallback(() => fillShine.Progress = 0f)
                .Append(DOTween.To(() => 0f, value => fillShine.Progress = value, 1f, shineSeconds).SetEase(Ease.InOutSine))
                .AppendCallback(fillShine.Hide).SetLoops(-1);
            idleTweens.Add(tween);
        }
    }

    void Loop(Tween tween)
    { idleTweens.Add(tween.SetUpdate(true).SetTarget(this).SetLoops(-1, LoopType.Yoyo)); }

    public void SetProgress(float value)
    {
        if (!CanPresent || IsCompleting) return;
        Initialize();
        targetProgress = Mathf.Max(targetProgress, Mathf.Clamp01(value));
        if (Mathf.Approximately(displayedProgress, targetProgress)) { ApplyProgress(targetProgress); return; }
        if (progressTween != null && progressTween.IsActive())
            progressTween.ChangeEndValue(targetProgress, progressSmoothSeconds, true);
        else progressTween = DOTween.To(() => displayedProgress, ApplyProgress, targetProgress,
            progressSmoothSeconds).SetEase(Ease.OutQuad).SetUpdate(true).SetTarget(this);
    }

    void ApplyProgress(float value)
    {
        displayedProgress = Mathf.Clamp(value, displayedProgress, targetProgress);
        if (progressFill != null) progressFill.fillAmount = displayedProgress;
        if (shineClip != null) shineClip.fillAmount = displayedProgress;
        if (percentageText != null) percentageText.text = Mathf.FloorToInt(displayedProgress * 100f + .0001f) + "%";
    }

    public IEnumerator PlayCompletion(bool fadeOut = true)
    {
        if (!CanPresent || IsCompleting) yield break;
        Initialize(); IsCompleting = true;
        opening?.Kill(); StopIdle(); progressTween?.Kill();
        targetProgress = 1f;
        completion = DOTween.Sequence().SetUpdate(true).SetTarget(this)
            .Append(DOTween.To(() => displayedProgress, ApplyProgress, 1f, completionSettleSeconds).SetEase(Ease.OutQuad));
        if (logo != null)
        {
            completion.Append(logo.DOScale(poses[logo].scale * completionLogoScale, completionPulseSeconds).SetEase(Ease.OutSine));
            if (barGlow != null) completion.Join(barGlow.DOFade(completionGlowAlpha, completionPulseSeconds));
            completion.Append(logo.DOScale(poses[logo].scale, completionPulseSeconds).SetEase(Ease.InOutSine));
            if (barGlow != null) completion.Join(barGlow.DOFade(0f, completionPulseSeconds));
        }
        if (fadeOut && screenGroup != null) completion.Append(screenGroup.DOFade(0f, fadeSeconds).SetEase(Ease.InOutSine));
        yield return completion.WaitForCompletion();
    }

    public IEnumerator PlayExitFade()
    {
        if (!isActiveAndEnabled || screenGroup == null) yield break;
        completion?.Kill();
        completion = DOTween.Sequence().SetUpdate(true).SetTarget(this)
            .Append(screenGroup.DOFade(0f, fadeSeconds).SetEase(Ease.InOutSine));
        yield return completion.WaitForCompletion();
    }

    void StopIdle()
    {
        foreach (var tween in idleTweens) tween?.Kill();
        idleTweens.Clear(); if (fillShine != null) fillShine.Hide();
    }

    void StopMotion()
    { opening?.Kill(); completion?.Kill(); progressTween?.Kill(); StopIdle(); opening = completion = null; progressTween = null; }

    void RestorePose()
    {
        foreach (var pair in poses) if (pair.Key != null)
        { pair.Key.anchoredPosition = pair.Value.position; pair.Key.localScale = pair.Value.scale; }
        if (stars != null) for (int i = 0; i < stars.Length; i++) if (stars[i] != null) stars[i].color = starColors[i];
        if (screenGroup != null) screenGroup.alpha = 1f;
        if (logoGroup != null) logoGroup.alpha = 1f;
        if (barGlow != null) { var color = barGlow.color; color.a = 0f; barGlow.color = color; }
    }

    void OnDisable()
    { StopMotion(); if (initialized) RestorePose(); IsCompleting = OpeningFinished = false; }
    void OnDestroy() => StopMotion();
}
