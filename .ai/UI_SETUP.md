# Current UI Setup

Updated: 2026-12-21. Project: M:/FunsolUnity/WeDrawEnhanced, Unity 6000.5.2f1.

This file maps current saved UI. Use [UI_GUIDELINES.md](UI_GUIDELINES.md) for the implementation rules and future new-design workflow. Verify the live project/scene before editing; these project-relative paths belong to Enhanced.

## Smooth loading scene handoff (2026-12-21)

- Supersedes the earlier pre-activation fade. SplashLoadingController retains its original8s minimum/async preparation/progress and build index1;at readiness it keeps the existing splash Canvas root DontDestroyOnLoad and raises only its runtime sorting order to short.MaxValue.
- LoadingScreenMotion.PlayCompletion(false) settles100% and pulses while remaining opaque. The loader then activates its already-prepared Single-load destination,waits for isDone and2 layout/frame yields,then calls PlayExitFade/.25s. Finally it destroys only the retained splash root. No new runtime UI objects,scene asset/layout changes or destination-menu changes.
- Motion's default PlayCompletion() still includes its original fade for direct callers;missing/disabled motion keeps old direct-progress/frame fallback. Runtime sorting/persistence affect only the retiring splash.
- Actual async isolated source/receiver Play test at timeScale0 passed:opaque100%,destination first covered,overlay survived activation above receiver,fade began only after destination existed,and splash removed afterward.598 observed frames,no early fade or wrong sorting. Production Splash unchanged byte-for-byte;build order/preferences restored,temporary QA scenes removed. Evidence Temp/LoadingHandoff/handoff.json;backup Temp/restore/LoadingHandoff. No live production/drawing/device build test. Saved Splash active clean,Play stopped,no Console errors.

## Loading screen DOTween motion (2026-12-21)

- Canvas Splash has LoadingScreenMotion with saved references to LoadingScreen/Logo/groups,6 clouds,rainbow,4 stars,2 paint corners,caption,original fill/percentage and new FillShineClip/LoadingFillShine/CompletionGlow. Screen and Logo gain CanvasGroups. Original layout,art,CanvasScaler and loading settings preserved.
- Logo .9->1/.6s soft OutBack,then7px float/1.012 scale/2.8s half-cycle;clouds up to22px/5.2–7.45s;rainbow5px/3.5s;staggered star opacity.35–1/scale1–1.1;corner pop preserves negative right scale,then occasional1.2% squash;caption1.012 breathing. Timing/strength fields editable in Inspector.
- Fill visual smoothly follows actual readiness/.12s,never advances independently. Shine12% opacity/.65s with1.8s gap;authored Mask's filled shape tracks visual fill exactly. Existing PictureTileShine reused with explicit CanvasRenderer. Completion settles100%/.12s,small logo/inner-track pulse/.2s,then screen fade/.25s (~.57s presentation tail).
- SplashLoadingController retains minimum8s/async preparation/target index1. Optional serialized motion hook delegates progress UI and yields its completion before scene activation. Missing/disabled motion keeps original direct UI/frame fallback. Owned tweens use unscaled updates and cleanly kill/reset on disable/destroy;no runtime UI construction.
-72 isolated Play assertions cover entrance,idles,mirroring,actual-progress smoothing/hold,100-before-fade,cleanup,reenable/fallback;real-time timeScale0 test passed. Native2560x1440/1280x720/2340x1080/2048x1536 renders:90 animated bounds checks;16657 shine pixels strictly confined to filled bar. No live async main-scene/device build test.
- Scope5 original scene blocks changed/16 added/0 deleted;original Rect poses/Image blocks/loader settings unchanged. Source Splash saved clean,Play stopped,temporary QA scene removed. Evidence Temp/LoadingMotion;backup Temp/restore/LoadingMotion. Static-loading notes below are superseded for animation/lifecycle only.

## Approved glossy loading screen (2026-12-21)

- Existing Splash scene/Canvas Splash/LoadingScreen modified in place. New7 PNGs/10 Sprite sub-assets under Assets/Mode4/sprites/Loading;README maps independent animation targets and generated source/prompt set. PNGs remain unedited;Sprite Editor data provider creates tight grouped slices preserving alpha/shadows and stable sprite IDs. Readable CPU copies disabled after import.
- Separate clean gradient background,WE COLOUR logo,clouds,stars,gold corner paint,rainbow,LOADING label,cyan track/frame,gold fill. Percentage remains existing TMP. No decorative animations yet;root groups are editable for later motion. Old logo text children/old progress shadow saved inactive,old assets preserved.
- Existing reference2560x1440/Expand scaler retained. Fixed reference composition;independent aspect-cover background;edge-anchored gold paint. Rainbow uses one proportional2700-wide central sprite and mirrored left/right authored child extensions,avoiding texture-repeat seams or stretch on wide screens.
- Logo at(0,370),800x650 aspect-fit;caption(0,-375),700x140;frame(0,-540),1250 wide at native aspect;gold fill1150x80 centered(0,5) inside track,Image Filled Horizontal;percentage(0,-650),320x64,font50 navy. Illustration ancestors uniformly scaled;geometric fill size intentionally fits track.
- Current loader Inspector duration8 seconds retained(script default remains3). Its two UI refs were disconnected before this task;reconnected to existing ProgressFill/Percentage. Controller code and Splash0/SampleScene2 index1 build order unchanged.
- Native actual-scaler renders2560x1440/1280x720/2340x1080/2048x1536 passed52 art/aspect/bounds checks and16 actual UpdateProgress/TMP checks(0/37/60/100%). Reference/wide/tablet captures visually reviewed. No live async Play/device build test. Scope39 existing scene blocks changed/8 added,zero deleted;loader unchanged except UI refs. Evidence Temp/LoadingV2;backup Temp/restore/LoadingV2. Splash saved clean,Play stopped;known empty-JSON Console errors remain.

## First3 drawing panels: enlarged layout (2026-12-21)

