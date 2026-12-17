# Paint / Color Fill — Reference Gap Review

Date:2026-12-16
Status: READ-ONLY REVIEW COMPLETE
Scope: fully polish existing first10; no new pictures/features implemented in this review.

## Evidence
- Historical reference: .ai/KIDS_COLORING_SCRIPTS.md and DRAWING_AI_HANDOFF.md.
- User removed the imported scripts; original folder is absent. Reference claims rely on the earlier source review/handoff.
- Current source checked: WeDrawColoring Surface/Input/Bridge/ProgressStore and legacy screenshot methods.
- Current setup: .ai/PAINT_FILL_GUIDE.md. Approved fruit art/UI/runtime were untouched.

## Present Core
- Region-locked interpolated Paint, tap Fill/ripple, boundary snapping and one captured pointer.
- Original five effects, erase, Undo, size/color controls, blockers, auto-save and pause/quit flush.
- Redo exists in ColoringSurface, but is not exposed by the bridge/visible UI.
- Saved artwork pixels persist; history stays in memory (same reference contract).
- Separate mode saves are intentional user choice; reference shares a picture's PersistenceId across both modes.

## Meaningful Gaps Versus Reference
- Coverage/completion: reference per-region target defaults95%, checked across all required regions.
  Current Fill visited tracking considers a region colored if it has any alpha; Spray/Pencil can count without full coverage.
  Paint has no per-region coverage/overall completion detector in this engine.
- Presentation: dedicated Paint/Fill Finish/Next/completion reward/celebration flow is not wired like the reference.
  Do not confuse this with already-implemented Mode4 guided-letter/number rewards.
- Redo: backend present, no visible Redo control.
- Pinch zoom/pan and gesture-aware painting cancellation are absent from current first-ten input.
- Guidance: existing legacy first-time panel remains; reference colored hints, idle/wrong-tap guidance and next-step prompts are not ported.
- Selection progress: current cards show static outlines, not saved coloring thumbnails/completion marks.
- Gallery/export: reference saved-art gallery/composition/download/share flow is not integrated with the new engine.
  Legacy full-screen screenshot methods exist; do not claim the entire project has no export function.
- Brush library: reference has Gradient/Pattern/Stamp/SpritePattern in addition to other styles.
  Current deliberately preserves existing Solid/Crayon/Marker/Spray/Pencil; tap Crayon retains glitter.
- Feedback: reference has event-driven progress/undo effects, brush indicators, optional haptics/mascots/particles beyond current basic sound/brush selection.
- Runtime performance: maps here are pre-baked; filling is main-thread managed loops.
  Reference includes Burst/Jobs fill and a bounded/low-memory-aware cache. Background saving already exists here.
- Editor workflow: reference has a setup window/catalog connecting both modes/Gallery; current targeted authoring helpers cover the configured collection.

## Optional Reference Systems
Timers, coin rewards, paid revive, brush unlocks/IAP, ads and analytics belong to the larger reference framework.
They are not required to finish the current first-ten coloring experience and were not authorized for integration.

## Suggested Priority (not implemented)
1. Define proper Paint/Fill coverage and correct completion semantics.
2. Add shared first-ten completion presentation with Retry/Next, then Redo and clear/reset confirmation.
3. Add saved-coloring thumbnails and helpful hints; consider zoom/pan if actual touch testing needs it.
4. Profile on target phones before adopting Burst/cache changes.
