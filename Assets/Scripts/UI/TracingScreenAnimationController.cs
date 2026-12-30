using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace WeDraw.Mode4
{
    /// <summary>Calm, unscaled presentation. Board and guide have no idle or completion transform loops.</summary>
    [DisallowMultipleComponent]
    public sealed class TracingScreenAnimationController : MonoBehaviour
    {
        [SerializeField] AlphabetTracingController tracing;
        [SerializeField] RectTransform referenceContent;
        [SerializeField] RectTransform board;
        [SerializeField] CanvasGroup boardGroup;
        [SerializeField] RectTransform heading;
        [SerializeField] CanvasGroup headingGroup;
        [SerializeField] CanvasGroup guideGroup;
        [SerializeField] CanvasGroup inkGroup;
        [SerializeField] CanvasGroup interactionGroup;
        [SerializeField] CanvasGroup foregroundGroup;
        [SerializeField] TracingControlButtonMotion[] controls;
        [SerializeField] CanvasGroup[] controlGroups;
        [SerializeField] RectTransform startHalo;
        [SerializeField] CanvasGroup haloGroup;
        [SerializeField] CanvasGroup borderGlow;
        [SerializeField] RectTransform completionBadge;
        [SerializeField] CanvasGroup badgeGroup;
        [SerializeField] RectTransform[] sparkles;
        [SerializeField] CanvasGroup[] sparkleGroups;
        [Header("Opening — reference pixels / seconds, no bounce")]
        [SerializeField] bool animationsEnabled = true;
        [SerializeField, Min(0.05f)] float boardDuration = 0.4f;
        [SerializeField, Min(0f)] float boardRisePixels = 20f;
        [SerializeField, Range(0.8f, 1f)] float boardStartScale = 0.97f;
        [SerializeField, Min(0f)] float headingDelay = 0.1f;
        [SerializeField, Min(0.05f)] float headingDuration = 0.3f;
        [SerializeField, Min(0f)] float headingDropPixels = 10f;
        [SerializeField, Min(0.05f)] float guideDuration = 0.2f;
        [SerializeField, Min(0f)] float controlDelay = 0.3f;
        [SerializeField, Min(0.05f)] float controlDuration = 0.18f;
        [SerializeField, Min(0f)] float controlStagger = 0.06f;
        [Header("Press, exit and ink clear")]
        [SerializeField, Range(0.8f, 1f)] float pressScale = 0.94f;
        [SerializeField, Min(0.02f)] float pressDuration = 0.04f;
        [SerializeField, Min(0.02f)] float releaseDuration = 0.06f;
        [SerializeField, Min(0.05f)] float exitDuration = 0.22f;
        [SerializeField, Min(0f)] float exitDropPixels = 10f;
        [SerializeField, Min(0.05f)] float inkClearDuration = 0.18f;
        [Header("Only the start-dot halo animates when idle")]
        [SerializeField] bool idleHintEnabled = true;
        [SerializeField, Min(0.5f)] float idleHintDelay = 3.5f;
        [SerializeField, Min(0.1f)] float haloHalfCycle = 0.85f;
        [SerializeField, Range(1f, 1.2f)] float haloScale = 1.08f;
        [SerializeField, Range(0f, 1f)] float haloOpacity = 0.75f;
        [Header("Completion — decoration only, fixed board and glyph")]
        [SerializeField] bool completionEnabled = true;
        [SerializeField, Min(0.3f)] float completionDuration = 0.7f;
        [SerializeField, Range(0f, 1f)] float glowOpacity = 0.5f;

        enum Phase { Inactive, Opening, Ready, Resetting, Closing, Completing }
        Phase phase;
        Sequence transition, celebration, hint;
        Vector2 boardPosition, headingPosition;
        Vector3 boardScale, headingScale, haloRestScale, badgeScale;
        Vector2[] sparklePositions;
        Vector3[] sparkleScales;
        bool initialized;
        float lastInteraction;
        public bool IsReady => phase == Phase.Ready;
        public bool CanAnimateControls => animationsEnabled && IsReady;
        public float PressScale => pressScale;
        public float PressDuration => pressDuration;
        public float ReleaseDuration => releaseDuration;

        void Initialize()
        {
            if (initialized) return;
            boardPosition = board.anchoredPosition; boardScale = board.localScale;
            headingPosition = heading.anchoredPosition; headingScale = heading.localScale;
            haloRestScale = startHalo.localScale; badgeScale = completionBadge.localScale;
            foreach (var c in controls) c.Cache();
            sparklePositions = new Vector2[sparkles.Length]; sparkleScales = new Vector3[sparkles.Length];
            for (int i = 0; i < sparkles.Length; i++) { sparklePositions[i] = sparkles[i].anchoredPosition; sparkleScales[i] = sparkles[i].localScale; }
            initialized = true;
        }
        void OnEnable()
        {
            Initialize();
            // Resume a finished lesson after re-enabling/reloading the presentation.
            if (tracing != null && tracing.IsComplete)
            {
                var reward = GetComponent<AlphabetCompletionReward>();
                if (reward != null) PlayCompletion(reward.ShowReward);
            }
        }
        void OnDisable()
        {
            phase = Phase.Inactive; StopOwned();
            if (initialized) Restore();
            if (tracing != null) tracing.SetPresentationBlocked(false);
            if (interactionGroup != null) interactionGroup.blocksRaycasts = gameObject.activeInHierarchy;
        }
        void OnDestroy() => StopOwned();
        void StopOwned()
        {
            transition?.Kill(); transition = null; celebration?.Kill(); celebration = null; hint?.Kill(); hint = null;
            if (controls != null) foreach (var c in controls) if (c != null) c.StopFeedback();
        }
        void ClearEffects()
        {
            if (borderGlow != null) borderGlow.alpha = 0f;
            if (badgeGroup != null) badgeGroup.alpha = 0f;
            if (completionBadge != null) completionBadge.localScale = badgeScale;
            if (sparkles != null) for (int i = 0; i < sparkles.Length; i++)
            {
                sparkleGroups[i].alpha = 0f;
                if (sparklePositions != null) { sparkles[i].anchoredPosition = sparklePositions[i]; sparkles[i].localScale = sparkleScales[i]; }
            }
        }
        void Restore()
        {
            board.anchoredPosition = boardPosition; board.localScale = boardScale; boardGroup.alpha = 1f;
            heading.anchoredPosition = headingPosition; heading.localScale = headingScale; headingGroup.alpha = 1f;
            guideGroup.alpha = 1f; inkGroup.alpha = 1f;
            foreach (var c in controls) c.Restore(); foreach (var g in controlGroups) g.alpha = 1f;
            interactionGroup.alpha = 1f; interactionGroup.interactable = true;
            if (foregroundGroup != null) foregroundGroup.alpha = 1f;
            StopHint(); ClearEffects();
        }
        float ParentPixels(RectTransform rect, float pixels) => pixels * referenceContent.lossyScale.y / rect.parent.lossyScale.y;
        void Block() { tracing.SetPresentationBlocked(true); interactionGroup.blocksRaycasts = false; StopHint(); }
        void Ready() { phase = Phase.Ready; tracing.SetPresentationBlocked(false); interactionGroup.blocksRaycasts = true; lastInteraction = Time.unscaledTime; }
        public void PlayOpening(UnityAction afterOpening)
        {
            Initialize(); StopOwned(); Restore(); phase = Phase.Opening; Block();
            if (!animationsEnabled) { Ready(); afterOpening?.Invoke(); return; }
            board.anchoredPosition = boardPosition + Vector2.down * ParentPixels(board, boardRisePixels);
            board.localScale = Vector3.Scale(boardScale, new Vector3(boardStartScale, boardStartScale, 1f)); boardGroup.alpha = 0f;
            heading.anchoredPosition = headingPosition + Vector2.up * ParentPixels(heading, headingDropPixels); headingGroup.alpha = 0f; guideGroup.alpha = 0f;
            transition = DOTween.Sequence().SetUpdate(true).SetId(this);
            transition.Insert(0f, board.DOAnchorPos(boardPosition, boardDuration).SetEase(Ease.OutCubic));
            transition.Insert(0f, board.DOScale(boardScale, boardDuration).SetEase(Ease.OutCubic));
            transition.Insert(0f, boardGroup.DOFade(1f, boardDuration).SetEase(Ease.OutCubic));
            transition.Insert(headingDelay, heading.DOAnchorPos(headingPosition, headingDuration).SetEase(Ease.OutCubic));
            transition.Insert(headingDelay, headingGroup.DOFade(1f, headingDuration).SetEase(Ease.OutCubic));
            transition.Insert(boardDuration, guideGroup.DOFade(1f, guideDuration).SetEase(Ease.OutCubic));
            for (int i = 0; i < controls.Length; i++)
            {
                controls[i].Rect.localScale = controls[i].RestScale * 0.9f; controlGroups[i].alpha = 0f;
                transition.Insert(controlDelay + i * controlStagger, controls[i].Rect.DOScale(controls[i].RestScale, controlDuration).SetEase(Ease.OutCubic));
                transition.Insert(controlDelay + i * controlStagger, controlGroups[i].DOFade(1f, controlDuration).SetEase(Ease.OutCubic));
            }
            transition.OnComplete(() => { transition = null; Ready(); afterOpening?.Invoke(); });
        }
        public void Close(UnityAction afterClose)
        {
            if (!IsReady) return;
            StopOwned(); phase = Phase.Closing; Block();
            if (!animationsEnabled) { afterClose?.Invoke(); return; }
            transition = DOTween.Sequence().SetUpdate(true).SetId(this);
            AddPress(0); float at = pressDuration;
            transition.Insert(at, board.DOAnchorPos(boardPosition + Vector2.down * ParentPixels(board, exitDropPixels), exitDuration).SetEase(Ease.InCubic));
            if (foregroundGroup != null)
                // Includes an already-open reward card without fighting its own nested fade tween.
                transition.Insert(at, foregroundGroup.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
            else
            {
                transition.Insert(at, boardGroup.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
                transition.Insert(at, headingGroup.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
                transition.Insert(at, guideGroup.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
                foreach (var g in controlGroups) transition.Insert(at, g.DOFade(0f, exitDuration).SetEase(Ease.InCubic));
            }
            transition.OnComplete(() =>
            {
                transition = null;
                try { afterClose?.Invoke(); }
                finally { if (this != null && isActiveAndEnabled) { Restore(); Ready(); } }
            });
        }
        void AddPress(int index)
        {
            transition.Insert(0f, controls[index].Rect.DOScale(controls[index].RestScale * pressScale, pressDuration).SetEase(Ease.OutCubic));
            transition.Insert(pressDuration, controls[index].Rect.DOScale(controls[index].RestScale, releaseDuration).SetEase(Ease.OutCubic));
        }
        public void ResetInk(UnityAction clear)
        {
            if (!IsReady) return;
            StopOwned(); ClearEffects(); phase = Phase.Resetting; Block();
            if (!animationsEnabled) { clear?.Invoke(); inkGroup.alpha = 1f; Ready(); return; }
            transition = DOTween.Sequence().SetUpdate(true).SetId(this); AddPress(1);
            transition.Insert(pressDuration, inkGroup.DOFade(0f, inkClearDuration).SetEase(Ease.OutCubic));
            transition.OnComplete(() => { transition = null; clear?.Invoke(); inkGroup.alpha = 1f; Ready(); });
        }
        public void TracingReset()
        {
            lastInteraction = Time.unscaledTime;
            if (!initialized) return;
            celebration?.Kill(); celebration = null; StopHint(); ClearEffects(); inkGroup.alpha = 1f;
            if (phase == Phase.Completing) Ready();
        }
        public void NotifyInteraction() { lastInteraction = Time.unscaledTime; if (initialized) StopHint(); }
        void StopHint()
        {
            hint?.Pause();
            if (haloGroup != null) haloGroup.alpha = 0f;
            if (startHalo != null && initialized) startHalo.localScale = haloRestScale;
        }
        void Update()
        {
            if (!IsReady || !animationsEnabled || !idleHintEnabled || !tracing.CanShowIdleHint ||
                Time.unscaledTime - lastInteraction < idleHintDelay) { if (initialized) StopHint(); return; }
            if (hint == null)
            {
                hint = DOTween.Sequence().SetUpdate(true).SetId(this).SetAutoKill(false)
                    .Append(haloGroup.DOFade(haloOpacity, haloHalfCycle).SetEase(Ease.InOutSine))
                    .Join(startHalo.DOScale(haloRestScale * haloScale, haloHalfCycle).SetEase(Ease.InOutSine)).SetLoops(-1, LoopType.Yoyo);
            }
            else if (!hint.IsPlaying()) hint.Restart();
        }
        public void PlayCompletion(UnityAction afterCompletion)
        {
            // Genuine completion must still reveal its reward if a lifecycle reset left
            // the active screen Inactive. Do not drop the callback on a visual-state gate.
            if (!tracing.IsComplete || tracing.IsDemonstrating || !isActiveAndEnabled ||
                phase == Phase.Completing || phase == Phase.Closing) return;
            phase = Phase.Completing; Block(); ClearEffects();
            if (!animationsEnabled || !completionEnabled) { Ready(); afterCompletion?.Invoke(); return; }
            celebration = DOTween.Sequence().SetUpdate(true).SetId(this);
            celebration.Insert(0f, borderGlow.DOFade(glowOpacity, 0.18f).SetEase(Ease.OutSine));
            celebration.Insert(0.18f, borderGlow.DOFade(0f, Mathf.Max(0.05f, completionDuration - 0.18f)).SetEase(Ease.InSine));
            completionBadge.localScale = badgeScale * 0.65f;
            celebration.Insert(0.06f, badgeGroup.DOFade(1f, 0.14f));
            celebration.Insert(0.06f, completionBadge.DOScale(badgeScale, 0.2f).SetEase(Ease.OutCubic));
            celebration.Insert(completionDuration - 0.2f, badgeGroup.DOFade(0f, 0.2f));
            for (int i = 0; i < sparkles.Length; i++)
            {
                float at = i * 0.035f; var r = sparkles[i];
                celebration.Insert(at, sparkleGroups[i].DOFade(0.7f, 0.12f));
                celebration.Insert(at + 0.12f, sparkleGroups[i].DOFade(0f, 0.38f));
                celebration.Insert(at, r.DOAnchorPos(sparklePositions[i] + new Vector2(Mathf.Sign(sparklePositions[i].x) * 9f, 14f), 0.5f).SetEase(Ease.OutCubic));
                celebration.Insert(at, r.DOScale(sparkleScales[i] * 0.75f, 0.5f).SetEase(Ease.OutCubic));
            }
            celebration.OnComplete(() => { celebration = null; ClearEffects(); Ready(); afterCompletion?.Invoke(); });
        }
    }
}
