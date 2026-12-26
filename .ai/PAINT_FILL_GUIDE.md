# Paint and Color Fill — Current Setup

Project: M:/FunsolUnity/WeDrawEnhanced
Scene: Assets/Scenes/SampleScene2.unity
Updated: 2026-12-19

## Scope
- Shared coloring engine covers pictures1-40.
- Pictures1-10: approved refined fruits with larger full-paper boards and small-region coloring.
- Pictures11-20: accepted VegetablesV2, versioned full-board maps under Assets/WeDrawColoring/VegetablesV2/BoardsV1. Sources byte-identical to ArtPreviews/VegetablesV2.141 regions:108 main,23 optional small,10 optional backgrounds. All enclosed white components retained; >=120px interiors count for completion. Same approved ink material and88%/92% art fit as fruit boards.
- Third Drawing mode retains its original free-drawing engine. Third-mode UI now lives at Canvas GuideMode Drawing Panel/Mode3Panel/ReferenceContent/BoardReference: original previews in separate card, original free-drawing RawImages inside per-picture rounded masks. Do not apply coloring artwork Align to third mode.
- Selection thumbnails are normal static outlines. User explicitly removed saved-color thumbnails.
- No runtime UI/GameObject creation; original controls, audio, frames and navigation remain.

## Sea Creatures21–30
- User-approved ArtPreviews/SeaCreatures/v1 finals copied byte-identically into Assets/WeDrawColoring/SeaCreaturesV1/Sources. Crab,Fish,Jellyfish,Octopus,Shark,Small Fish,Starfish,Stingray,Turtle,Whale.
- BoardsV1 maps768x591, same88%/92% aspect fit/ApprovedInk/3px line ownership. 101 regions: 72 required,19 small optional,10 exterior backgrounds.
- Save IDs sea-board-v1-<id>, previousArtwork=null. Earlier incompatible legacy dat files remain unchanged; new silhouettes start fresh Paint/Fill progress. Mode3 canvas/progress remains unchanged.
- WeDrawSeaCreatureBoardSetup.Build configures clean open SampleScene2; existing maps reused without rebaking. Uses PictureSelectionButtonMotion.m_OnClick for slot lookup. Do not rerun old vegetable tool: its20-only bridge guard and Button event lookup predate this setup.
- Both bridges now30 inputs, normalized sea target scale;40 existing RawImage configs/previous20 inputs retained.30 static thumbnails and10 Mode3 previews updated. No runtime UI creation or production engine changes.
- Verification/evidence: Temp/SeaCreatures/report.json,layout-report.json,15 native renders.1203 board+273 selector checks, all region/mode isolation/Undo/Redo/eraser/all brushes. Final source refs reloaded. All3 original save hashes unchanged; no Play/device build.

## Animals31–40
- Approved ArtPreviews/Animals/v1 finals copied byte-identically to Assets/WeDrawColoring/AnimalsV1/Sources. Original graph object at35 is Giraffe; names/index callbacks unchanged.
- BoardsV1:146 regions (127 required,9 small optional,10 backgrounds),768x591 maps and same aspect-preserving88%/92% art fit/ApprovedInk. All enclosed white components retained.
- IDs animal-board-v1-<id>, previousArtwork=null. New silhouettes start fresh Paint/Fill progress; incompatible old legacy dat files remain untouched. Mode3 canvas/progress unchanged.
- WeDrawAnimalBoardSetup.Build handles clean open SampleScene2 with30/40 bridge refs; adds animal slots only. Old sea helper has20/30-only guard, vegetable helper20-only; do not rerun blindly after40.
- Scene:30 thumbnails/20 inputs+meshes/10 Mode3 previews, normalized animal target magnification; no new GameObjects, no runtime engine changes. All previous30 inputs, RawImages and events unchanged.
- Verification: Temp/Animals/report.json,layout-report.json,validation-result.json,final-verification.json;1523 native board+273 selector checks,15 corrected renders. Capture fixture respects disabled old layouts. All5 original artwork save hashes unchanged. No Play/device build.