- Supersedes earlier drawing layout dimensions below. Same original DrawingPanel under Canvas Alphabet Selection,FillModePanel/Mode3Panel under Canvas GuideMode Drawing Panel. Canvas settings/reference2560x1440 unchanged;Paint fixed reference,Fill/Mode3 existing1600x900 layout plus2560x1440 ReferenceContent retained.
- All3 boards1830x1170,center(-55,-60) in2560 design units. Existing PaintReference/BoardReference legacy scale3.086978;paper573.413x359.611,inset9.7. Existing rounded masks/frame retained. Paint/Fill first20 Align refitted;legacy21–40 targets scale uniformly inside the enlarged paper. Mode3 all40 original RawImages/rounded clips fit expanded paper;drawing texture/UV/config unchanged.
- BrushSize group centered(720,619),original1230x138 with uniform.5 scale;existing slider hit height96 before scale. Values/ranges/events preserved;Fill's original decorative noninteractable slider remains so. Titles720x160 at(0,619).
- Existing brush Slots at x1090,uniform.65 scale,preserving local0/-20 selection animation. Paint/Fill y350/225/100/-25/-150;Mode3 y130/0/-130/-260/-390. Eraser/Undo150x150 at x1000/1180,Paint/Fill y-340,Mode3 y-550.
- Mode3 ReferenceCard340x230 at(1090,365),paper320x210,label280x66 at y115. Original40 preview Images remain under their drawing targets;fit296x186 design units centered in card with Preserve Aspect. Same source pictures,active-state linkage and functions.
- Native actual-CanvasScaler isolated renders2560x1440,1280x720,2340x1080,2048x1536:408 button bounds/raycast hits,160 illustration fits,160 preview fits,960 UV roundtrips,60 rounded corner/center pixels passed. Reference/wide/tablet screenshots inspected. No live Play drawing or physical device/build test.
- Only283 RectTransform blocks changed vs task-start scene,zero added/deleted;7105 non-Rect blocks byte-identical(including372 Buttons/121 RawImages),37 progress-file hashes unchanged. Existing uncommitted menu/selector animations preserved. No asset/runtime code changes. Evidence Temp/DrawingLayoutV2;backup Temp/restore/DrawingLayoutV2. Scene saved clean,Play stopped;known ReferenceFillImageManager startup message remains.

## Paint board inner fit (2026-12-19)

- Later user-requested enlargement: RoundedPaperContent + White now494.37x302.92 legacy units, same as RoundedPaperBacking, inset9.7 from outer board. Previous465.77x274.32/inset24 superseded. Existing Align updated first10 ink/outlines, original frame/controls unchanged. Native3-size clipping/mapping/hit checks pass;17 save hashes identical. Evidence Temp/PaintBoardFit, byte backups Temp/restore/PaintBoardFit.

## Paint rounded-corner fix (2026-12-19)

- Current board content: Canvas Alphabet Selection/DrawingPanel/PaintReference/BG/RoundedPaperContent. Existing RoundedPaper sliced Image with hidden-graphic UI Mask clips original White and Drawings; GlossFrame is last BG child above content. Original world rectangles and callbacks preserved. No runtime code change.
- Native2560x1440/1280x720/2340x1080:12 corner pixel checks,27 UV roundtrips,102 button hits passed.37 Button/20 input blocks and17 save hashes identical. Only4 old RectTransforms changed +5 new mask blocks. Evidence Temp/PaintRoundedCorners; backup includes actual progress bytes at Temp/restore/PaintRoundedCorners.

## Current approved Paint UI (2026-12-19)

- Paint now lives at Canvas Alphabet Selection/DrawingPanel, reference2560x1440 / existing Expand Canvas. Original37 Button components and callbacks unchanged; Fill/Mode3 unchanged.
- Full root stretch, centered fixed PaintReference829.29x466.48 scaled3.086978. Old root AlphabetBoardLayout/RectMask2D disabled. Left/right controls use centered2560x1440 frames; palette retains25 colors in two narrow columns, original5 tools use local slots for their existing selection animation.
- Shared Mainmenu/Background.png covers viewport independently. New cyan board/rounded backing, PAINT header, gold controls and size tray use10 PNGs in Assets/Mode4/sprites/DrawingPanel. Original tool sprites retained.
- Board center(-152,14), size1586x995; white paper inset24 legacy units. Existing first10 input Align maintains board/pointer mapping; no source picture changes.
- Original SettingOpenPanel now under same Canvas; nested overlay Canvas sorting101. Original popup layout/actions unchanged.
- Native2560x1440/1280x720/2340x1080:102 control hits and3 modal Close hits. Play colors/brushes/eraser/Undo/slider/navigation and9 pointer mappings passed. Evidence Temp/PaintRedesign; backup Temp/restore/PaintRedesign.
-16/17 progress hashes unchanged; Paint Apple save changed during Play (cause unconfirmed), latest file retained. No deliberate paint strokes in QA; do not claim all saves unchanged.
- Older Paint preservation/honey-wood/viewport-edge sections below describe superseded Paint layouts; they still explain Fill/Mode3. Do not re-run older Paint authoring helpers blindly.

## Second mode approved drawing UI (2026-12-19)

- User destination: Canvas GuideMode Drawing Panel/FillModePanel. Existing shared scaler2560x1440/width match unchanged. Fill root existing AlphabetBoardLayout fits1600x900; ReferenceContent fixed2560x1440 scale.625 holds BoardReference and controls. BG is separate aspect-cover child.
- Same Paint palette25/tools/frame/controls, matched paper bounds494.37x302.92/inset9.7 and rounded mask under ReferenceContent/BoardReference/BG/RoundedPaperContent. Original paper Image and Drawings retained, frame above; manager remains BoardReference/FillImageManager. New HeaderColorFill.png, all other art reused.
- Original36 Button components/callbacks,20 inputs,40 RawImages andbridge config identical. Refresh still ClearCanvas. Old hidden/unwired size slider now decorative/noninteractable; no new size behavior.
- Three native sizes passed12 corner pixels/27 UV roundtrips/102 hits. Play colors/tools/eraser/Settings/Back passed;17 saves unchanged. Backup/evidence Temp/restore/FillDrawingUI and Temp/FillDrawingUI. Paint/third mode unchanged. Older Fill honey-wood/edge-anchor descriptions below superseded.

