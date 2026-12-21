# Loading screen sprites

Used by `Assets/Scenes/Splash.unity`, under `Canvas Splash/LoadingScreen`.
Reference composition:2560x1440. Existing CanvasScaler Expand retained.

## Sprite layers / animation targets

| File / sprite | Scene target | Suggested later motion |
| --- | --- | --- |
| Background.png / Background | LoadingScreen/Background | Keep as independently aspect-covering backdrop. |
| Logo.png / Logo | ReferenceContent/Logo/BlueShape | Animate the Logo parent: small breathing/float. |
| DecorAtlas.png / CloudLarge, CloudSmall | ReferenceContent/Clouds/* | Each cloud is independently movable/fadeable. |
| Rainbow.png / Rainbow | LoadingScreen/Rainbow | Main ribbon has mirrored left/right child extensions; move the parent gently. |
| DecorAtlas.png / CornerSplash | LoadingScreen/LeftPaint, RightPaint | Edge-anchored separate objects. RightPaint has a mirrored rest scale; preserve it. |
| Sparkle.png / Sparkle | ReferenceContent/Stars/* | Separate pulse/fade per star. |
| DecorAtlas.png / LoadingLabel | ReferenceContent/LoadingTitle | Independent caption scale/fade. |
| ProgressFrame.png / ProgressFrame | ReferenceContent/ProgressTrack | Static rim/empty track, separate from fill. |
| ProgressFill.png / ProgressFill | ProgressTrack/ProgressFill | Existing controller drives horizontal fillAmount. |

Seven PNG files contain ten named Sprite sub-assets. All foreground graphics have real alpha transparency. Sprite Editor data provider slices retain complete grouped artwork/shadows; PNG source pixels are unchanged. Percentage remains editable TMP text, driven by the original controller.

`LoadingScreenMotion` now animates the saved layers using DOTween. Inspector settings on Canvas Splash control entrance/idle/progress/shine/completion. Motion is subtle and unscaled; owned tweens stop and rest poses return on disable. Shine uses an authored filled Image/Mask and PictureTileShine overlay. No runtime UI hierarchy is created. No flattened full-screen mockup is used in the scene. Keep reference content fixed and uniformly scaled; background/edge decorations separately cover other landscape ratios. Intentional geometric progress-fill sizing is independent of illustration aspect fitting.

## Generation / source

Built-in Imagegen, based on the accepted `WE COLOUR / KIDS COLOURING` cyan/gold loading concept. Prompt set: isolated transparent branded logo; standalone glossy wavy rainbow;2x2 transparent cloud/cloud/splash/LOADING atlas; empty cyan bar frame/track; separate full golden fill; clean opaque blue/lavender gradient. Sparkle reuses the project's existing LoadingPage/Star-3-3.png.

Generated originals under `C:/Users/Zohaib/.codex/generated_images/01a289c5-09f9-7421-b470-5ff8d79eaf0e`:

- Logo:exec-14ee41ab-1265-42ec-a889-e8b8e39245bf.png
- Rainbow:exec-3d0b0b64-3d5b-4cb6-b852-9c028ce5d6bf.png
- DecorAtlas:exec-03e05385-6423-4558-9f1d-91d0ec8bc1ef.png
- ProgressFrame:exec-49e9fabd-2c89-436c-8614-b242b8a32c6a.png
- ProgressFill:exec-686c8fda-5102-4c50-9c61-dd3c20278323.png
- Background:exec-1eae3973-b10b-48d5-b736-c25ca4be167e.png

Current SplashLoadingController minimum timing stays8 seconds; progressFill/percentageText reference the original saved UI objects. Its optional motion hook smooths actual progress, then shows100% and softly pulses. The existing splash Canvas temporarily persists above the destination during Single-load activation. After the next scene's first frame/layout, the splash fades away/.25s and its retained root is destroyed. This avoids fading into an empty activation frame. Async preparation/build order are unchanged. Disabling/unassigning motion retains the original immediate progress UI and one-frame activation fallback.
