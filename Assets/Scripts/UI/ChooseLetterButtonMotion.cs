using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Preserves an existing Button's actions while the selector owns presentation timing.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Button), typeof(CanvasGroup))]
public sealed class ChooseLetterButtonMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private ChooseLetterAnimationController controller;
    [SerializeField] private PictureTileShine shine;
    [SerializeField] private CanvasGroup glow;
    [Tooltip("Original actions, including the letter lesson assignment, in their original order.")]
    [SerializeField] private Button.ButtonClickedEvent m_OnClick = new Button.ButtonClickedEvent();
    private RectTransform rect;
    private CanvasGroup group;
    private Button button;
    private Tween feedback;
    private bool initialized, pressed;
    public RectTransform Rect { get { CachePose(); return rect; } }
    public CanvasGroup Group { get { CachePose(); return group; } }
    public PictureTileShine Shine => shine;
    public CanvasGroup Glow => glow;
    public Vector2 RestPosition { get; private set; }
    public Vector3 RestScale { get; private set; }
    private void Awake() => CachePose();
    public void CachePose()
    {
        if (initialized) return;
        rect = (RectTransform)transform; group = GetComponent<CanvasGroup>(); button = GetComponent<Button>();
        RestPosition = rect.anchoredPosition; RestScale = rect.localScale; initialized = true;
    }
    private bool CanPress => button.IsInteractable() && (controller == null || !controller.enabled || controller.IsReady);
    public void OnPointerDown(PointerEventData e)
    {
        CachePose();
        if (!CanPress || e.button != PointerEventData.InputButton.Left || controller == null || !controller.isActiveAndEnabled) return;
        pressed = true; controller.PauseIdle(this); feedback?.Kill(); feedback = controller.Press(this);
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (CanPress && pressed && e.button == PointerEventData.InputButton.Left) CancelPress();
    }
    public void OnPointerExit(PointerEventData e) { if (CanPress && pressed) CancelPress(); }
    private void CancelPress()
    {
        pressed = false; feedback?.Kill();
        feedback = controller.Release(this).OnComplete(() => { feedback = null; controller.ResumeIdle(this); });
    }
    public void Click()
    {
        CachePose(); if (!CanPress) return;
        if (controller != null && controller.isActiveAndEnabled) controller.Select(this, m_OnClick.Invoke);
        else m_OnClick.Invoke();
    }
    public void StopFeedback() { feedback?.Kill(); feedback = null; pressed = false; }
    public void RestorePose()
    {
        CachePose(); rect.anchoredPosition = RestPosition; rect.localScale = RestScale; group.alpha = 1f;
        if (shine != null) shine.Hide(); if (glow != null) glow.alpha = 0f;
    }
    private void OnDisable()
    {
        StopFeedback(); if (initialized) RestorePose(); if (controller != null) controller.ResumeIdle(this);
    }
}
