# Active Task
Status: COMPLETE - Mode2 Next completion routing

Objective: Next opens animated Complete only when the entire picture including BG is filled; otherwise returns to picture selection.

Files:
- Assets/Scripts/WeDrawColoring/ColoringSurface.cs: all colorable cells need nonzero alpha including BG; ink excluded.
- Assets/Scripts/ImageFill/ImageFillManager.cs: current coverage API and conservative legacy fallback.
- Assets/Scripts/UI/LevelCompleteEntry.cs: Fill-specific gate and original selection navigation.
- Assets/Scripts/UI/LevelCompletePanel.cs: confetti null guards.
- Assets/Scenes/SampleScene2.unity: missing stripped-prefab confetti component repaired;11 added lines,all original blocks unchanged.

Verification:
- 272 coverage/persistence checks across40 pictures;63 existing save files unchanged.
- 46 isolated Play checks using real Next callback/animations: blank/missing BG/erased/cleared returns to selection; complete/Undo opens Complete. Replay,preview,duplicate taps and panel Next preserved;paused-time animations pass.
- Scripts compile;confetti persisted after reload;QA scene removed;Splash/Edit Mode restored.
- Existing unrelated importer edits preserved. No layout/anchoring/picture/callback changes.
- Pre-existing Console empty-JSON and URP global-settings errors remain;no task compile errors.
- No physical-device/full manual artwork test.

Evidence: Temp/FillNext/play-verification.json,coverage-verification.json,scene-scope.json (ephemeral).
Next: user can exercise Mode2 fill and Next in game.
