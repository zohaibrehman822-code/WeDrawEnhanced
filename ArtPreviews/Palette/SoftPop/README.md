# Selected colour — 1.1× soft pop complete

Paint, Color Fill and Drawing retain the approved matte palette. Only the selected swatch scales to 1.1× with a restrained 0.24-second DOTween OutBack pop (overshoot 0.5). Gold ring and tick scale with it. The previous swatch resets immediately to its cached authored scale; other swatches stay still. There is no idle scale loop.

`SatinPaletteSelection` exposes selected scale, animate toggle, duration and overshoot. Its own tween is killed on replacement/disable/destroy and baseline scales are restored; pop uses unscaled time. Original colour callbacks and backend semantics remain unchanged.

The original entrance controller and selection initially targeted the same 75 transforms. `WeDrawPaletteMotionSetup` now authors 75 `PaletteEntrance_XX` wrappers in Edit Mode and retargets only each existing entrance Piece's rect. Each wrapper retains the original anchors, pivot, size, pose, sibling location and movement path. Original colour buttons fit inside these wrappers and own selection scale; original CanvasGroup fade references remain intact. No UI is generated at runtime. The satin palette authoring utility also ensures this separation on reapply.

Verification passed:

- 27,925 isolated Play checks: original RGB callbacks across all 75 buttons and legacy/configured backends, duplicate colours, one marker, scale ratios, still unselected swatches, bounded intermediate pop frames, rapid changes, eraser, interrupted pop cleanup, reopen, paused time, stable UI count and actual opening/closing completion while selection remains 1.1×.
- 3,234 native visual checks, 300 center raycasts and 12 renders at 2560×1440, 1280×720, 2340×1080 and 1920×1440. Distinct opening/selection targets verified for all 75 swatches.
- Saved source reload verifies all 75 swatches have separate targets, baseline authored scales and hidden marker groups. Clean SampleScene2 reopened, Play stopped.
- Narrow scene changes from the pre-fix snapshot: 84 existing blocks changed, 150 new wrapper blocks, zero deletions. Unrelated Unity serialization drift excluded. Existing Image/RawImage and Button configuration unchanged.
- No palette compiler/runtime errors. Console contains an unrelated Unity Editor SearchDatabase empty-JSON startup exception; its stack contains no palette/gameplay code.

Temporary QA assets removed from Assets; source archived here. One-time baseline snapshots are in ignored `Temp/PaletteSoftPopRestore`. Full production painting/save flows and physical-device builds were not run.

After cleanup, Unity refresh was triggered but MCP timed out waiting for readiness; the follow-up Console ping was unavailable. Native Unity remains responsive. Functional checks and the clean saved reload above completed before cleanup.