## Artwork / Region Data
- Approved PNGs: Assets/WeDrawColoring/FruitsV2/Sources/01-apple.png through10-pineapple.png.
- They remain byte-identical to ArtPreviews/FruitsV2; do not regenerate or overwrite without approval.
- ApprovedInk.shader/material renders white source paper transparent; original black lines and seeds remain black.
- Current data: Assets/WeDrawColoring/FruitsV2/BoardsV1/<id>.asset and <id>_Regions.png.
- Full-board maps768x591; artwork uniformly fits88% width/92% height within the existing paper.
- All enclosed white components are colorable, including small stems/gaps. Exterior white connects to one BG region.
- IDs of previous main regions are retained. New small IDs are appended; bake rejects merged/missing main regions.
- Ink-only3px ownership bleed covers antialias edges without joining white regions.
- Total70 regions:44 original main,16 additional small,10 exterior BG.
- Counts including BG: Apple5, Banana4, Cherry5, Grapes15, Mango4, Orange8, Pear3, Guava6, Strawberry4, Pineapple16.
- completionRegions lists original main IDs. Small areas/BG are optional, preserving the earlier completion flow.
- Old FruitsV2/Data and AppleBoard data, SimpleArt and original NewUI assets remain intact.

## Scene Wiring / Resizing
- Paint: Canvas Alphabet Selection/DrawingPanel/PaintReference/DrawingManager (approved cyan UI, reference2560x1440; see UI_SETUP.md). Fill: Canvas GuideMode Drawing Panel/FillModePanel/ReferenceContent/BoardReference/FillImageManager.
- Both retain their original ColoringModeBridge and40 picture/input references. Paint original Drawings and White now live under PaintReference/BG/RoundedPaperContent (scene-authored sliced Image/Mask); original world rectangles/object references unchanged. GlossFrame renders above masked content. Fill now matches approved Paint UI: original Drawings and paper Image under ReferenceContent/BoardReference/BG/RoundedPaperContent, same494.37x302.92 bounds, frame above. GuideMode Canvas scaler unchanged; fixed2560x1440 composition uniformly fits through existing layout. Existing unwired Fill size slider is visual-only.
- First40 inputs reference versioned board data, existing paper Paint Bounds and a scene-authored ColoringBoardMesh on the original RawImage.
- ColoringPictureInput aligns ink to the full paper and centers/fits the outline after layout changes.
- ColoringBoardMesh remaps a3x3 quad grid: central art keeps its source aspect while exterior background fills the paper.
- Pointer coordinates use the inverse of the same mapping. Brush sizing uses the canonical illustration scale.
- Closing restores original ink texture/material/rectangle and disables the effect.
- All40 Paint/Fill pictures now use configured region boards.
- Vegetables11–20 use new static selection sprites in all3 selectors; separate WhitePaper backing,materials,rectangles and callbacks retained. Mode3 reference sprites updated at the same slots; free drawing texture unchanged. No SavedArtwork or saved-preview components.

## Runtime / Controls
- ColoringPicture: source/map/save ID, artwork UV, previousArtwork and optional completionRegions.
- ColoringSurface: Color32 buffer, interpolated region-locked Paint, tap/ripple Fill and delta Undo/Redo.
- ColoringPictureInput: pointer capture, layout tracking and screen-to-canonical mapping.
- ColoringBoardMesh: aspect-preserving full-paper rendering; creates no UI objects.
- ColoringModeBridge: original controller/tool/size/color/audio/blocker routing and completion tracking.
- ColoringProgressStore: separate mode files, detached snapshots, serial background writes and flush.
- FillGlitter: existing Crayon/glitter style.
- Five effects: Solid, Crayon, Spray, Marker, Pencil. Eraser clears color; existing Refresh invokes Undo.
- Held-finger autosave does not end the stroke. Blockers suspend capture and allow resume.
- Black ink is decorative; visible enclosed white areas and BG are independently colorable.

## Saves / Migration
- Current IDs: fruit-board-v1-apple, banana, cherry, grapes, mango, orange, pear, guava, strawberry, pineapple.
- Files: persistentDataPath/WeDrawColoring/Paint|ColorFill/<saveId>.wdcolor.
- New Apple previousArtwork points to AppleBoard/apple.asset (apple-board-v1), which points to fruit-v2-apple.
- Other new fruits point to their fruit-v2 data.
- Bounded previousArtwork chain loads old colors in memory when the new version has no save.
- Art UV reprojection preserves fruit marks; piecewise BG mapping preserves prior Apple background independently.
- Original files are never migrated in place/deleted. Newly available small areas start blank where no old color existed.
- Vegetables use vegetable-board-v1-<id> IDs, each previousArtwork points to SimpleArt/Data/<id>.asset. Legacy dat/simple-v1/all earlier wdcolor files remain safe. Existing migration reprojects prior colors; changed geometry cannot promise identical semantic region placement.
- Undo history is session-only. New geometry revisions must use new IDs/assets rather than silently rebaking live save layouts.

