# Current Project State

Memory initialized: YES
Active project: M:/FunsolUnity/WeDrawEnhanced (explicit user choice; chat workspace is older WeDraw2.0).
Last updated: 2026-12-17

## Current Goal / Resume
- Latest request COMPLETE: reverted saved-color thumbnails, colorable full-board background and enlarged first10 artwork at user request. Pre-task approved fruit-v2 setup restored; static cards/original sizes/background behavior remain.
- Explicit user approval received; no pending approval remains for these ten. Vegetables11-20/other pictures/Mode3 unchanged.
- Read .ai/PAINT_FILL_GUIDE.md for the current mixed-art implementation and future changes.
- Restored exact pre-task SampleScene2 and five existing scripts from Temp/restore/FruitBackgroundThumbs. New task-only scripts/BoardData archived outside Assets at Temp/FruitBackgroundThumbs/undone-implementation. Play stopped; restored scene reloaded clean and both bridges reference fruit-v2 data. No new compiler errors. Original Splash scene restored. No commit/push requested.

## Current Paint / Color Fill Artwork
- Shared engine covers20 pictures. First10 use Assets/WeDrawColoring/FruitsV2; vegetables11-20 retain SimpleArt.
- Approved Source PNGs are byte-identical to ArtPreviews/FruitsV2. Art approval artifacts/prompts remain preserved.
- ApprovedInk shader/material renders white paper transparent without editing source pixels; materials saved on20 outlines and20 thumbnails.
- Fruit outlines use max1024 sprites; region maps max512. Original NewUI/simple fruit/first-five assets and all old saves retained.
- Fruit regions: Apple3, Banana3, Cherry3, Grapes8, Mango2, Orange6, Pear2, Guava3, Strawberry3, Pineapple11 (44).
- Vegetables keep25 regions, so configured20 now have69. Small decorative white pockets are not child touch/completion targets.
- New fruit-v2-<object> IDs isolate approved artwork progress from simple-v1 and older wdcolor/dat saves; Paint/Fill remain separate.
- Existing WeDraw.Coloring engine retains region-locked Paint, tap/ripple Fill, five effects, eraser, Undo, size/audio/blockers and held-finger autosave.
- No runtime UI creation or latest runtime engine changes. Scene still uses original two bridges with20 Pictures/input refs each.
- WeDrawApprovedFruitSetup.Build targets first10 only. Existing SimpleTwenty Build redirects to it while approved sources exist, avoiding old-art reversion.
- No layout, component hierarchy, button callback, control/board positioning, audio or Mode3 changes in latest task.
- Do not restore SDK imports/discarded ChildColoringSurface. Earlier SimpleArt20 task is historical context.

## Latest Coloring Verification
-20 approved-fruit combinations passed region/no-leak, five effects, erase/Undo and actual selection/pointer/control checks.
- All20 restored exact full RGBA hashes after Play restart. Boundary snapping/capture/second finger/held autosave/popup resume passed.
-20 thumbnail aspect/fit checks passed. Native2560x1440 Apple fill and fruit selector inspected; ApprovedInk supported with zero shader messages.
- All10 approved-source hashes exact.13 old save hashes unchanged;20 test files archived, original prefs/runInBackground restored.
- Final scene diff:60 scoped existing input/Image reference blocks; zero added/removed blocks, RectTransform or callback changes.
- GlobalObjectId scope confirmed only approved fruit input/outline/thumbnail refs. Incidental decor float rounding restored.
- Scene saved/clean, menu active and boards inactive at cleanup. No physical-device/player build test.
- Existing unrelated ReferenceFillImageManager startup/empty JSON issues remain; no new compiler/engine/shader errors.
- Latest backup Temp/restore/ApprovedFruitsV2; results/captures Temp/ApprovedFruitsV2. Prior SimpleTwenty/FirstFive evidence preserved.

## Focused Memory
- .ai/PAINT_FILL_GUIDE.md: current twenty-picture architecture, artwork, wiring, saves and safe extension workflow.
- .ai/KIDS_COLORING_SCRIPTS.md and DRAWING_AI_HANDOFF.md: historical reference review; original imported scripts/SDK errors are no longer current.
- .ai/UI_GUIDELINES.md: approved existing/future UI workflow, aspect/anchor/animation constraints.
- .ai/UI_SETUP.md: saved hierarchy, main menu, picture selection and Splash details.
- .ai/ALPHABETS_GUIDE.md: primary A-Z lesson flows/rewards/scripts/Inspector slots.
- .ai/NUMBERS_GUIDE.md: primary1-10 tracing/counting rewards and authoring reference.
- .ai/MAP.md: module paths. Git contains longer change history.

## Saved UI / Navigation
- Landscape phones; preserve art aspect, uniform centered reference composition and existing callbacks/animations. All UI scene-authored.
- Main menu: Canvas Alphabet Selection/MainMenuPanel; 2560x1440 Expand, original nine buttons.
- FooterActions preserves legacy normalized coordinates because Animator writes anchoredPosition.y=0. Do not flatten anchors without reviewing animation.
- Settings/Privacy stay under old Canvas, nested sorting overrides101/102.
- Picture selections under Canvas GuideMode Drawing Panel: DrawingModeFruitsPanel, ImageFillModeMainPanel, Mode3FruitsPanel.
- They retain44 buttons each and category routes. AlphabetBoardLayout fits1600x900; sliced Boardd-1-Responsive preserves frame corners; centered4-4-2 grid.
- Their prior native1280x720/2560x1440/2340x1080 layout/control checks passed. No UI placement changed during coloring integration.
- SampleScene2 startup LoadingPanel removed; GameManager null guards retained. LoadingDrawing is a separate existing picture transition.
- Splash scene index0 -> SampleScene2 index1. Canvas Splash/LoadingScreen reference2560x1440; SplashLoadingController duration defaults3 seconds, async preparation/timer both gate activation.
- Existing DOTweenSettings edits retained.

## Guided Lessons
- Mode4 menu entry opens Canvas Alphabet Selection/GuidedCategoryPanel -> alphabet/number selections.
- Shared alphabet board: Canvas GuideMode Drawing Panel/Mode4DrawingPanel. Number board: same Canvas/NumberDrawingPanel.
- All26 uppercase lessons and numbers1-10 already implemented; data/assets/audio unchanged by coloring work.
- Guide Canvas2560x1440; uniformly fitted1600x900 content, aspect-covered background. No runtime UI creation.
- Opening thumb demonstration adds no ink/reward; per-lesson Demo Speed. Filled glyph moves left beside reward; five balloons on every completion.
- Celebration Sound plays before lesson Completion Voice; reward taps replay Completion Voice/Object Tap Voice fallback. Rewrite/navigation cancel audio/animations.
- Lesson assets hold Reward Picture/Word, Completion Voice, Object Tap Voice and Demo Speed.
- Number rewards use ten saved CountingPicture slots; 1 restores the original single Apple. Selection has ten buttons in5x2.
- Approved flows/artwork exceptions, closed-loop guards, latest guided native tests and authoring menus are in ALPHABETS_GUIDE/NUMBERS_GUIDE.
