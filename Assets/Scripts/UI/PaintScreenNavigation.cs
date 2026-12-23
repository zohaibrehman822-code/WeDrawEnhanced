using UnityEngine;

/// <summary>Retains the original navigation event and its order until the screen has exited.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(UnityEngine.UI.Button))]
public sealed class PaintScreenNavigation : MonoBehaviour
{
    [SerializeField] PaintScreenAnimationController controller;
    [SerializeField] UnityEngine.UI.Button.ButtonClickedEvent m_OnClick = new UnityEngine.UI.Button.ButtonClickedEvent();
    public void Click()
    {
        if (controller != null && controller.isActiveAndEnabled) controller.Close(m_OnClick.Invoke);
        else m_OnClick.Invoke();
    }
}
