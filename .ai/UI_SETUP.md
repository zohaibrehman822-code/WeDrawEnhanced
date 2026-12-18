# Current UI Setup

Updated: 2026-12-18. Project: M:/FunsolUnity/WeDrawEnhanced, Unity 6000.5.2f1.

This file maps current saved UI. Use [UI_GUIDELINES.md](UI_GUIDELINES.md) for the implementation rules and future new-design workflow. Verify the live project/scene before editing; these project-relative paths belong to Enhanced.

## Scene and Canvas map

### Assets/Scenes/SampleScene2.unity

| Canvas / panel | Current role |
| --- | --- |
| Canvas Alphabet Selection/MainMenuPanel | Main menu; saved active at startup. Moved from old Canvas without replacing its controls. |
| Canvas Alphabet Selection/GuidedCategoryPanel | Alphabets / Numbers category selection. |
| Canvas Alphabet Selection/AlphabetSelectionPanel | Glossy A-Z selection, 7 columns x 4 rows, final five centered. |
| Canvas Alphabet Selection/NumberSelectionPanel | Simple 1-10 selection, 5 columns x 2 rows. |
| Canvas GuideMode Drawing Panel/Mode4DrawingPanel | One shared A-Z tracing/reward board. |
| Canvas GuideMode Drawing Panel/NumberDrawingPanel | Separate shared 1-10 tracing/counting-reward board. |
| Canvas GuideMode Drawing Panel/DrawingModeFruitsPanel | Paint picture selection; original 44 Buttons and four category pages. |
| Canvas GuideMode Drawing Panel/ImageFillModeMainPanel | Color Fill picture selection; original 44 Buttons and four category pages. |
| Canvas GuideMode Drawing Panel/Mode3FruitsPanel | Drawing picture selection; original 44 Buttons and four category pages. |
| Canvas/SettingOpenPanel | Existing Settings popup; nested Canvas sorting override 101 and GraphicRaycaster. |
| Canvas/PrivacyPanel | Existing Privacy popup; nested Canvas sorting override 102 and GraphicRaycaster. |
| Canvas | Retains other existing panels, including GameStartPanel and classic-mode drawing/transitions; selection roots now live under GuideMode Canvas. Its legacy scaler was not globally changed. |

Canvas Alphabet Selection retains 2560x1440 Expand and sorting order 100. GuideMode Canvas also uses 2560x1440; AlphabetBoardLayout uniformly fits centered 1600x900 board content and separately covers the background. Selection/category/drawing panels remain inactive until their route opens them.

Main-menu Mode4 button retains its existing name CommingSoonMode and opens GuidedCategoryPanel. Category buttons open alphabet/number selection; lesson buttons open the appropriate shared board. Drawing Back/final Choose returns to its selection. Alphabet selection Back returns to the main menu; number selection Back returns to category.

### Assets/Scenes/Splash.unity

- Canvas Splash/LoadingScreen contains the scene-authored loading UI.
- Canvas reference: 2560x1440, Expand. Background/Rainbow aspect-cover the viewport; ReferenceContent is fixed centered 2560x1440; corner paint is edge-anchored.
- Separate sprites from Assets/NewUI/LoadingPage recreate Assets/NewUI/LOADING-1.jpg. The complete reference JPG is not used as the finished screen.
- Canvas Splash has SplashLoadingController from Assets/Mode4/scripts/SplashLoadingController.cs.
- Inspector Loading Seconds defaults to 3; Progress Fill and Percentage Text reference saved UI objects.
- Async prepares build index 1, advances progress using both preparation and minimum timer duration, displays 100% for a frame, then activates the target. Unscaled time is used.
- Enabled build order: Splash index 0, SampleScene2 index 1.
- The old startup Canvas/LoadingPanel was removed from SampleScene2. That scene now shows MainMenuPanel immediately. Existing LoadingDrawing is a separate drawing-mode transition.

## Approved main menu

Location: Canvas Alphabet Selection/MainMenuPanel in SampleScene2.

