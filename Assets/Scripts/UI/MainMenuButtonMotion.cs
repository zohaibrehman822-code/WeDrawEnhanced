using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Press feedback and deferred navigation for an existing menu Button.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(UnityEngine.UI.Button), typeof(CanvasGroup))]
public sealed class MainMenuButtonMotion : MonoBehaviour, IPointerDownHandler,
    IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private MainMenuMotion menu;
    [SerializeField] private bool closeMenuBeforeAction;
    [Tooltip("Original button actions, kept in their original order. Invoked after animation.")]
    [SerializeField] private UnityEngine.UI.Button.ButtonClickedEvent m_OnClick = new UnityEngine.UI.Button.ButtonClickedEvent();

    private RectTransform rect;
    private CanvasGroup group;
    private UnityEngine.UI.Button button;
    private Tween feedback;
    private Tween idleScale;
    private float idleAmount;
    private float idleHalfCycle;
    private float idleDelay;
    private bool initialized;
    private bool clicking;
    public RectTransform Rect { get { CachePose(); return rect; } }
    public CanvasGroup Group { get { CachePose(); return group; } }
    public Vector2 RestPosition { get; private set; }
    public Vector3 RestScale { get; private set; }

    private void Awake() => CachePose();

    public void CachePose()
    {
        if (initialized) return;
        rect = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        button = GetComponent<UnityEngine.UI.Button>();
        RestPosition = rect.anchoredPosition;
        RestScale = rect.localScale;
        initialized = true;
    }

    private bool CanPress => menu != null && menu.IsReady && !clicking && button.IsInteractable();

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && CanPress)
            ScaleTo(menu.PressScale, menu.PressDuration / 3f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && CanPress)
            ReleasePress();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (CanPress) ReleasePress();
    }

    private void ScaleTo(float scale, float duration)
    {
        feedback?.Kill();
        StopIdleScale();
        feedback = rect.DOScale(RestScale * scale, duration)
            .SetEase(Ease.OutCubic).SetUpdate(true).SetId(this);
    }

    private void ReleasePress()
    {
        ScaleTo(1f, menu.PressDuration * 2f / 3f);
        feedback.OnComplete(() =>
        {
            feedback = null;
            ResumeIdleScale();
        });
    }

    public void StartIdleScale(float amount, float halfCycle, float delay)
    {
        idleAmount = amount;
        idleHalfCycle = halfCycle;
        idleDelay = delay;
        ResumeIdleScale();
    }

    private void ResumeIdleScale()
    {
        StopIdleScale();
        if (idleAmount <= 0f || menu == null || !menu.IsReady || !isActiveAndEnabled) return;
        idleScale = DOTween.Sequence().SetUpdate(true).SetId(this)
            .AppendInterval(idleDelay)
            .Append(rect.DOScale(RestScale * (1f + idleAmount), idleHalfCycle).SetEase(Ease.InOutSine))
            .Append(rect.DOScale(RestScale, idleHalfCycle).SetEase(Ease.InOutSine))
            .SetLoops(-1);
    }

    private void StopIdleScale()
    {
        idleScale?.Kill();
        idleScale = null;
    }

    // The original Button.onClick points here, so mouse, touch and Submit share one gate.
    public void Click()
    {
        CachePose();
        if (!CanPress) return;
        clicking = true;
        feedback?.Kill();
        StopIdleScale();
        feedback = DOTween.Sequence().SetUpdate(true).SetId(this)
            .Append(rect.DOScale(RestScale * menu.PressScale, menu.PressDuration / 3f).SetEase(Ease.OutQuad))
            .Append(rect.DOScale(RestScale, menu.PressDuration * 2f / 3f).SetEase(Ease.OutBack, 0.7f))
            .OnComplete(() =>
            {
                feedback = null;
                clicking = false;
                if (closeMenuBeforeAction) menu.Close(m_OnClick.Invoke);
                else
                {
                    m_OnClick.Invoke();
                    if (this != null) ResumeIdleScale();
                }
            });
    }

    public void StopFeedback()
    {
        feedback?.Kill();
        feedback = null;
        clicking = false;
        StopIdleScale();
        idleAmount = 0f;
    }

    public void RestorePose()
    {
        CachePose();
        rect.anchoredPosition = RestPosition;
        rect.localScale = RestScale;
        group.alpha = 1f;
    }

    private void OnDisable()
    {
        StopFeedback();
        if (initialized) RestorePose();
    }
}
