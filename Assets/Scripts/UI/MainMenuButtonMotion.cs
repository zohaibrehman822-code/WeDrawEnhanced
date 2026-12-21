using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Forwards pointer feedback and existing Button actions to the menu controller.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(UnityEngine.UI.Button), typeof(CanvasGroup))]
public sealed class MainMenuButtonMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private MainMenuAnimationController menu;
    [SerializeField] private bool closeMenuBeforeAction;
    [Tooltip("Original button actions, kept in their original order. Invoked after animation.")]
    [SerializeField] private UnityEngine.UI.Button.ButtonClickedEvent m_OnClick = new UnityEngine.UI.Button.ButtonClickedEvent();
    private RectTransform rect;
    private CanvasGroup group;
    private UnityEngine.UI.Button button;
    private Tween feedback;
    private bool initialized, clicking, pressed;
    private Quaternion restRotation;
    public RectTransform Rect { get { CachePose(); return rect; } }
    public CanvasGroup Group { get { CachePose(); return group; } }
    public Vector2 RestPosition { get; private set; }
    public Vector3 RestScale { get; private set; }
    private void Awake() => CachePose();
    public void CachePose()
    {
        if (initialized) return;
        rect = (RectTransform)transform; group = GetComponent<CanvasGroup>(); button = GetComponent<UnityEngine.UI.Button>();
        RestPosition = rect.anchoredPosition; RestScale = rect.localScale; restRotation = rect.localRotation;
        initialized = true;
    }
    private bool CanPress => menu != null && menu.IsReady && !clicking && button.IsInteractable();
    public void OnPointerDown(PointerEventData eventData)
    {
        CachePose();
        if (eventData.button != PointerEventData.InputButton.Left || !CanPress) return;
        pressed = true; menu.PauseIdle(this); feedback?.Kill(); feedback = menu.CreatePressTween(this);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && CanPress && pressed) ReleasePress();
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (CanPress && pressed) ReleasePress();
    }
    private void ReleasePress()
    {
        pressed = false; feedback?.Kill();
        feedback = menu.CreateReleaseTween(this).OnComplete(() => { feedback = null; menu.ResumeIdle(this); });
    }
    // Button.onClick keeps one gate for mouse, touch and keyboard/controller Submit.
    public void Click()
    {
        CachePose();
        if (!CanPress) return;
        if (closeMenuBeforeAction && menu.IsModeCard(this)) { menu.Select(this, m_OnClick.Invoke); return; }
        clicking = true; menu.PauseIdle(this); feedback?.Kill();
        feedback = menu.CreatePressTween(this).OnComplete(() =>
        {
            feedback = menu.CreateReleaseTween(this).OnComplete(() =>
            {
                feedback = null; clicking = false;
                if (closeMenuBeforeAction) menu.Close(m_OnClick.Invoke);
                else
                {
                    try { m_OnClick.Invoke(); }
                    finally { if (this != null && menu != null) menu.ResumeIdle(this); }
                }
            });
        });
    }
    public void StopFeedback()
    {
        feedback?.Kill(); feedback = null; clicking = false; pressed = false;
    }
    public void RestorePose()
    {
        CachePose(); rect.anchoredPosition = RestPosition; rect.localScale = RestScale;
        rect.localRotation = restRotation; group.alpha = 1f;
    }
    private void OnDisable()
    {
        StopFeedback(); if (initialized) RestorePose(); if (menu != null) menu.ResumeIdle(this);
    }
}