## Third mode approved UI (2026-12-19)

- Saved at Canvas GuideMode Drawing Panel/Mode3Panel. Existing layout fits1600x900; fixed2560x1440 ReferenceContent scale.625, shared Canvas scaler unchanged, separate aspect-cover Background.
- Original BoardReference contains manager/drawing targets; large cyan board1560x960 at(-150,25) in design coords. Original40 RawImages under individual RoundedPaperClip masks. Original preview Images remain under corresponding targets and fit ReferenceCard at(930,335),550x360, preserving sprite/activation refs. Frame above drawing masks, preview outside them.
- Original5 tools compactly beneath reference; original25 colors,eraser,Undo,Back,Settings,size slider retained. New HeaderDrawing/ReferenceLabel PNGs in shared DrawingPanel sprites; original art unchanged.
- Native3-size checks passed12 corner pixels/27 UVs/120 preview fits/102 button hits+bounds. Play colors/tools/eraser/size/navigation+Apple/Banana preview switches passed.39 Buttons,40 targets/RawImages,manager/slider configs identical;40 preview sprites and22 save hashes unchanged. Paint/Fill untouched. Evidence/backup Temp/Mode3DrawingUI and Temp/restore/Mode3DrawingUI. Older Mode3 wood/edge-anchor descriptions below superseded.

## Guided category approved UI (2026-12-19)

- Existing Canvas Alphabet Selection/GuidedCategoryPanel modified in place. Original Content now centered2560x1440; unchanged Expand Canvas; separate Mainmenu BG with aspect-cover.
- Five separate PNGs in Assets/Mode4/sprites/GuidedCategory:Panel,Header,AlphabetsCard,NumbersCard,Close. Static labels baked; original TMP title/labels retained inactive. Category and Close actions are retained in GuidedCategoryButtonMotion.m_OnClick; original Buttons route Click through GuidedCategoryAnimationController before navigation. Close hides category/shows mainmenu.
- Native2560x1440/1280x720/2340x1080:9 button center hits/bounds plus aspect/composition checks passed. Play Learn->category,Alphabets->original selector/Back,Numbers->original selector/Back,Close->mainmenu passed. Alphabet Back still mainmenu;number Back still category.
- Scope10 original category blocks changed,18 new;zero deletions/unrelated changes. No runtime code/scaler/settings/gameplay changes. Saved clean/menu active/Play stopped. Evidence Temp/GuidedCategoryUI;backup Temp/restore/GuidedCategoryUI.

### Guided category motion (current)

- GuidedCategoryAnimationController on GuidedCategoryPanel owns existing Content/Heading,Alphabets/Numbers/Close button proxies and authored shine/heading-accent overlays. Root Inspector exposes timings/scales/distances/overshoot/idle intervals/opacity.
- Opening.6s:Content25px rise/.92->1/.35s low OutBack+fade;heading10px settle from.08/.25s;cards start.18 with.08 gap/.3s/.9->1/rise14/fade;Close starts.35/.25s/.7->1/-15deg->0.
- Category press.96/.08 ->1.02/.14 thenContent.95/down15/fade.22;original navigation after.44s. Close short press.06+.1 then.22s exit(.38s total). IsReady/blocksRaycasts lock competing actions while interactable stays true to preserve tint.
- Idle:one clipped diagonal card shine/.6s/12% every6-8s. Alternating14% masked highlights on header yellow accents (original sprite retained). Panel/cards remain still. Press/cancel controls ambient pause/resume;unscaled owned tweens killed and rest poses restored on disable/destroy.
- Original navigation lists preserved in proxies. Source scene scope11 old blocks/42 added/0 deleted,zero original Image/geometry/scaler changes.80 isolated Play checks+112 native checks at4 landscape/tablet sizes passed,including shine/accent clipping and12 center hits. Actual unscaled opening/Inspector duration response passed. QA used destination objects;no live tracing/progress/device build tested.
- Evidence Temp/GuidedCategoryMotion;backup Temp/restore/GuidedCategoryMotion. The earlier static category scope below describes art authoring only;current runtime motion is described here.

## Alphabet/number selections approved theme (2026-12-19)

- Existing Canvas Alphabet Selection/AlphabetSelectionPanel and NumberSelectionPanel modified in place. Alphabet ReferenceContent/number Content fixed centered2560x1440 under unchanged Expand Canvas; shared BG aspect-covers separately.
- Cyan sliced boards,gold Back,CHOOSE A LETTER/NUMBER headers,26 uppercase tiles7x4(last5centered),10 number tiles5x2. New6 PNGs in LearningSelection sprite folder,40 subassets; original TMP labels retained inactive,original helper retained with own material.
- Original38 Button blocks/callbacks and36 lesson configs identical;glyph values mapped correctly. Back still alphabet->mainmenu,number->category. Native3 sizes passed114 hits/bounds/aspect checks;Play A/Z/1/10 lessons/Back and category navigation passed.
- Scope127 old selection blocks changed/28 added,zero deleted/unrelated changes. No production code/lesson/other-panel changes. Evidence Temp/LearningSelectionUI;backup Temp/restore/LearningSelectionUI.

## Guided alphabet/number drawing theme (2026-12-19)

