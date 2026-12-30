using System;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>Independent mixer controls for existing authored sources. No UI or audio is created.</summary>
[DefaultExecutionOrder(-500)]
[DisallowMultipleComponent]
public sealed class GameAudioMixer : MonoBehaviour
{
    public const string MusicParameter = "MusicVolume";
    public const string SfxParameter = "SfxVolume";
    public const float SilentDecibels = -80f;

    [SerializeField] AudioMixer mixer;
    [SerializeField] string preferencesPrefix = "WeDraw.Audio";
    [SerializeField, Range(0f, 1f)] float musicVolume = 1f;
    [SerializeField, Range(0f, 1f)] float sfxVolume = 1f;
    [SerializeField] bool musicMuted, sfxMuted;
    float lastMusicVolume = 1f, lastSfxVolume = 1f;
    bool loaded, started, preferencesDirty;

    public AudioMixer Mixer => mixer;
    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;
    public bool MusicMuted => musicMuted;
    public bool SfxMuted => sfxMuted;
    public bool MusicSilent => musicMuted || musicVolume <= .0001f;
    public bool SfxSilent => sfxMuted || sfxVolume <= .0001f;
    public bool IsInitialized { get; private set; }
    public event Action SettingsChanged;

    void Awake() { LoadSettings(); }
    void Start() { Initialize(); }
    void OnEnable() { if (started) Apply(); }

    // AudioMixer.SetFloat is deliberately applied in Start (not Awake/OnEnable initialization).
    public void Initialize()
    {
        if (started) return;
        LoadSettings(); started = true; Apply();
    }

    string Key(string suffix) => preferencesPrefix + "." + suffix;
    static float SafeVolume(float value, float fallback = 1f)
    {
        return float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Clamp01(value);
    }
    public static float ToDecibels(float volume, bool muted = false)
    {
        volume = SafeVolume(volume);
        return muted || volume <= .0001f ? SilentDecibels : Mathf.Max(SilentDecibels, 20f * Mathf.Log10(volume));
    }

    void LoadSettings()
    {
        if (loaded) return;
        musicVolume = SafeVolume(PlayerPrefs.GetFloat(Key("Music.Volume"), musicVolume));
        sfxVolume = SafeVolume(PlayerPrefs.GetFloat(Key("SFX.Volume"), sfxVolume));
        musicMuted = PlayerPrefs.GetInt(Key("Music.Muted"), musicMuted ? 1 : 0) != 0;
        sfxMuted = PlayerPrefs.GetInt(Key("SFX.Muted"), sfxMuted ? 1 : 0) != 0;
        lastMusicVolume = Mathf.Max(.0001f, SafeVolume(PlayerPrefs.GetFloat(Key("Music.LastVolume"), musicVolume > 0 ? musicVolume : 1f)));
        lastSfxVolume = Mathf.Max(.0001f, SafeVolume(PlayerPrefs.GetFloat(Key("SFX.LastVolume"), sfxVolume > 0 ? sfxVolume : 1f)));
        loaded = true;
    }

    void Apply()
    {
        IsInitialized = mixer != null && mixer.SetFloat(MusicParameter, ToDecibels(musicVolume, musicMuted));
        bool sfxApplied = mixer != null && mixer.SetFloat(SfxParameter, ToDecibels(sfxVolume, sfxMuted));
        IsInitialized &= sfxApplied;
        if (!IsInitialized) Debug.LogWarning("[GameAudioMixer] Assign the mixer with exposed MusicVolume and SfxVolume parameters.", this);
        SettingsChanged?.Invoke();
    }

    void Changed(bool music)
    {
        if (music)
        {
            PlayerPrefs.SetFloat(Key("Music.Volume"), musicVolume);
            PlayerPrefs.SetInt(Key("Music.Muted"), musicMuted ? 1 : 0);
            PlayerPrefs.SetFloat(Key("Music.LastVolume"), lastMusicVolume);
        }
        else
        {
            PlayerPrefs.SetFloat(Key("SFX.Volume"), sfxVolume);
            PlayerPrefs.SetInt(Key("SFX.Muted"), sfxMuted ? 1 : 0);
            PlayerPrefs.SetFloat(Key("SFX.LastVolume"), lastSfxVolume);
        }
        preferencesDirty = true;
        if (started) Apply(); else SettingsChanged?.Invoke();
    }

    public void SetMusicVolume(float volume)
    {
        LoadSettings(); volume = SafeVolume(volume, musicVolume);
        if (musicVolume == volume) return;
        musicVolume = volume; if (volume > 0f) lastMusicVolume = volume; Changed(true);
    }
    public void SetSfxVolume(float volume)
    {
        LoadSettings(); volume = SafeVolume(volume, sfxVolume);
        if (sfxVolume == volume) return;
        sfxVolume = volume; if (volume > 0f) lastSfxVolume = volume; Changed(false);
    }
    public void SetMusicMuted(bool muted)
    {
        LoadSettings();
        if (musicMuted == muted && (muted || musicVolume > 0f)) return;
        musicMuted = muted; if (!muted && musicVolume <= 0f) musicVolume = lastMusicVolume; Changed(true);
    }
    public void SetSfxMuted(bool muted)
    {
        LoadSettings();
        if (sfxMuted == muted && (muted || sfxVolume > 0f)) return;
        sfxMuted = muted; if (!muted && sfxVolume <= 0f) sfxVolume = lastSfxVolume; Changed(false);
    }
    public void MuteMusic() { SetMusicMuted(true); }
    public void UnmuteMusic() { SetMusicMuted(false); }
    public void MuteSfx() { SetSfxMuted(true); }
    public void UnmuteSfx() { SetSfxMuted(false); }
    public void SaveSettings()
    {
        if (!preferencesDirty) return;
        PlayerPrefs.Save(); preferencesDirty = false;
    }
    void OnApplicationPause(bool paused) { if (paused) SaveSettings(); }
    void OnApplicationQuit() { SaveSettings(); }
    void OnDestroy() { SaveSettings(); }
}
