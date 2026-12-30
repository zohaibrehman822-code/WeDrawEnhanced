using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Updates only scene-authored Settings controls; layout and sprites are authored in Edit Mode.</summary>
[DisallowMultipleComponent]
public sealed class SettingsPanelView : MonoBehaviour
{
    [Serializable]
    public sealed class AudioRow
    {
        public Button button;
        public Image background;
        public Image speaker;
        public TMP_Text stateLabel;
    }

    [SerializeField] GameAudioMixer audioMixer;
    [SerializeField] AudioRow music, sound;
    [SerializeField] Sprite buttonOn, buttonOff, speakerOn, speakerOff;
    [SerializeField] Material buttonOnMaterial, buttonOffMaterial;

    void OnEnable()
    {
        if (audioMixer != null) audioMixer.SettingsChanged += Refresh;
        Refresh();
    }

    public void ToggleMusic()
    {
        if (audioMixer == null) return;
        if (audioMixer.MusicSilent) audioMixer.UnmuteMusic(); else audioMixer.MuteMusic();
        audioMixer.SaveSettings();
    }

    public void ToggleSound()
    {
        if (audioMixer == null) return;
        if (audioMixer.SfxSilent) audioMixer.UnmuteSfx(); else audioMixer.MuteSfx();
        audioMixer.SaveSettings();
    }

    public void Refresh()
    {
        bool connected = audioMixer != null;
        Apply(music, connected, connected && !audioMixer.MusicSilent);
        Apply(sound, connected, connected && !audioMixer.SfxSilent);
    }

    void Apply(AudioRow row, bool connected, bool enabled)
    {
        if (row == null) return;
        if (row.button != null) row.button.interactable = connected;
        if (row.background != null) row.background.sprite = enabled ? buttonOn : buttonOff;
        if (row.background != null && buttonOnMaterial != null && buttonOffMaterial != null)
            row.background.material = enabled ? buttonOnMaterial : buttonOffMaterial;
        if (row.speaker != null) row.speaker.sprite = enabled ? speakerOn : speakerOff;
        if (row.stateLabel != null) row.stateLabel.text = enabled ? "ON" : "OFF";
    }

    void OnDisable()
    {
        if (audioMixer == null) return;
        audioMixer.SettingsChanged -= Refresh;
        audioMixer.SaveSettings();
    }
}