- Approved glossy WE COLOUR menu uses the10 separate sprites in Assets/Mode4/sprites/Mainmenu. Baked card labels match approved sprites; no new text/font system.
- Existing Canvas Scaler remains2560x1440 /Expand; sorting100 unchanged.
- ReferenceContent is centered, fixed2560x1440, scale1. Settings, logo, four existing mode Buttons and FooterActions remain at the sprite-pack README positions. With Expand the entire composition fits uniformly and offsets remain stable on wider/narrower landscape ratios.
- Background uses the reusable clean Background.png on the existing Image (now named Background), EnvelopeParent aspect-cover, scale1. Old BackgroundYellowSplash decorations are saved inactive; original inactive Back/Text remain.
- Original9 Button components and their entire serialized data/callbacks are unchanged. GameManager still references the original MainMenuPanel. Internal DrawingModeButton=Paint, FillModeButton=Color Fill, PaintButton=Drawing, CommingSoonMode=Learn.
- FooterActions retains the original829.29x466.48 animation space with uniform3.086978 scale. Footer button normalized rectangles now match approved sizes/positions; anchoredPosition remains0 so existing Animator curves do not jump to center. All3 existing controllers/clips preserved.
- Foreground Images are Simple /Preserve Aspect with uniform ancestors. Only buttons raycast; logo/background decoration do not.
- Background Android override corrected to4096 max /RGBA32 /uncompressed: the prior override downsampled to2048 and added visible compression. Source PNG unchanged.
- Verified native Canvas renders2560x1440,1280x720,2340x1080;24 center hits and aspect checks passed, composition frame2560x1440 at each. Native/wide previews inspected. All9 Button serialized snapshots match baseline.
- Play: three classic selections and Back; Learn -> category -> alphabets -> Back; Settings Close and Privacy GotIt passed. Six source global center hits passed; footer animated positions stayed near the intended baseline.
- Scene saved clean, menu active, Play stopped. Backup: Temp/restore/MainmenuApproved. Evidence/temporary authoring scripts: Temp/MainmenuImplementation. No runtime scripts added; physical device/notch/build untested. Existing unrelated ReferenceFillImageManager error remains.

### Modal behavior

SettingButton opens SettingOpenPanel; its Close returns to the unchanged menu. FooterActions/PrivacyPolicy opens PrivacyPanel; CloseButton/GotItButton hide it. Three classic-mode buttons hide MainMenuPanel and show the original selection objects now under GuideMode Canvas; their Back actions retain the same menu reference. Mode4 enters the category/alphabet route and returns via the existing selection Back.

## Classic picture selection

All three original selection roots now live directly under Canvas GuideMode Drawing Panel. Main-menu DrawingModeButton opens DrawingModeFruitsPanel (Paint); FillModeButton opens ImageFillModeMainPanel (Color Fill); PaintButton opens Mode3FruitsPanel (Drawing). Preserve these existing internal names and references.

- Each root has the existing AlphabetBoardLayout: uniformly fitted 1600x900 composition with a viewport-covering background. GuideMode Canvas retains 2560x1440, MatchWidthOrHeight/width0, sorting100.
- Core board/header/arrows/Drawings use fixed centered reference positions. Top and corner paint use viewport-edge anchors. The board uses Boardd-1-Responsive.png with nine-slice borders to match the user screenshot; illustrated icons use Preserve Aspect. Original Boardd-1.png/importer remain unchanged.
- Four ObjectSwitcher groups remain FruitsButtons, VegsButtons, SeaCreatureButtons and AnimalsButtons; each contains ten picture buttons. Previous/Next wrap categories. No ScrollRect/layout group/Animator was introduced.
- Reference placement revision: board1035x665 centered at(0,-31), cross centered at(497,273) with native114x109.22 bounds, in1600x900 units. Existing 4-4-2 picture grid retained. Responsive board border(80,45,60,45), Sliced type, PPU multiplier1400/1035; keep its corner border uniform rather than stretching the whole sprite.
- Latest placement verification: all three panels at2560x1440 and2340x1080, Paint additionally1280x720; 392 control/category hit/bounds/uniform-scale checks passed, center drift under0.5 reference unit. Exact132 Button IDs/callbacks retained after reload. No additional Play test for this placement-only revision. Backup Temp/restore/PictureSelectionPlacement; placement-* captures under Temp/PictureSelectionCanvas.
- All 44 Button components per root retain IDs/persistent calls; existing Close/Back return actions preserved. The SettingButton name on two panels is legacy: its cross artwork/action closes selection to menu.
- Existing drawing destination panels/managers remain where they were. No new gameplay, asset import changes or runtime UI creation. All selection roots save inactive and main menu saves active.
- 2026-12-15 verification: native 2560x1440,1280x720,2340x1080 previews; 504 category/control center hit, viewport and uniform-scale checks passed. Play entry, Next/Previous, Back and Close passed all three; IDs/callbacks persisted after reload. Full drawing gameplay/device safe areas were not tested. Existing unrelated ReferenceFillImageManager error remains.
- Backup Temp/restore/PictureSelectionCanvas; captures and play-results.txt under Temp/PictureSelectionCanvas. Serialized scope checked against original scene: only migrated roots/descendants and parent child lists changed, three layout components added, no deletions.
## Artwork and scripts

