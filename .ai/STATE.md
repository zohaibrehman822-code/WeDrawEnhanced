# Current Project State

Memory initialized: YES
Active project: M:/FunsolUnity/WeDrawEnhanced (user explicitly confirmed this target).
Last updated: 2026-12-15

## Current Goal
- COMPLETE: refined all three picture-selection board/cross placements to the supplied screenshot; migration and original actions retained.

## Picture Selection Migration
- Canonical roots under Canvas GuideMode Drawing Panel: DrawingModeFruitsPanel (Paint), ImageFillModeMainPanel (Color Fill), Mode3FruitsPanel (Drawing). Removed from old Canvas by reparenting the original objects.
- Each retains 44 original Buttons, four ObjectSwitcher category pages and exact persistent callbacks/IDs. All three save inactive; menu saves active.
- Existing AlphabetBoardLayout uniformly fits 1600x900 composition. Direct core controls use fixed center anchors; top/corner paint is viewport-edge anchored and background covers viewport. Illustrated icons preserve aspect; board now uses a separate nine-slice sprite to match the narrower/taller reference without distorting corners.
- Destination stays reference2560x1440, width-match0, sorting100. Source legacy scaler and existing main menu/guided boards unchanged. No new runtime script/UI creation, assets/importers or animation edits.
- Native 2560x1440,1280x720,2340x1080 renders and 504 category/control center-raycast/bounds/uniform-scale checks passed. Play entry, Next/Previous, Back and Close passed for all three. Exact callbacks verified again after scene reload.
- Scene comparison: 492 changed serialized blocks all in migrated hierarchies/source-destination child lists; three added layout components, no deleted objects. Scene saved/clean, Play stopped; no temporary preview objects.
- Known existing ReferenceFillImageManager missing ImageFillManager error remains outside scope. Full drawing gameplay/device/notch tests not performed in this UI task.
- Latest placement: board size1035x665 at(0,-31), cross center(497,273), native aspect114x109.22; original 4-4-2 picture grid retained. Separate Boardd-1-Responsive.png uses border(80,45,60,45) and Image Sliced/PPU multiplier1400/1035; source board unchanged. All three share this setup.
- Placement checks: all three at2560x1440/2340x1080 plus Paint at1280x720 passed bounds, aspect-scale and center-raycast checks (392); center alignment within0.5 reference unit. Exact132 Button IDs/callbacks verified after reload. No new Play run needed for placement-only edits; previous route checks still apply.
- Placement backup Temp/restore/PictureSelectionPlacement; migration backup Temp/restore/PictureSelectionCanvas; captures/play-results in Temp/PictureSelectionCanvas.
## UI References
- .ai/UI_GUIDELINES.md: approved UI preferences, existing versus future new design workflow, responsive anchors/aspects, animation/layering preservation and native verification.
- .ai/UI_SETUP.md: current scenes/Canvases/panels, MainMenu FooterActions/modal special cases, Splash settings, assets/scripts and task entry points.
- Read the relevant UI reference after STATE/TASK for UI work; update it after changing saved implementation.

## Main Menu Canvas Migration
- Canonical menu: Canvas Alphabet Selection/MainMenuPanel in SampleScene2.unity; no MainMenuPanel remains under old Canvas. Original objects/serialized references retained; source/destination scalers unchanged.
- Target Canvas stays 2560x1440 Expand/sort100. Direct controls use fixed center anchors in reference units; original nine centers/IDs/persistent calls verified. Asset art uses Preserve Aspect.
- Existing background Image moved directly under menu with EnvelopeParent aspect cover and original overscan. BackgroundYellowSplash now fills viewport; top/corner paint edge-anchored. No runtime layout builder or script/asset changes.
- FooterActions is a fixed legacy reference frame (~829.29x466.48 at uniform scale3.086972), holding RateUs/MoreGamesButton/PrivacyPolicy. Preserve its normalized anchors: existing Animator clips write anchoredPosition.y=0 and would move footer buttons to center if flattened to center anchors. Animation assets unchanged.
- SettingOpenPanel and PrivacyPanel remain under old Canvas, with nested Canvas/GraphicRaycaster, overrideSorting=true and orders101/102. Sorting override was explicitly persisted while active; both save inactive. This keeps modals visible above migrated menu.
- Native renders at2560x1440,1280x720,2340x1080 passed center/identity/callback/bounds/aspect checks. Eight active top-hit centers, animated footer, Settings/Privacy open-close and all four mode entry/return flows passed in Play.
- SampleScene2 saved with menu active, Play stopped, background preference restored and temporary cameras removed. No MainMenu-filtered Console errors; device/notch untested.
- Backup Temp/restore/MainMenuCanvasMigration; before/after captures and runtime-results in Temp/MainMenuCanvasMigration.