- Existing Mode4DrawingPanel/NumberDrawingPanel under Canvas GuideMode Drawing Panel themed in place. Root centered/uniformly fitted via existing layout; original1600x900 Content and600x600 template/clip/ink coords unchanged.
- Plain rounded white BoardPaper behind cyan transparent TracingCard1250x650; glyphs original. Back/Reset gold125sq at(+/-710,365),header(0,390)880x110,original dynamic instruction at(0,-400) in blank blue tray. StrokeIndicatorDock offsets only indicators+50 for source -337 row. Reward config appends tray to tracingDetails so completion hides it/Rewrite restores it.
- Original reward/count pictures/animations/audio retained; Rewrite/Next images skinned.6 PNGs in GuidedDrawing folder.20 Buttons/8 gameplay configs and200 lesson dependencies unchanged; no code edits.
- Native3-size checks108 glyph fits/1035 controller maps/12 tracing hits;60 completion bounds. Isolated clones verified A/10 genuine strokes,Reset,rewards,Rewrite; live strokes rejected by auto-review,live progress untouched. Completion raycasts not claimed. Evidence Temp/GuidedDrawingUI;baseline from HEAD after Temp cleared on restart.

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
| Canvas Alphabet Selection/SettingOpenPanel | Existing Settings popup; nested Canvas sorting override 101 and GraphicRaycaster. |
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
- FooterActions retains the original829.29x466.48 space with uniform3.086978 scale and normalized button rectangles. Three footer Animator components removed by the approved DOTween change; controller/clip assets retained. MainMenuAnimationController converts entrance/exit offsets into this smaller coordinate frame.
- Foreground Images are Simple /Preserve Aspect with uniform ancestors. Only buttons raycast; logo/background decoration do not.
- Background Android override corrected to4096 max /RGBA32 /uncompressed: the prior override downsampled to2048 and added visible compression. Source PNG unchanged.
- Verified native Canvas renders2560x1440,1280x720,2340x1080;24 center hits and aspect checks passed, composition frame2560x1440 at each. Native/wide previews inspected. All9 Button serialized snapshots match baseline.
- Play: three classic selections and Back; Learn -> category -> alphabets -> Back; Settings Close and Privacy GotIt passed. Six source global center hits passed; footer animated positions stayed near the intended baseline.
- Scene saved clean, menu active, Play stopped. Backup: Temp/restore/MainmenuApproved. Evidence/temporary authoring scripts: Temp/MainmenuImplementation. No runtime scripts added; physical device/notch/build untested. Existing unrelated ReferenceFillImageManager error remains.

### Modal behavior

SettingButton opens SettingOpenPanel; its Close returns to the unchanged menu. FooterActions/PrivacyPolicy opens PrivacyPanel; CloseButton/GotItButton hide it. Three classic-mode buttons hide MainMenuPanel and show the original selection objects now under GuideMode Canvas; their Back actions retain the same menu reference. Mode4 enters the category/alphabet route and returns via the existing selection Back.

### Main-menu DOTween Pro motion (current)

- Assets/Scripts/UI/MainMenuAnimationController.cs owns all foreground sequences; renamed from MainMenuMotion with the .meta GUID preserved. Eight MainMenuButtonMotion components retain original m_OnClick lists; Button.onClick still calls Click. Original hidden BackButton unchanged.
- Scene refs: existing MainMenuPanel/ReferenceContent, logo/settings, four mode cards, three footer controls and four sprite-clipped PictureTileShine overlays. No new runtime UI construction, sprites, materials or layout edits.
- Logo enters above the viewport; Settings/Paint/Color Fill enter left; Drawing/Learn enter right; footer enters below. OffscreenPosition converts actual root-Canvas bounds to each parent coordinate frame, including legacy FooterActions scale.
- Entrance Inspector groups expose delay/duration/stagger/startScale,moveEase,scaleEase,bounceStrength,jellyIntensity,jellyOscillations. Card Variants expose duration/jelly/bounce multipliers and staggerOrder. Current1.25s cadence leads with inner cards:Fill,Drawing,Paint,Learn, avoiding crossing from the same edge.
- Click Inspector: .96 scale/.045 opposing-axis squash for.07s,then.23s spring/jelly release. Complete foreground reverses entrance order/edges before navigation;selection total.744s,normal close.444s. Root IsReady/blocksRaycasts gate all input while interactable stays true to preserve tint. Original callbacks run once after exit.
- First entrance fades;later enables are opaque by default (fadeOnReturn exposed). Rest positions/scales/rotations/opacity restored on disable. Owned tweens are killed on interruption/destroy; no global KillAll.
- Idle:logo5px/2.5s Yoyo;cards/footer stay still. One diagonal sprite-clipped gloss at a time (.75s/16% opacity,2.2s first delay,4.5-6s gaps). Press pauses logo and clears gloss;last released pointer restarts idle. Shimmer settings independent of logo float.
-120 isolated Play assertions and234 native checks passed across2560x1440,1280x720,2340x1080,2048x1536. Actual unscaled entrance and Inspector timing response passed. Final entrance/gloss renders reviewed;74484 changed gloss pixels/zero outside first card. Existing source callbacks/layout/Image blocks identical;only controller scene block changed. QA navigation used destinations in isolated scene;no live drawing/device build tested.
- Evidence Temp/MainMenuPremium;backup Temp/restore/MainMenuPremium. DOTween Pro scripting APIs/readme and Unity RectTransform API inspected;no packages added.
## Classic picture selection — approved glossy design

All3 roots remain under Canvas GuideMode Drawing Panel: DrawingModeFruitsPanel (Paint), ImageFillModeMainPanel (Fill), Mode3FruitsPanel (Drawing). Existing132 Buttons, original actions, ObjectSwitcher pages,120 thumbnail sprite refs and main-menu routes retained. Button.onClick now forwards to PictureSelectionButtonMotion.Click;exact original actions live in its m_OnClick (see motion below).

