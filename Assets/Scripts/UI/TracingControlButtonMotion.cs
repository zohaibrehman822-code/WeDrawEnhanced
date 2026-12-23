using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace WeDraw.Mode4
{
    /// <summary>Pointer feedback only; existing tracing button callbacks remain on the Button.</summary>
    [DisallowMultipleComponent]
    public sealed class TracingControlButtonMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] TracingScreenAnimationController screen;
        RectTransform rect;
        Vector3 rest;
        Tween feedback;
        bool initialized, pressed;
        public RectTransform Rect { get { Cache(); return rect; } }
        public Vector3 RestScale { get { Cache(); return rest; } }
        public void Cache() { if (initialized) return; rect = (RectTransform)transform; rest = rect.localScale; initialized = true; }
        public void OnPointerDown(PointerEventData e)
        {
            if (screen == null || !screen.CanAnimateControls || e.button != PointerEventData.InputButton.Left) return;
            Cache(); pressed = true; screen.NotifyInteraction(); feedback?.Kill();
            feedback = rect.DOScale(rest * screen.PressScale, screen.PressDuration).SetEase(Ease.OutCubic).SetUpdate(true).SetId(this);
        }
        public void OnPointerUp(PointerEventData e) { if (pressed && e.button == PointerEventData.InputButton.Left) Release(); }
        public void OnPointerExit(PointerEventData e) { if (pressed) Release(); }
        void Release()
        {
            pressed = false; feedback?.Kill();
            feedback = rect.DOScale(rest, screen.ReleaseDuration).SetEase(Ease.OutCubic).SetUpdate(true).SetId(this);
        }
        public void StopFeedback() { feedback?.Kill(); feedback = null; pressed = false; }
        public void Restore() { Cache(); rect.localScale = rest; }
        void OnDisable() { StopFeedback(); if (initialized) Restore(); }
    }
}