## Main Scene Startup
- Canvas/LoadingPanel and its 22-object hierarchy (including heading/LoadingBarManager) removed from SampleScene2.unity; MainMenuPanel saved active, matching the old intro manager nextPanel target.
- Assets/Scripts/UI/GameManager.cs now guards both LoadingPanel SetActive calls, so its intentional null reference is safe. Existing legacy loading behavior remains available to other scenes with a panel assigned.
- LoadingDrawing remains a separate drawing-mode transition; not part of the removed startup intro. BackgroundMusic playOnAwake retained.
- Actual Splash -> build index1 test passed: old intro absent, MainMenuPanel visible, LoadMainMenu null-safe, no GameManager-filtered Console errors. Splash file unchanged.
- Backup Temp/restore/RemoveMainLoading. Play stopped, SampleScene2 saved/open; preview preferences restored.

## Splash Loading
- Scene Assets/Scenes/Splash.unity, Canvas Splash/LoadingScreen; saved editable UI recreated from Assets/NewUI/LOADING-1.jpg using separate LoadingPage sprites (not the full mockup).
- Canvas reference 2560x1440, Expand; fixed centered reference content, aspect-covered background/rainbow, edge-anchored corner paint. Logo/clouds/stars retain aspect.
- Assets/Mode4/scripts/SplashLoadingController.cs attached to Canvas Splash. Loading Seconds defaults 3; progressFill and percentageText reference saved UI. No runtime-created UI.
- Async preloads build index 1, displays the lower of timer and real preparation progress, waits for both, shows 100% for a frame then activates. Unscaled time; duration is a minimum.
- Enabled build order: Splash=0, SampleScene2=1. Assets/NewUI/LoadingPage/ProgressFill.png is a new 2x2 white primitive tinted blue; original artwork/importers preserved.
- Native layout checks passed 2560x1440, 1280x720, 2340x1080 for aspects/text/bounds/center. Actual runtime 1.5s test activated index1 at 1.69s with monotonic matched UI and no runtime UI creation. Splash-filtered Console errors: none. Device/build untested.
- Restored Loading Seconds=3, progress=0/0%, Play stopped, SampleScene2 open/saved, temporary cameras removed, background preference restored. Earlier DOTweenSettings edit retained.
- Backup Temp/restore/SplashLoading; previews/runtime-results Temp/SplashLoading. Chat workspace was WeDraw2.0 but user chose the connected WeDrawEnhanced; do not target the older workspace by mistake.

## Focused References
- For alphabet changes read .ai/ALPHABETS_GUIDE.md: canonical panels, approved flows/rewards, scripts, Inspector slots, artwork exceptions and change workflow.
- For number changes read .ai/NUMBERS_GUIDE.md: 1-10 paths/counts, shared class reuse, saved slots, padded 10, authoring caps and extension steps.
- These are primary current references; older group notes are historical detail. Scripts/assets/scene remain authoritative. MAP links both guides.

## Guided Navigation
- Scene: Assets/Scenes/SampleScene2.unity (Unity 6000.5.2f1).
- MainMenuPanel/CommingSoonMode is Mode4 entry: closes menu and opens Canvas Alphabet Selection/GuidedCategoryPanel.
- Category Alphabets opens canonical AlphabetSelectionPanel; Numbers opens NumberSelectionPanel. Number selection Back returns to category. Alphabet selection Back retains main-menu route.
- Alphabet board: Canvas GuideMode Drawing Panel/Mode4DrawingPanel. Number board: same Canvas/NumberDrawingPanel. Both saved inactive; all UI scene-authored, never built at runtime.

