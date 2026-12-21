# Current UI Setup

Updated: 2026-12-21. Project: M:/FunsolUnity/WeDrawEnhanced, Unity 6000.5.2f1.

This file maps current saved UI. Use [UI_GUIDELINES.md](UI_GUIDELINES.md) for the implementation rules and future new-design workflow. Verify the live project/scene before editing; these project-relative paths belong to Enhanced.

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
- Five separate PNGs in Assets/Mode4/sprites/GuidedCategory:Panel,Header,AlphabetsCard,NumbersCard,Close. Static labels baked; original TMP title/labels retained inactive. Original2 Button blocks/callbacks identical. New Close hides category/shows mainmenu.
- Native2560x1440/1280x720/2340x1080:9 button center hits/bounds plus aspect/composition checks passed. Play Learn->category,Alphabets->original selector/Back,Numbers->original selector/Back,Close->mainmenu passed. Alphabet Back still mainmenu;number Back still category.
- Scope10 original category blocks changed,18 new;zero deletions/unrelated changes. No runtime code/scaler/settings/gameplay changes. Saved clean/menu active/Play stopped. Evidence Temp/GuidedCategoryUI;backup Temp/restore/GuidedCategoryUI.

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
- FooterActions retains the original829.29x466.48 space with uniform3.086978 scale and normalized button rectangles. Three footer Animator components removed by the approved DOTween change; controller/clip assets retained. MainMenuMotion converts entrance/exit offsets into this smaller coordinate frame.
- Foreground Images are Simple /Preserve Aspect with uniform ancestors. Only buttons raycast; logo/background decoration do not.
- Background Android override corrected to4096 max /RGBA32 /uncompressed: the prior override downsampled to2048 and added visible compression. Source PNG unchanged.
- Verified native Canvas renders2560x1440,1280x720,2340x1080;24 center hits and aspect checks passed, composition frame2560x1440 at each. Native/wide previews inspected. All9 Button serialized snapshots match baseline.
- Play: three classic selections and Back; Learn -> category -> alphabets -> Back; Settings Close and Privacy GotIt passed. Six source global center hits passed; footer animated positions stayed near the intended baseline.
- Scene saved clean, menu active, Play stopped. Backup: Temp/restore/MainmenuApproved. Evidence/temporary authoring scripts: Temp/MainmenuImplementation. No runtime scripts added; physical device/notch/build untested. Existing unrelated ReferenceFillImageManager error remains.

### Modal behavior

SettingButton opens SettingOpenPanel; its Close returns to the unchanged menu. FooterActions/PrivacyPolicy opens PrivacyPanel; CloseButton/GotItButton hide it. Three classic-mode buttons hide MainMenuPanel and show the original selection objects now under GuideMode Canvas; their Back actions retain the same menu reference. Mode4 enters the category/alphabet route and returns via the existing selection Back.

### Main-menu DOTween motion (2026-12-19)

- Latest confirmed return flow supersedes the earlier instant-Back fix: initial main-menu entrance retains its fade;every later OnEnable replays the same jelly/slide entrance with all element alpha fixed1 (no opacity tween). Main-menu closing completes before selector activation;selector closing completes before main-menu return opening. Timings remain in MainMenuMotion Inspector.
- Input gating uses IsReady plus CanvasGroup.blocksRaycasts;interactable stays true during motion. Setting interactable=false applies Button disabled tint/half-alpha,which caused a visual fade even when CanvasGroup alpha was1. Native rendered Button alpha during return verified1 for all8 controls.
- MainMenuMotion on MainMenuPanel owns serialized references to ReferenceContent CanvasGroup,logo/settings,four cards and three footer buttons. Inspector groups Logo/Card/Settings/Footer Entrance expose delay,duration,stagger,start scale,slide,ease,overshoot,jelly. Changes apply next opening. Defaults:logo0.45s OutBack/cards0.4s from0.85 with0.08s gap starting immediately/settings0.3s/footer0.35s with0.04s gap. Total entrance0.67s. Cards combine OutBack overshoot2.4 and damped squash/stretch jelly0.09 in a single scale writer. Closing0.24s plus reverse card stagger0.02s(total0.30s),slide-24/scale0.96/ease adjustable. Background/scaler/layout/sprite assets unchanged.
- MainMenuButtonMotion on eight visible original Buttons provides pointer-down/cancel/click feedback0.18s at scale0.94 (both adjustable on MainMenuMotion) and serialized m_OnClick containing the exact original action list. Button.onClick now calls this component's Click method;edit destination actions in the motion component. Original hidden BackButton remains unchanged.
- Four cards invoke original actions after closing;Settings/Privacy invoke after press without closing the menu. RateUs/MoreGames originally have empty action lists;no external links invented. Opening/closing block input,rapid taps resolve to one destination,disable/reopen cancels tweens and restores poses. All motion uses unscaled time.
- Idle Motion Inspector group enables/disables motion and sets logo float7px/2s half-cycle,cards float5px/2.2s+1.2% breathing,footer2% breathing/1.8s,phase stagger0.17s. Press pauses scale idle,cancel/overlay action resumes it;closing/disable kills all loops and resets poses.
- Revised Play:65 assertions cover jelly deformation,stagger,Inspector values changing actual duration,press/idle ownership,reverse closing,all4 routes/Back,overlays,interruption;real-time timescale0 opening also passed. Native2560x1440 entrance/settled captures reviewed. Revision changes only MainMenuMotion scene block;callbacks/layout unchanged. Evidence Temp/MainMenuJelly;backup Temp/restore/MainMenuJelly. Original wiring proof Temp/MainMenuMotion. No new compiler/runtime script errors;no device build.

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
| Footer buttons move to center | FooterActions frame/anchors and MainMenuMotion local offset conversion; do not restore legacy Animators. |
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