- Each panel retains AlphabetBoardLayout1600x900 and a centered ReferenceContent2560x1440 at uniform.625 scale. Existing Canvas Scaler2560x1440/width matching is unchanged; panel layout uniformly fits content and separately covers viewport background. Foreground controls keep fixed offsets/proportions on different landscape ratios.
- Reuses Assets/Mode4/sprites/Mainmenu/Background.png.11 new PNGs in Assets/Mode4/sprites/PicSelection Sprites: cyan Board/Tile, blue Header, golden Category blank and4 labeled variants, Back, Arrow, pink Close. Source textures use alpha-bounds Multiple sprite definitions; Tile has100px borders with Image PPU multiplier4 for stable corners.
- Board center(0,-70), size1810x1080; header(0,590),1200x180; Back/Close(+/-1160,605),180 square; arrows(+/-806,-48),154 square. Left arrow rotates the existing arrow Image180 degrees. Existing objects/callbacks retained.
-4-4-2 tile grid: first8 sizes340x244, centers X=-550,-182,186,554 and Y153/-122; bottom2 sizes380x244 atX+/-205,Y-397. Existing thumbnails uniformly fit280x204. Opaque WhitePaper underlays behind thumbnails prevent transparent centers.
- Each existing category group contains its own heading at(0,370),590x140 and4 decorative glossy dots atY-655,90 spacing; active category title/dot follows existing ObjectSwitcher activation. UI and decorative shine overlays are scene-authored;no runtime UI generation.
- Existing fruit refs retained. VegetablesV2 slots11-20 are now implemented in all3 selectors;sea/animal art unchanged.
- Old corner/top decoration Images saved inactive. Existing Back/Close and category/picture actions retained. Main menu saved active, selection roots inactive.
- Verified9 native renders at2560x1440,1280x720,2340x1080 and504 button hits/bounds across categories. Play open/4 Next pages/Previous wrap/Back/Close passed all3. Original132 Button snapshots and120 thumbnail refs unchanged.
- Strict scene scope:433 existing selector blocks changed,1158 added; zero deletions/unrelated changes. Saved clean, Play stopped. Existing ReferenceFillImageManager startup/JSON errors remain; no physical-device safe-area or player build test.
- Original layout backup Temp/restore/PicSelection; evidence/scripts Temp/PicSelection. Later runtime motion is described below.

### Picture-selection DOTween motion (2026-12-19)

- PictureSelectionMotion on all3 original selector roots references existing header,board,Drawings,arrows,Back/Close and four page groups. No layout/reparenting/art changes. Original132 action lists copied byte-for-value by target/method/mode/state/arguments into PictureSelectionButtonMotion.m_OnClick;Button.onClick points to Click. ObjectSwitcher source/config untouched.
- Opening:header slides down80px/0.42s,board and Drawings rise110px/0.42s,arrows enter from +/-140px/0.34s. Pictures pop0.25->1 OutBack1.7,0.28s with0.035s stagger after0.18s;10-tile total opening0.775s. Header breathes2.2%/1.7s;arrows punch16% once every3.2s with0.65s phase offset.
- Category arrows:only cards animate,no arrow press/scale motion. Old cards shrink to0.6/fade over0.10s,invoke original Next/Previous,then new10 cards spawn in0.595s with damped jelly0.075. Header/board/arrows/Drawings poses and tint remain unchanged;existing shell idle tweens pause and resume at the same phase. Category title/dots update through original activation without movement. New-category shine restarts separately. Input gates prevent repeated taps.
- Closing:header rises,board/Drawings descend,arrows exit to their sides;tiles shrink/fade in reverse order,total0.28s after press. Only then execute original Back/Close/picture action. Existing instant main-menu Back return preserved.
-120 scene-authored TileShine children use custom PictureTileShine MaskableGraphic:soft diagonal vertex-alpha band clipped to rounded tile bounds,white alpha0.4,no sprite/material replacement and raycastTarget=false. One sweep0.42s per tile,0.12s gap,0.5s start delay,loops sequentially. No Mask components added to pictures.
- All timing/distances/pulse/punch/shine controls exposed in Picture Selection Motion Inspector. Controllers cache original poses;press cancels ambient writers,disable/reopen kills/reset tweens and hides shines. Uses unscaled time.
- Verification:161 Play assertions across all3 selectors,all4 categories/Next/Previous wrap,opening directions/stagger,actual shine mesh/bounds,input gates,Inspector timing,Back/Close,interruption and deferred picture action via runtime stub (no drawing progress touched). Three additional sequential-shine checks and real-time timescale0 opening passed. Native2560x1440 shine preview reviewed. No new compilation/runtime script errors;known ReferenceFillImageManager/unset DrawingImage messages remain.
- Scope399 existing scene blocks changed/759 added/zero deleted;all within3 selectors.120 RectTransform changes are only child lists for new shine;zero original geometry/Image block changes.132 original action lists match baseline;zero missing scripts/shine raycast targets. Scene saved;Play stopped. Evidence Temp/SelectorMotion;backup Temp/restore/SelectorMotion. No actual picture-progress navigation/device/player build tested in this task.
- Confirmed-flow revision:MainMenuMotion,PictureSelectionMotion,PictureSelectionButtonMotion updated;scene only adds Picture Jelly0.075 and Category Exit Scale0.6 in3 controller blocks,all callbacks/layout identical.171 Play assertions passed for ordered menu-close/selector-open,selector-close/opaque-jelly-return,cards-only categories across all4 page types,phase-preserving shell idle,input gates,Back/Close and deferred picture action via runtime stub. Real-time timescale0 return passed;native no-fade return screenshot reviewed. Evidence Temp/MenuSelectorFlow;backup Temp/restore/MenuSelectorFlow. No actual drawing/progress or device/player build invoked.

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
| Footer buttons move to center | FooterActions frame/anchors and MainMenuAnimationController viewport-to-parent conversion; do not restore legacy Animators. |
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
All3 modes now use PaintPens/PremiumV1 named sprites (source PNGs approved2026-12-26) with identical mapping by button name: Solid=Paint_Brush, Crayon=Paint_CrayonBlue, Spray=Paint_PencilGreen, Marker=Paint_MarkerPink, Pencil=Paint_CrayonYellow. Color Fill/Drawing received sprite-reference-only replacements; existing sizes, anchors, offsets and behavior retained. Both native wide toolbar previews checked. Scene diff exactly10 m_Sprite lines.











## Choose a Letter motion (current)