## Numbers 1-10
- Assets/Mode4/Data/Number_1.asset through Number_10.asset reuse AlphabetLesson, AlphabetLessonPanel, AlphabetLessonButton, tracing/reward/layout components.
- Selection: ten centered 220x180 buttons in 5 columns x 2 rows, pitch260/210, with existing title/Back. Each has one lesson callback.
- 1: straight down, Apple. Existing lesson asset unchanged.
- 2: upper-left around top curve, down-left, bottom bar right; continuous. Reward 2 Ducks (Duck.png).
- 3: upper-left around upper curve to middle-left, then lower curve to bottom-left; continuous. Reward 3 Balls (Ball.png).
- 4: top down-left then right continuously; lift; vertical stem down. Reward 4 Fish (Fish.png).
- 5: top-left down and around lower curve to bottom-left continuously; lift; top bar left-to-right. Reward 5 Kites (Kite.png).
- 6: upper-right around left, down and around lower loop, continuous; 6 Cats (Cat.png).
- 7: top bar right then down diagonal, continuous; 7 Mushrooms (Mushroom.png).
- 8: top-left arc -> lower loop -> upper-right arc back to top, continuous figure-eight; 8 Parrots (Parrot.png).
- 9: upper loop then right side down/bottom-left hook, continuous; 9 Yoyos (Yoyo.png).
- 10: 1 diagonal tip then stem down; lift; 0 from top counterclockwise; 10 Eggs (Egg.jpeg).
- User confirmed all flows, counting pictures, and ten-button layout. New number voice/success clips empty; existing shared celebration retained.
- Source Numbers/1.jpeg through 10.jpeg preserved. Derived *_Template.png, *_TraceMask.png, *_StrokeProgress.png in the same folder. Uniform square crop; 10 has a padded 2048-square template to preserve the full wide silhouette. No source importer/GUID edits.
- Enclosed counters excluded for 4/6/8/9/10. 4 stem/5 bar isolated. 6/8/9 use joined no-lift path sections and exclusive nearest-path masks to avoid progress ambiguity at loop junctions; closed-loop shortcut guard reused. 10 digits have separate masks.
- Ten saved CountingPicture children under number board Content/CompletionReward/RewardObject. AlphabetCompletionReward configures count, sprites and centered rows without creating objects. Child buttons tap same reward voice/animation.
- Count>1 hides the parent single Image/face. Returning to 1 restores original single apple and hides all count slots. Alphabet reward has no count slots and keeps existing behavior.
- Number title uses numeric count plus plural rewardWord; Next number for 1-9, Choose a number for 10. Rewards/balloons/audio/reset/navigation cancel as before.
- Editor: Mode4ExtendedNumberSetup.Build() creates missing 2-5 assets; BuildSixToTen() creates missing 6-10 assets then Mode4NumberSetup.Build() configures all contiguous available number lessons/buttons. Reruns preserve assets/Inspector edits and unique callbacks.

## Alphabet State / Constraints
- All 26 uppercase lessons still share one board; source/data and selection polish unchanged by this task.
- Glossy AlphabetSelectionPanel: mint-rim board, glossy sprites in sprites/SelectAlphabet; dedicated 2560x1440 Expand scaler, centered contents, aspect-preserved art.
- Guide Canvas also uses 2560x1440; AlphabetBoardLayout uniformly fits centered 1600x900 content, background covers viewport. Landscape phones are target. No runtime-created UI.
- Opening thumb never fills ink or rewards; per-lesson Demo Speed adjustable. Filled glyph moves left beside reward; five balloons on every genuine completion.
- Shared celebration plays before lesson Completion Voice; picture taps replay Completion Voice (Object Tap Voice fallback). Navigation/Rewrite cancel sound and animations.
- O/Q closed-loop shortcut guard retained. Original M/Y/Z source filenames retained; W uses padded square template and Whale uses full Whale_Reward sprite.

## Inspector / Important Files
- Number/Letter lesson assets: Reward Picture, Reward Word, Completion Voice, Object Tap Voice, Demo Speed.
- NumberDrawingPanel / Alphabet Completion Reward: Celebration Sound and ten saved countingPictures refs. Same shared sound on alphabet board.
- Assets/Mode4/scripts/Editor/Mode4NumberSetup.cs
- Assets/Mode4/scripts/Editor/Mode4ExtendedNumberSetup.cs
- Assets/Mode4/scripts/AlphabetCompletionReward.cs
- Assets/Mode4/scripts/AlphabetTracingController.cs, AlphabetTraceGraphic.cs, AlphabetLessonPanel.cs

## Latest Guided-Mode Verification (prior task)
- Actual Play pointers passed all 6-10 tutorials without ink/reward/audio, required continuous touch/lifts, closed-loop shortcut guards, completion/shared celebration, exact picture counts/taps, sequential Next and final Choose.
- 10 actual recompletion/Rewrite reset/audio cancellation passed. All ten button bindings/count resets passed, including restoring the single apple for 1; original A entry/title and Back routes passed.
- Eleven native selection control-center raycasts passed at 2560x1440. Selection and ten-Egg reward text/control bounds passed native Canvas/camera checks at 1280x720 and 2340x1080. 8 partial, 10 full reward and selection screenshots inspected.
- Masks nonempty/exclusive/full union; sampled paths inside glyphs. A-Z and Number1-5 assets unchanged; rerun preserves all ten number assets, one number board and one callback/button.
- No Mode4 source compile errors; existing unrelated ImageFill/JSON/render-settings issues remain outside scope. No physical device/build test.
- Saved scene, inactive defaults, Play stopped; temporary cameras removed and runInBackground restored. No commit/push requested. Earlier 2-5 uncommitted work preserved.
- Latest backup Temp/restore/Numbers6to10; evidence/results Temp/Numbers6to10. Earlier 2-5 evidence Temp/Numbers2345.
## Resume
- Await next request. Read TASK and the relevant guide, then only necessary source. Preserve user audio/art assignments and existing project changes.


