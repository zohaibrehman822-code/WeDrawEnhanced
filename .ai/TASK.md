# Active Task
Status: COMPLETE — PREMIUM LEVEL COMPLETE TRANSITIONS

## Result
- LevelCompletePanel.cs now owns unscaled DOTween opening/closing and tap sequences; all motion is Inspector configurable.
- Opening .78s: card soft scale/rise/fade, title/subtitle then drawing slot, Replay/Next/Close stagger. No idle movement.
- Tap squash/release .17s, then reverse stagger exit .345s (total .515). Replay/Close return to the same drawing. Next hides preview before the original selector navigation; backdrop stays opaque until the source hides, then fades .22s.
- Competing taps blocked, interrupted transitions killed, authored transforms/CanvasGroup alpha restored. AutoKill explicit. Existing adaptive frame, live colours, Undo, confetti and callbacks preserved. No runtime UI creation.

## Files / scope
- Assets/Scripts/UI/LevelCompletePanel.cs
- Assets/Scenes/SampleScene2.unity: 6 existing piece GO component lists +panel controller; 6 CanvasGroup blocks added. All old Rect/Image/Button-event/gameplay blocks identical to task-start backup.
- Pieces: LevelCompleteTitle, GreatColouring, ArtworkFrameSlot, ReplayButton, NextButton, CloseButton.

## Verification
- 523 isolated Play assertions passed: both mode entry types, staged alpha/pose timing, squash, rapid taps, Replay pixels/input, deferred navigation once, interruption/lifecycle, animation/tap toggles, Inspector timing changes.
- Native final poses/frame containment verified at2560x1440/1280x720/2340x1080/2048x1536. Test uses synthetic live blue texture, not user artwork.
- Actual realtime timeScale0 smoke was interrupted when Play stopped and active scene became Splash; not a pass. Independent update is configured in production sequences.
- No player progress writes; fake managers disabled, isolated scene/proxy routes used. No full production flow/device build.
- Source scene saved; QA helper/assets archived outside Assets under Temp/LevelCompleteMotion. Current Splash scene preserved, Play stopped,timeScale1.
- Evidence: Temp/LevelCompleteMotion/verification.txt,scope.json,Ready-*.png; Before.unity and previous controller backup.

## Next
- Await feedback. Preserve same-drawing Replay and selector Next semantics.
