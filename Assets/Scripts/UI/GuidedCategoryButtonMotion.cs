using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button), typeof(CanvasGroup))]
public sealed class GuidedCategoryButtonMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private GuidedCategoryAnimationController controller;
    [Tooltip("Original Button actions in their original order; invoked after closing.")]
    [SerializeField] private Button.ButtonClickedEvent m_OnClick = new Button.ButtonClickedEvent();
    private RectTransform rect;
    private CanvasGroup group;
    private Button button;
    private Tween feedback;
    private bool initialized, pressed;
    public RectTransform Rect { get { CachePose(); return rect; } }
    public CanvasGroup Group { get { CachePose(); return group; } }
    public Vector2 RestPosition { get; private set; }
    public Vector3 RestScale { get; private set; }
    public Quaternion RestRotation { get; private set; }
    private void Awake() => CachePose();
    public void CachePose()
    {
        if (initialized) return;
        rect = (RectTransform)transform; group = GetComponent<CanvasGroup>(); button = GetComponent<Button>();
        RestPosition = rect.anchoredPosition; RestScale = rect.localScale; RestRotation = rect.localRotation;
        initialized = true;
    }
    private bool CanPress => controller != null && controller.IsReady && button.IsInteractable();
    public void OnPointerDown(PointerEventData eventData)
    {
        CachePose(); if (!CanPress || eventData.button != PointerEventData.InputButton.Left) return;
        pressed = true; controller.PauseIdle(this); feedback?.Kill(); feedback = controller.Press(this);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (CanPress && pressed && eventData.button == PointerEventData.InputButton.Left) CancelPress();
    }
    public void OnPointerExit(PointerEventData eventData) { if (CanPress && pressed) CancelPress(); }
    private void CancelPress()
    {
        pressed = false; feedback?.Kill(); feedback = controller.Release(this)
            .OnComplete(() => { feedback = null; controller.ResumeIdle(this); });
    }
    public void Click()
    {
        CachePose(); if (CanPress) controller.Activate(this, m_OnClick.Invoke);
    }
    public void StopFeedback() { feedback?.Kill(); feedback = null; pressed = false; }
    public void RestorePose()
    {
        CachePose(); rect.anchoredPosition = RestPosition; rect.localScale = RestScale;
        rect.localRotation = RestRotation; group.alpha = 1f;
    }
    private void OnDisable()
    {
        StopFeedback(); if (initialized) RestorePose(); if (controller != null) controller.ResumeIdle(this);
    }
}