## Editor Authoring
- WeDrawVegetableBoardSetup.Build configures only accepted vegetable slots11–20/all3 selectors/Mode3 previews. It preserves existing versioned maps and audits original Button/RawImage settings. Native3-size isolated evidence Temp/VegetablesV2; scene/save-byte backup Temp/restore/VegetablesV2.372 Button blocks/121 RawImages/39 persistent files identical; scope140 existing blocks/20 meshes added,zero deletions.60 board fits/180 UV/30 previews/90 thumbnail fits passed. In-memory all-region Paint/Fill/Undo/Redo/eraser checks; no live Play strokes or device build.
- WeDrawFruitBoardSetup.Build (Tools/WeDraw/Configure First Ten Fruit Boards) reuses existing board data and configures only first10.
- WeDrawAppleBoardSetup delegates to it once BoardsV1 exists.
- ApprovedFruitSetup reapplies Apple/Fruit boards after its original art setup; SimpleTwenty/FirstFive menus route through approved art.
- Never restore removed saved-thumbnail builders.
- Do not change approved source art or existing regions during a routine rerun.
- For new art/geometry, version the data/save ID, deliberately bake, audit missing/merged regions and test small regions/BG at multiple ratios.
- Existing SimpleTwenty.RefreshMasks affects SimpleArt, not these fruit boards.

## Verification / Evidence
- Temp/FruitBoards/maps.json: region audit.
- regions.json:140 region/mode isolation and Undo cases, including32 small-region cases.
- tools.json:200 smallest/BG brush/mode effects, erase and Undo checks.
- ui.json:60 actual selection/raycast/pointer/held-autosave/Undo/fit/reopen checks at2560x1440,1280x720,2960x1440.
- restart.json:20 isolated files restored exact RGBA after Play restart. migration.json:20 old-art/BG migration cases.
- Wide Grapes/Pineapple captures and20 additional full ink/paper world-quad/art-aspect checks passed.
- Eight pre-task saves and10 source PNG hashes unchanged. User's new Mango/Strawberry ColorFill progress preserved;78 test files archived.
- Scene scope:60 authorized existing blocks changed,18 authored mesh effects added; zero unexpected changes/removals/saved thumbnails.
- Scene saved clean; Play stopped and original prefs/Game view/runInBackground restored.
- No new compiler/coloring errors. Existing unrelated ReferenceFillImageManager startup/empty JSON issues remain.
- No physical-device/player build/profiler test. Earlier backup/evidence folders are historical.

## Final verification after viewport anchoring/shared brushes
See .ai/PAINT_FILL_QA.md: core checks passed across3 landscape sizes, including60 exact save reopens and60 restart comparisons. Remaining finding is minor Paint Spray same-path eraser fringe; no game fix yet. User saves/art/scene unchanged.





## Visible ripple / stencil synchronization
- First20 already commit region pixels thenreveal via ColoringSurface's existing ripple material. UnderRoundedPaperContent Mask,Unity caches a stencil copy;only changing thebase radius leaves renderedradius10. ColoringPictureInput.LateUpdate now calls FillRipplePresentation.SyncMask for _PreviousTex,_Center,_Radius,_Aspect only. NeverCopyPropertiesFromMaterial:that would overwrite stencil state.
- Legacy21-40 uses FillRipplePresentation fromImageFillManager:previouspixel snapshot,tapUV origin,.55s unscaled reveal. Region/brush writes andsave/Undo remain original;Undo ends reveal,disable/reinit/destroy disposes/restores material. Ripple duration exposed onlegacy manager.
-20 isolated rendered assertions passed with actualMask,progressive pixels,0 mask overflow,Undo/erase/pause/cleanup. No user progress writes/device/fullproduction orlegacy-save flow test. Evidence Temp/FillRipple,backup Temp/restore/FillRipple. No scene/art/data/shader edits.
