# Music / Gameplay mixer — implemented

`Assets/Sounds/Mixers/WeDrawAudio.mixer` has `Master` with two children:

| Group | Existing routed sources |
| --- | --- |
| BG Music | BackgroundMusic, PaintingModeMusic, ImageFillModeMusic, DrawingModeMusic |
| Gameplay SFX | Paint/Drawing brushing, reset/clear in three modes, fill/Bubble Pop, picture completion, drawing entry, letter/number selection, two reward effects and two reward voice sources |

Four music sources and 13 gameplay sources are routed in saved SampleScene2. Empty reward/selection sources retain their group when scripts later assign a clip or use PlayOneShot. Unused audio files are not activated or reassigned. Splash has no AudioSources and was not changed. Original clip files, source gains (including music .467 and reward .8), loops, trigger actions and drawing/UI behavior are preserved.

`GameAudioMixer` is authored on the existing SoundManager. `MusicVolume` and `SfxVolume` are independent exposed faders (0dB defaults). Linear 0–1 controls convert to decibels; zero/mute uses -80dB. Muting retains the channel's stored volume and does not stop playback. Unmuting a zero-volume channel restores its last nonzero level. Volumes and mute states persist independently using `WeDraw.Audio.{Music,SFX}.{Volume,Muted,LastVolume}`. SetFloat runs in Start, ahead of existing music startup. Main BG source autoplay is disabled so saved mute is applied before its existing manager starts playback; other triggers remain unchanged.

Settings design/UI is deliberately deferred. No buttons or sliders were added. The old Music UI and BackgroundSoundManager public method names still work through the Music group; unconfigured legacy scenes keep the previous fallback behavior. Letter/number selection no longer reads the old Music slider; it keeps its selectionVolume and follows Gameplay SFX.

Future Settings wiring: assign the existing GameAudioMixer component and call:

- `SetMusicVolume(float)`, `SetSfxVolume(float)` for separate sliders.
- `MuteMusic()` / `UnmuteMusic()`, `MuteSfx()` / `UnmuteSfx()` or the bool setters for independent buttons/toggles.
- Read `MusicVolume`, `SfxVolume`, `MusicMuted`, `SfxMuted`, `MusicSilent`, `SfxSilent`; subscribe/unsubscribe to `SettingsChanged` and refresh UI without notifying slider callbacks.
- `SaveSettings()` may be called when Settings closes; saves also flush on pause, quit and controller destruction. Slider changes update PlayerPrefs memory without flushing every frame.

Edit Mode maintenance: `Tools > WeDraw > Configure Music and Gameplay Audio Mixer` from clean SampleScene2. Authoring is idempotent for the owned groups/parameters and keeps unique mixer-view faders. New sources should use the appropriate authored output group.

Validation: 92 isolated Play checks passed for both exposed parameters, independent volume/mute, last-volume restore, clamping/invalid values, linear-to-dB conversion, silent playback state, legacy Music buttons/slider, unchanged per-source gains, paused time, persistence and reload. Test preferences used a separate prefix and were removed; production drawings/preferences were not loaded by the fixture. Both mixer faders restored to 0dB after QA. Saved scene reload verifies all 17 routes, one configured backend, main BG startup ownership and decoupled letter/number selection. No runtime UI/source objects were created.

Scope: 21 existing scene blocks changed plus one new backend component. Unity also serialized one stripped transform reference for an already-existing prefab root; this is not a new UI object. Unrelated serializer changes were excluded. No full device build, acoustic mixing capture or complete interactive game flow was run. Console had unrelated Editor SearchDatabase empty-JSON / URP global-settings load entries during reload; no audio compiler/runtime failures in the isolated checks. Temporary QA assets were removed from Assets and archived here. One-time backups are in ignored Temp/AudioMixerRestore.