| Location | Purpose |
| --- | --- |
| Assets/NewUI/GameStartPanel | Main-menu background, top/corner paint artwork. |
| Assets/NewUI/GameMainMenu | Existing Settings/Back art and other menu assets. |
| Assets/NewUI/ICons/MainMenuIcons | Main mode-card sprites. Current Coming Soon artwork was preserved. |
| Assets/NewUI/Rate Us.png, MoreGames.png, Privacy Policy.png | Existing footer artwork. |
| Assets/NewUI/LoadingPage | Splash layers and new plain ProgressFill.png primitive. |
| Assets/Mode4/sprites/SelectAlphabet | Glossy alphabet-selection board/tiles. |
| Assets/Mode4/sprites/Alphabets, Numbers, Objects | Guided source/derived art and rewards. |
| Assets/Mode4/scripts/AlphabetBoardLayout.cs | Shared board uniform fitting/background coverage. |
| Assets/Mode4/scripts/AlphabetCompletionReward.cs | Saved reward animations/content/audio and number count-slot layout. |
| Assets/Mode4/scripts/SplashLoadingController.cs | Minimum-duration async loading and saved progress UI updates. |
| Assets/Scripts/UI/GameManager.cs | Existing main-menu reference/startup helpers; old LoadingPanel calls are null-guarded. |

The menu migration changed the scene only; no sprite importer, animation clip, runtime script or Canvas Scaler asset was replaced. Font systems remain the existing uGUI Text/TMP setups. See [ALPHABETS_GUIDE.md](ALPHABETS_GUIDE.md) and [NUMBERS_GUIDE.md](NUMBERS_GUIDE.md) for lessons rather than re-reading older historical group notes.

## What to inspect for common requests

| Requested change | Start here |
| --- | --- |
| Main-menu arrangement or new design | Canonical MainMenuPanel, target Canvas/Scaler and supplied new reference; preserve or intentionally migrate footer animation coordinates. |
| Popup hidden behind menu / click-through | Nested modal Canvas overrideSorting/order, raycaster and global top-hit results. |
| Footer buttons move to center | FooterActions frame/anchors and Animator anchoredPosition.y bindings. |
| Stretching icons | Image Preserve Aspect, native sprite rect, ancestor scale and competing fitters. |
| Corner decoration floats on wide display | Viewport edge anchors and background/decor cover strategy. |
| Loading duration | Canvas Splash / Splash Loading Controller / Loading Seconds. |
| Alphabet/number picture, sound or speed | Relevant Letter_/Number_ lesson asset; use the focused guide. |
| Move another old-Canvas panel | Capture its current coordinates/callbacks/animation bindings before conversion; leave unrelated old panels alone. |

## Recorded verification

- Main menu, 2026-12-15: original nine control centers/IDs/callbacks/bounds/aspects checked at 2560x1440,1280x720,2340x1080; native previews inspected. Eight active global top-hit centers, footer animation stability, Settings/Privacy open-close and all four mode entry/return routes passed in Play. Startup state saved, modal overrides persisted, temporary cameras removed and preferences restored.
- Splash, 2026-12-14: native layouts at the same three sizes passed. Actual runtime 1.5-second setting activated SampleScene2 index 1 after 1.69 seconds with monotonic matched progress UI and no runtime-created UI. Default restored to 3 seconds/0%.
- Guided lesson checks are recorded separately in the alphabet/number guides. These UI records do not claim new full-game or device/build validation.
- Physical device, notch/inset and build testing remain unperformed.

Backups/captures may be available under Temp/restore/MainMenuCanvasMigration, Temp/MainMenuCanvasMigration, Temp/restore/SplashLoading and Temp/SplashLoading. Temp is disposable. Save durable setup changes in these guides and STATE/TASK rather than relying on captures alone.