- Assets/Scripts/UI/ChooseLetterAnimationController.cs on AlphabetSelectionPanel owns presentation;ChooseLetterButtonMotion proxies retain27 original action lists. Existing AlphabetLessonButton lesson assignments/tracing source stay intact. Number selection unchanged.
- Authored ReferenceContent/LetterGridMotion is an identity2560x1440 parent of Board and26 original tiles;their geometry/anchors retained. Header/Back/instruction remain outside the grid. Each letter has a sprite-clipped shine and low-opacity gold outline/glow overlay,all decorative raycasts off.
- Entrance1.355s:Back slides from actual viewport-left,header drops above with OutBack,grid.96->1,A-Z .45->1/.28s OutBack from.18 with.025 stagger;instruction fades last/.22s. Offscreen positions adapt to root Canvas viewport in parent space.
- Random jelly.035/.55s every4-7s;sequential gloss14%/.55s/.9 gap. A shared idle gate permits one letter effect at a time.2 retained tweens restart each cycle;press clears idle and last release reschedules it. PictureTileShine retains mesh buffers (1000 warm draws0 managed bytes).
- Selection.07 squash+.18 pop1.06/glow.65+.05 hold,then.35 reverse-grid shrink/fade and shell exits;original tracing action after.65s. Back short press+exit.5s. Root IsReady/blocksRaycasts lock competing taps while interactable stays true.
- Existing Bubble Pop(.168s) plays softly at.18*current global volume Slider through new canvas-owned ChooseLetterSelectionAudio (no playOnAwake). Source remains active after selector hides to finish sound. Existing mute respected. Baked shared clouds remain static.
- Root Inspector exposes global/per-animation enable switches,entrance durations/stagger,bounce,jelly intensity/duration/random intervals,shimmer duration/delay,selection scale/glow/bounce,exit and sound. Switches apply on opening/selection;component-disabled fallback preserves navigation.
-363 isolated Play assertions+612 native checks at4 sizes passed;108 control-center hits. Saved-source reload verified26 A-Z lesson/OpenLesson bindings and Back actions after restoring authoring event overwrite.62 existing lesson configs unchanged.15 shared-shine regression meshes equivalent;final entrance/selected visuals reviewed. No live production tracing/progress/device build.
- Evidence Temp/ChooseLetterMotion;backup Temp/restore/ChooseLetterMotion. Original27 callbacks moved to proxy m_OnClick;edit destinations there. Apply SerializedObject changes before migrating an event to avoid replacing its persistent calls with an earlier empty snapshot.

## Choose a Number motion (current)

- NumberSelectionPanel uses the same ChooseLetterAnimationController/ChooseLetterButtonMotion as alphabet selection,configured with10 items in numeric order. No runtime code changes. Existing number art/lesson data/scaler/layout retained.
- Content/NumberGridMotion is an identity parent for Board+10 original tiles. Header/Back remain outside;new bottom TMP prompt matches alphabet style. Sprite-clipped shines andselection glow overlays reuse existing authored alphabet effects withnumber sprites.
- Entrance1.09s:Back from left/header above,grid pop,1–10 .45->1/.28s OutBack/.04 stagger from.18,instruction last. Same one-owner pooled idle jelly/gloss. Selection.6s,Back.45s,normal close.3s before original callbacks.
- Shared existing ChooseLetterSelectionAudio/Bubble Pop/master volume ref reused. Original10 Number_X.asset/OpenLesson actions andBack->GuidedCategoryPanel preserved in proxy m_OnClick lists.62 lesson configs unchanged.
-128 isolated Play checks+292 native checks at4 sizes passed;44 center hits. Fresh saved-source bindings verified. Source scope36 semantic old blocks/183 added/0 deleted,zero original Image/geometry changes. No live tracing/progress/device build.
- Evidence Temp/ChooseNumberMotion;backup Temp/restore/ChooseNumberMotion. Root Inspector exposes same timing/strength/enable settings as alphabet selection.

## Calm tracing motion (current)

- Mode4DrawingPanel and NumberDrawingPanel use TracingScreenAnimationController;Back/Reset use TracingControlButtonMotion. Core screenMotion optional hook gates pointer processing and defers original demo/navigation/reward.
- Identity Content/BoardMotion holds original BoardPaper+TracingCard;GuidePresentation holds original glyph/guide objects.600x600 tracing frame,art and coordinates unchanged. Content foreground CanvasGroup fades all content on exit,including existing reward. Root AlphabetBoardLayout still owns responsive fit.
- Opening .6s,board down20/.97->1/.4 OutCubic;heading +10 after.1,guide fade .4-.6,controls stagger.06. No board/glyph idle or reward motion. Heading accents baked/static.
- Start-dot halo only after3.5s inactivity;any tracing touch stops it. Reset RequestReset fades ink .18 then calls original ResetTracing. Back Close blocks input immediately and invokes original selection after.26. Completion .7 gold outline/star/corners precedes existing reward.
- Inspector exposes timings,distances,scales,halo and completion toggles/strengths. Unscaled DOTween sequences kill/reset on disable/destroy/reopen. Original Back callbacks retained;only2 Reset callback methods wrapped.
-135 isolated Play checks,352 native checks+100 coordinate mappings across4 sizes,actual timeScale0 passed. Source42 old blocks/94 added/0 deleted,no original Image/geometry changes. Fresh bindings verified. No device build/live production flow. Evidence Temp/TracingScreenMotion,backup Temp/restore/TracingScreenMotion.

## Paint screen motion (current)

- Actual saved path Canvas Alphabet Selection/DrawingPanel. PaintScreenAnimationController owns CanvasGroups on existing objects;no hierarchy or geometry changes. Original disabled AlphabetBoardLayout remains disabled;CanvasScaler remains Expand2560x1440.
- Opening1.04s:title up/soft bounce+elastic scale,Back left,palette dock+25 colours reading-order stagger left,BrushSize left,Settings right,5 pen slots right/.07 stagger,eraser/Undo right+small scale pop. Inner brush transforms still belong to existing selection coroutines.
- BG board20px rise/.97->1/.4 OutCubic;Drawings fade .4-.6. Reverse-direction closing.466s;art fades .15 then board10px down/.98/.22. No idle loops.
- BackButton.onClick routes PaintScreenNavigation.Click;exact original5 actions are in its m_OnClick andrun after exit. Settings retains original overlay actions. Existing functions/art/brush mappings unchanged.
- Presentation gates inDrawingManager andColoringModeBridge block strokes during transitions andwait for held pointer release on unlock. UI lock keeps original normal colours rather than grey disabled tint;cached ColorBlocks restored.
- Controller Inspector:duration/stagger/distance/easing/elastic period/bounce/squash/scales/global toggle. All owned tweens kill/reset on disable/reopen/destroy.
-110 isolated Play checks,456 native checks+136 control hits at4 sizes passed;actual timeScale0 andInspector duration change passed. Two visual review passes+Play capture. No device/full production flow test. No user progress writes.
- Scene scope41 old blocks/42 added/0 deleted;all original Rect/Image/gameplay configs unchanged,one original Back event moved intact. Evidence Temp/PaintScreenMotion,backup Temp/restore/PaintScreenMotion.

