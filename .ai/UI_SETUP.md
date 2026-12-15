# Current UI Setup

Updated: 2026-12-15. Project: M:/FunsolUnity/WeDrawEnhanced, Unity 6000.5.2f1.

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

## Main menu migration details

Location: Canvas Alphabet Selection/MainMenuPanel.

- The original panel, nine Button components and persistent callbacks were retained. GameManager.MainMenuPanel still references the same GameObject.
- Reference positions were captured before migration. Direct controls now have fixed center anchors in the destination reference units; their centers preserve the original reference composition.
- Illustrated Images use Preserve Aspect. Main menu's plain root Image is a background/input backer rather than an illustrated icon.
- Existing background Image was moved directly under MainMenuPanel, with EnvelopeParent aspect fitting and original overscan.
- BackgroundYellowSplash now fills the viewport. Its top/corner paint children are edge-anchored, avoiding floating texture edges on wider phones.
- BackButton retains its original inactive state. Existing DrawingModeButton, FillModeButton, PaintButton and CommingSoonMode actions remain unchanged.
- Settings/Privacy remain under the old Canvas. Nested override sorting101/102 places them above menu100; each has a GraphicRaycaster. Both save inactive. Verify that overrideSorting remains true after activation/closing and after reloading.

### FooterActions — preserve the animation baseline

RateUs, MoreGamesButton and PrivacyPolicy are under MainMenuPanel/FooterActions. Their existing Animator clips animate anchoredPosition.y; they are not newly authored animations.

FooterActions preserves the legacy reference frame: approximately 829.29x466.48, uniformly scaled by 3.086972, giving an effective 2560x1440 reference area. Children retain normalized anchors and zero baseline anchoredPosition so the old curves still bob around the footer.

Flattening those animated children into ordinary center anchors while keeping the original clips caused them to jump to the middle during Play. Keep this frame or explicitly migrate the animation coordinates as part of a future approved redesign. The conversion factor is specific to this legacy menu, not a default for new screens.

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