## Paint — preserve existing reference composition
- Canvas/DrawingPanel/PaintReference contains the original829.29x466.48 frame and original child anchors/offsets. Existing AlphabetBoardLayout on DrawingPanel fits uniformly to the parent; background remains viewport-covering at native aspect. RectMask2D preserves the original off-edge tool/palette crop.
- Palette styling/spacing, board/control positions, slider label and -20 brush-slide offset are unchanged. Five pens use approved metadata slices in Assets/NewUI/PaintPens/ApprovedTools.png; same-raster nine-slice frame keeps wood corners intact. Other modes retain original sprites/layout.
- Editor helper: Assets/Scripts/UI/Editor/WeDrawPaintReferenceSetup.cs; initial authoring uses16:9. Existing manager now lives under PaintReference alongside BG/Drawings, retaining helper sibling lookups.
-187 original rectangles checked (max0.000504 world-unit drift);37 Buttons/callback blocks unchanged. Native2560x1440,1280x720,2340x1080 layout/raycast/art-mapping and11 controls checks passed. No physical-device test.
- Backup/evidence Temp/restore/PaintReference and Temp/PaintReference; baseline05e249a. Keep this minimal change separate from the rejected Paint redesign.

### Paint board inner border — 2026-12-18
- BG outer rectangle stays unchanged. Its White child now uses full-stretch anchors and fixed18-unit offsets on all sides, removing the thicker bottom brown strip.
- WeDrawPaintBoardFrameSetup fits the first10 outlines to the corrected paper; existing board mesh keeps render/touch mapping and artwork aspect correct. Reference authoring calls this Apply method.
- Verified equal margins and all10 art/ink fits at2560x1440,1280x720,2340x1080. Only11 paper/outline rectangles changed; controls and other modes unchanged.15 save hashes retained.

## Honey-wood board frame (2026-12-18)
First3 drawing modes use Assets/NewUI/BoardFrames/HoneyWoodFrame-v1.png; Guided boards unchanged. Unity9-slice metadata125px borders,500PPU, Image.Type.Sliced and multiplier1 retain equal corners. Paper insets18. Board outer rectangles and existing controls preserved; no runtime UI authoring.
Editor menu: Tools/WeDraw/Apply Honey Wood Boards (First Three Modes), SampleScene2 open/Edit Mode. WeDrawPaintReferenceSetup imports same frame. Source/provenance: BoardFrames/GENERATION.md. Verified isolated native renders1280x720 and2340x1080. Fill/Mode3 retain existing responsive outer layouts; this change replaces frame art and paper fit.

## First3 mode viewport edge anchors (2026-12-18)
User's2560x1440 screenshot is the reference. Palette stays on viewport left, tools/settings/undo/eraser on right. Center board/art/slider retain their authored coordinates; screen widens by adding space between center and edge columns. Icons uniformly scale and preserve aspect; frame stays nine-sliced.
Canvas/DrawingPanel: PaintReference central content. Canvas/FillModePanel and Mode3Panel: BoardReference central content. Every root has LeftPaletteAnchor/RightToolsAnchor, fixed original829.29x466.48 coordinate footprints scaled to1600x900; anchors respectively left/right with +/-800 center offset. Existing AlphabetBoardLayout fits uniformly and expands available root width. Root RectMask2D preserves intended viewport edge cropping.
No new runtime component/code; all groups scene-authored. CanvasScaler unchanged. Brush animation local positions and Button/Slider events unchanged. Frame helper updated to BoardReference paths.
Editor menu: Tools/WeDraw/Anchor First Three Drawing Panels. Initial authoring requires16:9 Game view; repeat safe.
Verified all3 modes at2560x1440,1280x720,2340x1080:378 edge rects,81 control hits, no aspect drift. Evidence Temp/EdgeAnchors; backup Temp/restore/EdgeAnchors. Physical-device/notch tests not performed.

## Shared approved brushes (2026-12-18)
All3 modes now use PaintPens/ApprovedTools.png sprites with identical mapping by button name: Solid=Paint_Brush, Crayon=Paint_CrayonBlue, Spray=Paint_PencilGreen, Marker=Paint_MarkerPink, Pencil=Paint_CrayonYellow. Color Fill/Drawing received sprite-reference-only replacements; existing sizes, anchors, offsets and behavior retained. Both native wide toolbar previews checked. Scene diff exactly10 m_Sprite lines.