## Fill / Drawing screen motion (current)

- Both Canvas GuideMode Drawing Panel/FillModePanel andMode3Panel reuse PaintScreenAnimationController/PaintScreenNavigation. Existing ReferenceContent design2560x1440 andresponsive root/Scaler retained. Original hierarchy/transforms/art unchanged.
- Same opening1.04s/reverse exit.466s asPaint:header above,Back/palette dock/25 colours/slider left,Settings/5 outer pen slots/eraser+existing refresh action right. Legacy brush selection still owns inner transforms.
- BG board20px/.97/.4 OutCubic,art .4-.6 reveal;close art .15 then BG10px/.98/.22. Mode3 Drawings remains original BG sibling;no reparenting. ReferenceCard incompanionArt fades alongside drawing without motion.
- Controller optional filling/freeDrawing refs gate ImageFillManager/Mode3Manager;configured Fill also binds existingColoringModeBridge. Unlock requires held-pointer release. Paint null defaults remain supported. Original5 Back actions perpanel stored inproxy m_OnClick;othercallbacks unchanged.
-199 isolated Play checks+110 Paint regression passed;912 native checks/272 hits at4 sizes passed;actual timeScale0 andPlay screenshot verified. No user progress writes/device/full production flow orMode3 persistence regression.
- Scene83 original blocks/85 added/0 deleted;0 original Rect/Image/gameplay-config changes. Paint bindings unchanged. Evidence Temp/FillDrawingMotion,backup Temp/restore/FillDrawingMotion.

## Premium picture-selector refinement (current)

- All3 existing PictureSelectionMotion controllers now use authored premium settings. No UI/assets/hierarchy changes ornew controllers. Earlier selector timings above superseded.
- Opening.855s:header fromviewport top,Back/Close fromleft/right;board25px/.97/.4 OutCubic,Drawings rise/fade;cards.9->1/rise18/.32s/.035 stagger,OutBack.65/.018 jelly.
- Click.96->1.025/.18 then.36 reverse exit,total.54 beforeoriginal actions. Tile reverse stagger .015,scale.94/down/fade;header up,board down,controls respective directions.
- Category exit.94,thennew-card softer spawn. Original Next/Previous wrap andshell ambient phase preserved;sequential shines unchanged. Global animationsEnabled skipsmotion while retaining immediate original callbacks;additional Inspector easings/rise/overshoot/selection controls. Pointer release requires actualpress.
-348 isolated Play assertions+528 native checks/168 center hits at4 sizes passed;actual timeScale0 andPlay capture verified. Source3 controller blocks only,0 added/deleted;132 original eventlists/120 thumbnails/all geometry unchanged. Fresh binding reload passed. No user progress/device/full production navigation.
- Evidence Temp/PremiumSelectors;backup Temp/restore/PremiumSelectors.

## Approved Level Complete (current)

- SampleScene2 / Canvas GuideMode Drawing Panel / LevelCompletePanel. AuthorednestedCanvas sorting200 withopaqueaspect-cover background,responsiveReferenceContent,independentpanel/title/subtitle/frame/Replay/Next/CloseImages andconnectedConfettiFullscreen instance. Initiallyinactive.
- ONLYPaint/Fill lower-rightLevelCompleteNextButton atdesign(1090,-620),340x125;existinglayout/tools/events retained. Sharedscreenmotion optionalcompletionButtons animatesnewcontrols;Mode3empty.
- LevelCompleteEntry gatespainting,LevelCompleteArtwork reusesactualcurrentinktexture+configuredoutline/mesh;no screenshot,assetwriting,UIcreation. Readonlymanagergetters handlereentrybeforeasyncinitialization.
- Replay/Close preserveexistingpixels/Undo/currentselection. PanelNext usesoriginalBack actions aftercardfade;opaqueBG preventsdrawingflash whileoriginalscreenexits,thenfadesoverselector. .35s pop/.22s close,unscaledtweencleanup.
- Sprites Assets/Mode4/sprites/LevelComplete;seeREADME/PROMPTS. Built-inimagegen,8 stableSpriteEditor slices;no bakedapple/confetti. ApprovedReference retainedonlyasdesignreference.
- Confetti sourceprefab unchanged;sceneinstance overridesmanual/unscaled/rootloop45/s,side24burstsnonlooping,raycastsoff. Optionaltrailsdisabledonlyhere afterrealvendortrailindexerrors. 3.5s timeScale0 loop129particles/0 errors verified.
-110 isolatedPlay assertions/0 addedUIobjects;124 nativechecks,20 hits,64 UVmappings at4 sizes passed. Source7 oldblocks/86new/0deleted;originalImages/events/geometry unchanged. No userprogress/device/fullproductionflow. Evidence Temp/LevelComplete;backup Temp/restore/LevelComplete.

### Level Complete latest compact reference
Latest userreference supersedes previousframeexclusion. InSampleScene2,LevelCompletePanel nowusesReferenceMatch/{Title,Subtitle,Replay,Next}.png sprites withpreservedaspect,wideheader,compactframedpreview andbalancedfooter. Originalatlas/background/frameart retained. Panel2060x1300@(0,-45),frame1330x750@(0,-45);allgameplay/callbacks andliveart unchanged. SeeReferenceMatch/README.md andPROMPTS.md. Native56 layoutchecks passed at4resolutions;Temp/LevelCompleteReference evidence.

### Completion artwork containment
LevelCompleteArtwork nowcontainsactualcolours withnaturaltextureaspect forlegacyandmatchingpaper/mesh/outlinecomposition forconfiguredpictures. ArtworkArea stretchanchors+50unitinset;FitInParent retained. Previewreferenceslivetextures andflusheslaststroke beforedisplay;Clear doesnotdestroy/reset source. OnlyArtworkArea Rect1940415241 changesinscene;frame andallcontrols unchanged. Native866 checks/32renders at4sizes passed;Temp/LevelCompleteArtwork evidence.

