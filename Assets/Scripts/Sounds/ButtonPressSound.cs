using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Immediate tap feedback through the shared, mixer-routed UI source.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(Button))]
public sealed class ButtonPressSound : MonoBehaviour, IPointerDownHandler, ISubmitHandler
{
    [SerializeField] AudioSource source;
    Button button;

    void Awake() => button = GetComponent<Button>();

    void Play()
    {
        if (button == null) button = GetComponent<Button>();
        if (!button.IsActive() || !button.IsInteractable() || source == null ||
            !source.isActiveAndEnabled || source.clip == null) return;
        source.PlayOneShot(source.clip);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Play();
    }

    public void OnSubmit(BaseEventData eventData) => Play();
}
