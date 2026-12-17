# Paint and Color Fill — Current Artwork

Project: M:/FunsolUnity/WeDrawEnhanced
Scene: Assets/Scenes/SampleScene2.unity
Updated: 2026-12-17

## Current Scope
- User explicitly approved ArtPreviews/FruitsV2 and requested first10 in both Paint and Color Fill.
- Pictures1-10 now use those exact refined fruit drawings. Pictures11-20 retain the previous simple vegetables.
- Shared engine still covers1-20. Pictures21-40 and third Drawing mode remain legacy/unchanged.
- Existing board/palette/tools/audio/navigation/anchors are retained. No runtime UI/GameObject creation.

## Approved Fruits1-10
- Assets/WeDrawColoring/FruitsV2/Sources/01-apple.png through10-pineapple.png.
- All ten PNGs are byte-identical to the approved ArtPreviews/FruitsV2 versions; no regeneration/creative raster edits.
- GENERATION.md retains original built-in imagegen prompts and approval/implementation note.
- Sprite importer trims white padding using dark-ink bounds, one full-rect sprite, max1024, uncompressed, no mipmaps, bilinear.
- ApprovedInk.shader/ApprovedInk.mat renders the original white paper transparent using luminance; black contours/seeds/open detail remain visible over coloring.
- Material is saved on drawing outlines and matching thumbnails, so the scene references its shader for builds.
- Data/<id>.asset and <id>_Regions.png use new fruit-v2-<id> IDs. Region maps remain max512, independent of sharper outline resolution.
- Main coloring regions: Apple3, Banana3, Cherry3, Grapes8, Mango2, Orange6, Pear2, Guava3, Strawberry3, Pineapple11 (44 total).
- Small enclosed background/stem/rind gaps stay decorative, excluded from interaction/completion.
- Region acceptance: at least1800 pixels and interior distance14 on the bounded map. Main regions measured at least6729 pixels.
- Ownership extends2 pixels under existing black ink to remove white halos; no exterior-white expansion or cross-region writes.

## Vegetables11-20 / Preserved Assets
- Assets/WeDrawColoring/SimpleArt/Outlines and Data remain current for Broccoli, Capsicum, Carrot, Chilli, Corn, Eggplant, Lemon, Onion, Pea and Tomato.
- They retain simple-v1 IDs,512 outlines,1-4 regions each (25 total); current configured20 therefore have69 main regions.
- Old SimpleArt first-ten fruit assets, original NewUI files/importers, first-five data and all earlier artwork saves are preserved.
- All Mode3 selection/drawing artwork, pictures21-40 and vegetable scene references were unchanged by fruit approval implementation.

## Saved Wiring
- Paint: Canvas/DrawingPanel/DrawingManager. Fill: Canvas/FillModePanel/FillImageManager.
- Each has ColoringModeBridge with20 Pictures references, original Drawings targets, legacy controller/audio and blockers.
- Inputs: ColoringPictureInput on original targets1-20; Picture, Ink RawImage, Original Outline, Owner refs.
- pictures field uses FormerlySerializedAs(firstFive).
- Selectors: Canvas GuideMode Drawing Panel/DrawingModeFruitsPanel and ImageFillModeMainPanel.
- Existing Button IDs/callbacks untouched. First-ten thumbnails reference approved sources and ink material; thumbnails remain static outlines.
- Previous fixed-centered thumbnail fit (24x20 total card inset) and Preserve Aspect retained.
- Runtime ink aligns to displayed outline quad and restores original RawImage state on close.

