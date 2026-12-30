# Approved Settings UI — applied

Saved in `Assets/Scenes/SampleScene2.unity` on the existing `Canvas Alphabet Selection/SettingOpenPanel`. Original panel identity, callers, nested Canvas sorting, original Close Button action and all other UI/gameplay/audio sources are retained. Old controls remain under an inactive `LegacySettingsContent` ancestor so legacy Music callbacks cannot make obsolete widgets visible.

Production sprites and text materials are in `Assets/Mode4/sprites/SettingsPanel`. `SettingsParts-v1.png` is a modular transparent atlas with 10 metadata slices (frame, title plaque, row strip, two medallions, close, two button backgrounds and two speaker states). `SettingsBackground-v1.png` is separate background artwork. Generated PNG bytes are unchanged; no screenshot is used as a baked panel. Atlas slicing trims margins using alpha analysis and preserves sprite IDs on reapply. Existing LiberationSans SDF is used for editable TMP title, Music/Sound and ON/OFF labels; no font/text-system replacement. Native typography differs from the painted preview font.

The existing viewport now stretches to its parent at unit scale. `PremiumContent` uses built-in FitInParent at16:9; all UI boxes are proportionally anchored inside it. Every illustrated element is Simple + PreserveAspect at uniform scale. Background uses aspect-preserving EnvelopeParent (decorative sky edges may crop on other ratios); panel controls remain fitted, uncropped and in the same relative positions. Existing2560x1440 Canvas Scaler/Expand settings and101 popup sorting are unchanged. No additional safe-area system was introduced; panel controls retain generous margins.

`SettingsPanelView` updates only saved Image sprites, TMP status and interactability. Authored persistent button actions call independent GameAudioMixer Music/SFX mute/unmute methods. Actual saved audio state drives the UI, including volume-zero restore; preview Music ON/Sound OFF is not forced on the player. Changes save on toggle/close. SettingsChanged subscription is removed on close; no runtime UI/source creation or continuous layout/animation script is added.

Verification:

-673 native visual assertions,18 button-center raycasts and6 renders at2560x1440,1280x720,2340x1080,1920x1440,2560x1600,1080x1920 passed. Mesh aspect, uniform scale, control clipping, normalized sprite positions, text bounds/glyphs and inactive legacy UI verified.
-454 isolated Play checks passed: independent toggle actions, matching colour/icon/ON-OFF states, rapid switches, zero-volume unmute, repeated reopen/subscription cleanup, paused time, unchanged button positions, saved state, original Close callback and stable UI object count.
- Saved normalized scene reload confirms original panel identity156308435, all sprite/backend references, original Close target,17 existing audio sources and clean stopped Editor state.4 direct original panel event references retained; animation-controller callers also remain untouched.
- Per-task scene scope16 existing blocks changed /77 authored UI blocks added /0 deleted. Existing Button callbacks, Canvas Scalers/sorting, audio sources/backend, brush/rendering/gameplay/navigation and unrelated UI serialization preserved. Prior uncommitted mixer work remains intact.
- QA fixture corrections: clone active parent Canvas instead of inactive nested popup Canvas; OFF text area slightly widened at unchanged center; report serializes Vector2 components directly. All final checks passed.

Temporary QA assets removed from Assets and archived here. Source backup in ignored `Temp/SettingsUIRestore`. No full production game/save flow, physical touchscreen, notch-device simulation or device build tested. Portrait is a layout test; the game's orientation setting remains unchanged.

Maintenance: `Tools > WeDraw > Apply Approved Music Sound Settings Panel` on clean SampleScene2. All widgets remain editable in hierarchy. See the native screenshots and reports here; `provenance.json` records generated sources/prompts. Source audio backend remains `GameAudioMixer` on SoundManager.