### Adaptive completion frame (latest)
White side gutters are removed by fitting ArtworkFrame itself around the full live image. Scene-authored ArtworkFrameSlot reserves the previous1330x750 rectangle; frame stays centered within it. LevelCompleteArtwork.frame/frameLimit reference the frame and slot; padding comes from ArtworkArea offsets (50units per edge). Existing FitInParent fills that inner area exactly. Clear restores maximum frame size. No new sprites or runtime UI objects; navigation, player texture, colours and UVs unchanged. Native1073 checks/32renders passed; Temp/LevelCompleteFrameFit evidence.

### Level Complete premium motion
LevelCompletePanel now has6 serialized motion pieces/CanvasGroups. Opening .78s card pop/rise →title/subtitle→drawing slot→Replay/Next/Close; tap squash/release plus reverse exit .515s. Root/group locks prevent competing taps. Next retains the opaque background until source navigation hides its live texture, then fades .22s. All authored poses restored on hide. Inspector exposes global/tap toggles,timing,easing,offsets,scales and overshoot. Original drawing fit/layout/sprites/events unchanged. 523 isolated Play assertions +4-size native pose checks passed; real-clock pause smoke interrupted,not counted as pass. Temp/LevelCompleteMotion evidence.


## Premium pen sprite replacement (2026-12-26)
- Paint/Fill/Mode3 use5 transparent approved PNGs in Assets/NewUI/PaintPens/PremiumV1; original ApprovedTools.png/meta retained unchanged. Source bytes/alpha match ArtPreviews/PremiumPens/v1. Full prompts/source paths in preview manifest; no raster edits.
- One named Sprite Editor slice per PNG uses content bounds+8px edge padding; provider registers stable name/ID pairs. Metadata removes empty canvas margins while keeping visible tips/ends.4096 max/uncompressed/bilinear/no mipmaps/no readable CPU copy; no silent source resizing.
-15 existing Image.sprite refs only; preserveAspect=true/Simple unchanged, all original rects/anchors/scales/hit bounds/selection offsets/buttons/controller config untouched. Mapping above remains unchanged. No runtime changes.
- Persistent authoring: WeDrawPremiumPensSetup.Build on clean SampleScene2 (menu wrapper ApplyMenu); original sprite IDs remain stable on rerun. QA helper archived outside Assets.
-543 native checks,60 center raycasts,12 renders at4 landscape/tablet sizes; final saved15 refs reloaded,Console0 errors. Native geometry ratios prove no stretch and all pen quads onscreen. Existing2308 RectTransforms/377 Buttons/122 RawImages/11 controller configs unchanged. Exactly15 source m_Sprite lines changed. No Play/device build test. Evidence Temp/PremiumPens; backup Temp/restore/PremiumPens; durable applied preview ArtPreviews/PremiumPens/v1/Applied-Paint-2560x1440.png.


## Selected-pen Golden Glider (2026-12-26)
- First3 drawing panels each have SelectedPenGoldenGlider.15 existing pen Buttons each own preauthored PenSelectionFX root with3 non-raycast halo Images and1 non-raycast glider Image. Roots inactive in serialized scene; controller shows only actual selected index. Existing pen movement carries children automatically.
- Shader/material templates Assets/NewUI/PaintPens/GoldenGlider; preserves sprite aspect, clips gloss/twinkles to alpha, supports UI stencil/rect clipping and tint. One owned runtime material per active controller; independent DOTween cycle2.4s/sweep1.25s. Cleanup restores templates and kills loop on disable/destroy. Inspector settings exposed. No runtime UI creation.
- Actual configured/legacy brush state observed without changing Button actions. Read-only bridge queries and semantic eraser flags distinguish eraser from white paint. No drawing algorithms changed. Source pen importer filters Button Images to ignore overlays.
-872 isolated Play assertions +546 native visual checks/60 center hits/12 renders passed;6 save hashes unchanged.18 prior scene blocks changed only child/component lists +273 new blocks, original sprites/layout/events retained. QA archived outside Assets. No full production drawing/device test. Durable summary/scope ArtPreviews/SelectedPen/v1/AppliedEvidence; final serialized normalization static-verified after Unity connector disconnected.


## Selected-pen slide and scale (2026-12-26)
- SelectedPenGoldenGlider also owns original inner pen transforms. SelectedScale1.2,SelectedSlideDistance64 local units left,SelectionDuration.28,OutCubic slide/OutBack scale(.5 overshoot). All poses cached once/restored on disable; each pen owns its motion sequence, previous pen returns normally, rapid retargets kill only owned sequences.
- Existing managers/bridge Highlight methods skip their coroutines when presenter configured, so no competing writers; outer screen-entrance Slot animations remain independent. Glider/halos inherit pen transform. Inspector motion toggle/settings independent from glider toggle. No new scene UI or sprite changes.
-1212 isolated Play assertions +546 native visual checks/60 raycasts/12 renders at4 ratios passed. QA with physical input disabled prevents mouse-hover interference. Captures/reports in ArtPreviews/SelectedPen/v1/MotionEvidence; helpers removed from Assets. No device build/full production flow test.

## Smooth kids brush presets
- Paint, Color Fill and free Drawing use KidsBrushTexture/KidsBrushStroke: rounded dense strokes, subtle grain, preview-matched defaults and stable stationary ink; marker loop revisits can layer.
- Five swatches per palette now match approved kids defaults: paint red #F72320, marker blue #0190FD, pastel pink #FD53A1, pencil green #5AC42D, crayon yellow #FDD40B. Exactly 15 Image.m_Color lines changed in SampleScene2; other 60 swatches, authored poses/actions and all selection/entrance motion retained.
- Legacy pen slot names/enum values remain Solid, Crayon(or Fill Glitter), Marker, Spray, Pencil. Later manual colour selection keeps the medium. Free Drawing renders the first validated tap immediately.
- ArtPreviews/KidsBrushes/README.md contains the current actual Unity preview, approved concept, tests and limits.