## Engine / Controls
- Assets/Scripts/WeDrawColoring/ColoringPicture.cs: IDs/source sprite/maps/fill material and lazy nonserialized caches.
- ColoringSurface.cs: shared Color32 buffer, starting-region lock, interpolated stamps, tap/ripple, delta history.
- ColoringPictureInput.cs: uGUI pointer capture and coordinate conversion; first pointer isolated until release.
- ColoringModeBridge.cs: legacy callbacks, tool/color/size selections, blockers, audio and lifecycle.
- ColoringProgressStore.cs: immutable snapshots, separate mode files, serial background writes and flush.
- FillGlitter.cs: original Color Fill Crayon/glitter appearance.
- Paint = drag in starting region; Fill = tap region with ripple. Boundary presses have limited interior snapping.
- Five effects retained: Solid, Crayon, Marker, Spray, Pencil. Eraser clears ink; Refresh invokes Undo (ten in-memory entries).
- Settings/pause/tutorial/quit blockers stop capture and allow resume. Autosave never ends a held finger.
- Original sounds/completion tracking retained; state rebuilt after loading/Undo. No runtime engine changes in latest fruit task.

## Editor Authoring
- WeDrawApprovedFruitSetup.Build(): targeted first10 data/source/material setup and scene references only.
- It preserves slots11-20 and every original callback/rect. Validates existing bridge setup before authoring.
- WeDrawSimpleTwentySetup.Build() now routes to approved fruit setup when approved sources exist, preventing accidental first-ten art reversion.
- WeDrawFirstFiveSetup remains generic historical Configure/Bake helper; its old menu routes through twenty setup.
- New Bake reads approved sources into bounded maps, filters small decorative gaps and adds ink-only bleed.
- Approved data is reused on rerun. For new geometry/art revisions use a new versioned ID and deliberate rebake; do not silently overwrite user progress.
- Existing SimpleTwenty.RefreshMasks affects SimpleArt data; it does not replace current approved FruitsV2 data.
- No runtime UI builders; source PNGs stay unchanged and all new scene references are saved.

## Progress Safety
- Fruits: persistentDataPath/WeDrawColoring/Paint|ColorFill/fruit-v2-<id>.wdcolor.
- Vegetables: same mode folders/simple-v1-<id>.wdcolor.
- Earlier first-five wdcolor, simple-v1 fruit artwork and legacy drawing_save_N.dat/fill_save_N.dat remain safe.
- No migration/deletion of earlier artwork; saves validate header/dimensions/pixel count. Undo is session-only.
- Latest test files were archived to Temp/ApprovedFruitsV2/test-progress; no fruit-v2 saves existed before this task.
-13 previously existing save files retained exact hashes. Test preferences/runInBackground restored.

## Prior Approved-Art Verification
- Temp/ApprovedFruitsV2/core-results.json:20 combinations passed region/no-leak, all five effects, erase and Undo.
- ui-results.json:20 actual selection/pointer/control checks passed, including quick touch, second-finger isolation, held autosave, slider, popup block/resume and reopen.
- restart-results.json: all20 restored exact complete RGBA hashes after Play restart, with no exterior leaks.
- Approved-source file hash comparison: all10 exact. Thumbnail results:20 aspect/fit checks; native2560x1440 Apple fill and fruit selector inspected.
- ApprovedInk supported, zero shader/compiler messages. Existing unrelated ReferenceFillImageManager startup lookup/empty JSON errors remain.
- Final scene comparison: exactly60 existing input/Image reference blocks changed; zero added/removed scene blocks, RectTransform or Button callback changes.
- GlobalObjectId scope check confirmed all changed blocks belong to approved fruit inputs/outlines/thumbnails; incidental decor rounding restored.
- Scene saved/clean, menu active, boards inactive, Play stopped at cleanup. No physical device/player build test.
- Latest backup Temp/restore/ApprovedFruitsV2; evidence Temp/ApprovedFruitsV2. Previous SimpleTwenty/FirstFive evidence remains historical.

## Latest Request Reverted (2026-12-17)
- User requested undo of the latest saved-thumbnail, full-background coloring and enlarged-artwork work. Restored pre-task scene and five existing scripts from Temp/restore/FruitBackgroundThumbs.
- Current first10 again use fruit-v2 data, static outline cards, original artwork sizes and original background behavior. BoardData/new scripts were moved out of Assets to Temp/FruitBackgroundThumbs/undone-implementation.
- Earlier approved art and Paint/Fill integration remain intact. All five pre-task wdcolor files retained exact hashes; temporary test saves were archived.
