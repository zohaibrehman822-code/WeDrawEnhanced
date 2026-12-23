using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
[RequireComponent(typeof(UnityEngine.UI.Button), typeof(CanvasGroup))]
public sealed class PictureSelectionButtonMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private PictureSelectionMotion panel;
    [SerializeField] private bool changeCategory;
    [SerializeField] private PictureTileShine shine;
    [Tooltip("Original button actions, invoked after the motion completes.")]
    [SerializeField] private UnityEngine.UI.Button.ButtonClickedEvent m_OnClick = new UnityEngine.UI.Button.ButtonClickedEvent();
    private RectTransform rect;
    private CanvasGroup group;
    private UnityEngine.UI.Button button;
    private Tween feedback;
    private bool initialized;
    private bool pressed;
    public RectTransform Rect { get { CachePose(); return rect; } }
    public CanvasGroup Group { get { CachePose(); return group; } }
    public PictureTileShine Shine => shine;
    public Vector2 RestPosition { get; private set; }
    public Vector3 RestScale { get; private set; }
    private bool CanPress => panel != null && panel.IsReady && button.IsInteractable();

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

    public void Click() { CachePose(); if (CanPress) panel.Submit(this, m_OnClick.Invoke, changeCategory); }
    public void OnPointerDown(PointerEventData data)
    {
        if (changeCategory || data.button != PointerEventData.InputButton.Left || !CanPress || !panel.CanAnimateFeedback) return;
        pressed = true;
        panel.PauseAmbientForPress();
        ScaleTo(panel.PressScale, 0.06f);
    }
    public void OnPointerUp(PointerEventData data)
    {
        if (pressed && !changeCategory && data.button == PointerEventData.InputButton.Left && CanPress) Release();
    }
    public void OnPointerExit(PointerEventData data) { if (pressed && !changeCategory && CanPress) Release(); }
    private void Release()
    {
        pressed = false;
        ScaleTo(1f, 0.1f);
        feedback.OnComplete(() => { feedback = null; panel.ResumeAmbientAfterPress(); });
    }
    private void ScaleTo(float scale, float duration)
    {
        feedback?.Kill();
        feedback = rect.DOScale(RestScale * scale, duration).SetEase(Ease.OutCubic).SetUpdate(true);
    }
    public void StopFeedback() { feedback?.Kill(); feedback = null; pressed = false; }
    public void RestorePose()
    {
        CachePose();
        rect.anchoredPosition = RestPosition;
        rect.localScale = RestScale;
        group.alpha = 1f;
        if (shine != null) shine.Hide();
    }
    private void OnDisable() { StopFeedback(); if (initialized) RestorePose(); }
}
