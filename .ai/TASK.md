# Active Task
Status: COMPLETE

## Objective
Apply approved guided-tracing concept to BOTH existing Mode4DrawingPanel and NumberDrawingPanel; preserve all original alphabets,numbers,tracing/reward functions and fit inside new board across screen sizes.

## Implementation
- Existing roots remain Canvas GuideMode Drawing Panel. Corrected root centering/uniform layout using existing AlphabetBoardLayout; original1600x900 Content and600x600 glyph/clip/ink coordinate frame unchanged.
- Same BG,transparent cyan frame/plain white rounded paper; original number white backgrounds blend without editing PNGs.
- New gold Back/Reset,TRACE THE LETTER/NUMBER headers,dynamic instruction tray. Original completion Rewrite/Next skinned; timings/actions/counting objects unchanged.
- Display-only stroke indicator dock shifts source fixed -337 position into board. New tray appended to existing reward.tracingDetails for completion-hide/Rewrite-show; no script change.
-6 PNGs in Assets/Mode4/sprites/GuidedDrawing,4 generated and2 copied existing art. Board1250x650 legacy,paper1230.6x630.6.

## Verification
- Native2560x1440/1280x720/2340x1080:108 glyph fits,1035 actual controller pointer mappings,12 active-control hits/bounds; all original36 glyph/clip refs retained.
- Isolated Play clones A/10: original opening demo no ink,Reset,3/2 genuine pointer-path strokes,completion/rewards and Rewrite passed. Completion controls60 viewport-bound checks across3 sizes; native completion previews inspected. Live user progress untouched.
- Auto-review rejected live-session stroke testing because progress/reward could mutate; used isolated clones with external selection refs cleared. No workaround against live-session restriction.
- Completion Play-clone raycast-center checks were unreliable due Editor camera/display coordinates; do not claim completion hit coverage. Existing callbacks intact and direct Rewrite tested.
-20 original Button blocks and8 gameplay configs identical; template/clip objects unchanged. Reward config only new decorative tray reference. Scope54 old blocks changed,22 added,zero deletions/unrelated changes.
- All200 original lesson dependencies tracked/Git-unchanged. No code changes. Saved clean,Play stopped. Console known ReferenceFillImageManager error plus unrelated DualShock input throughput error; no project compilation change.

## Evidence / next
- Temp/GuidedDrawingUI: native tracing/completion captures,render-results,isolated-play-results,final-results,dependency paths.
- Temp/restore/GuidedDrawingUI/SampleScene2.unity: current HEAD baseline reconstructed after Unity restart cleared original Temp backup. No original pre-restart hash file remains; Git verification covers200 dependencies.
- User review next; no physical-device/build test or commit requested.
