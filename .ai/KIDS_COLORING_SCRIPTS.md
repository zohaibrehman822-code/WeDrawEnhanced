# Imported Kids Coloring Scripts — Read-only Review

Reviewed: 2026-12-16. Project: M:/FunsolUnity/WeDrawEnhanced.
Root: Assets/Kids Coloring Game/Scripts. This is an imported, currently unintegrated system; prior first-five custom fixes were discarded by the user.

Historical snapshot: user later removed this imported folder. Its missing-SDK/import status below describes the review date, not the current local engine. Current implementation: .ai/PAINT_FILL_GUIDE.md.

## Scope and status

153 C# files inventoried by module/public APIs; central engine, input, data, navigation, lifecycle, save/history, setup/import and supporting feature connections inspected. No source, scene, prefab, SDK, purchase configuration or save changes were made. No Play test: imported scripts currently fail compilation because external dependencies are missing.

The imported root currently contains Scripts and Scripts.meta only. Referenced Scenes/MainMenu3.unity, Scenes/MainMenu3_Test.unity, Coloring/Editor/DrawingImportCatalog.asset and DrawingImportSettings.asset do not exist here. Existing active scene is Assets/Scenes/SampleScene2.unity; importing code alone does not wire its old panels to these controllers. Do not run setup menus blindly: several paths/hierarchies are hardcoded for the source project's scenes.

## Module map

| Module | Files | Role |
| --- | ---: | --- |
| Coloring/Core | 6 | Shared pixel painting, flood-fill maps/cache, history, region fill jobs, gallery composition/coverage. |
| Coloring/Input | 4 | Captured uGUI drag input, tap fill, touch tolerance and zoom/pan. |
| Coloring/Data | 7 | Drawing/palette definitions, brush libraries, gradients, unlock and motion settings. |
| Coloring/Persistence | 4 | Binary artwork saves, lifecycle flush, device gallery export/share. |
| Coloring/Gameplay | 3 | Optional timer, revive and one-time coin rewards. |
| Coloring/UI | 83 | Screen routing, selection, palette/tools, hints/tutorials, gallery, pause/settings, feedback and animations. |
| Coloring/Audio | 5 | BGM, SFX catalogue/manager and button sound policy. |
| Coloring/Editor | 25 | PNG import, drawing registration, scene installation and artwork/UI/audio setup tools. |
| Economy | 5 | Coin balance, rewards/spending, purchase offers/country availability. |
| Analytics | 6 | Screen/drawing/tool/language/purchase analytics adapters. |
| Manager + Editor | 5 | Loading/clock/frame animation/privacy helper and localization-font build optimization. |

## Actual mode semantics

The user-supplied DRAWING_AI_HANDOFF.md corrects the player-facing labels: Color Fill is TAP-TO-FILL, implemented by PaintDrawingButton -> PaintModeScreenController -> TapFillInput. Paint is DRAG-COLORING, implemented by ColoringDrawingButton -> ColorFillScreenController -> ColoringInput. Class/canvas names are historical and are the opposite of current menu labels. The earlier review inferred menu names from classes; that inference was incorrect.

Source-project gameplay scene per handoff: Assets/Kids Coloring Game/Scenes/MainMenu3_UI.unity; authoring scene MainMenu3_Test.unity. Handoff bindings were checked in the source project, but these scenes are absent in the current scripts-only import, so current scene integration has not been verified. Use input component + actual menu label when discussing modes. A copy of the handoff is .ai/DRAWING_AI_HANDOFF.md.

Both controllers load ColoringDrawingDefinition into ColoringSurface, set the matching outline layer/artwork aspect, switch selection/gameplay panels, start optional TimedDrawingSession, analytics/music and default brush category. Their drawing buttons reference definitions, controllers and progress thumbnails. Async preparation can precompute the next drawing's map before opening it.

ColoringDrawingDefinition is a ScriptableObject carrying display name, readable RegionSource, OutlineOverlay, thumbnail, stable PersistenceId, optional colored hint, background-coloring flag, per-mode timer values, required per-region coverage (default95%) and revive-clear choice. Timers of zero disable timing.

## Engine and input

ColoringSurface owns the transparent paint Texture2D/Color32 array, region labels/pixel lists, outline mask, coverage counts, history and rendering effects. It exposes artwork/stroke/fill/undo/save events consumed by presentation/tutorial/analytics components.

ColoringRegionMapCache identifies dark alpha-bearing outline pixels and four-neighbor flood-fills remaining cells. Edge-connected background is excluded unless enabled. One immutable map can be reused by the two modes; async preparation runs managed pixel work on a worker, publishes on Unity context and caps cache size at32MB. It invalidates on source revision/project changes and low-memory events.

Drag input captures one pointer ID, bypasses the drag threshold, converts screen position through the event camera to artwork UV, optionally resolves near-line touches, and begins a stroke. The stroke LOCKS to its starting region: Stamp writes only pixels whose region equals activeRegion. Radius-based interpolation joins drag samples; initial press stamps immediately. Zoom/pan cancels painting during gestures and uses the Input System for two-touch pinch/pan and desktop navigation.

TapFillInput handles click UV/touch assistance and calls FillRegionWithRipple. Fill changes one region; the shader animates the visual reveal. RegionFillBuffer reuses NativeArrays and a Burst IJobParallelFor batch implementation for region pixel arithmetic; history, events and Unity texture calls stay on the main thread. The surface falls back to regular fill when ripple resources are unavailable.

Supported engine styles: Crayon, Paint (soft blended edge), Glitter, Pattern, Stamp, Gradient and SpritePattern. Figma UI categories map through Styles={0,1,2,5,4,6}. FigmaBrushLibrary supplies sprites/colors/brush pixel data and optional GradientBrushPreset bindings, with color-space conversion for stamps. Erasing clears paint alpha while keeping outline pixels protected. A dirty flag batches texture uploads in LateUpdate.

ColoringHistory stores per-stroke before/after deltas, supports cancel/undo/redo and defaults to10 history steps. History is recreated on LoadArtwork; artwork persistence stores PIXELS, not the undo/redo stack. Do not promise undo survives reopening with this implementation.

## Navigation and presentation

FigmaGameplayActions routes categories/options, eraser, sizes, Next, Restart, Back/save and pause state. Default category can select a random unlocked option. Locked choices route through BrushUnlockPopup; category animation can temporarily disable brush interaction. Next prepares the next map asynchronously and guards against stale navigation requests.

FigmaGameNavigation switches menu/selection/gameplay and pauses/resumes the current game around shared Settings. FigmaPauseControls and presentation scripts handle pause/restart/home; restart/completion also reference the source project's ad service. GameplayResponsiveLayout uses authored2560x1440 slot rectangles, uniform scale, right docking and optional extra-width growth.

Progress, tutorials, small-region/ineffective-tap guidance, hints, brush indicators, animation/mascot/haptics/particles and sound react to surface/session events. Hint references use DrawingDefinition.ColoredHint; opening a hint suspends interaction. TimedDrawingSession checks coverage in EVERY required region; full coverage stops the clock, while the authored Next/Finish action confirms completion. Timeout blocks interaction and can show a coin-paid revive; optional clearing is definition-controlled. DrawingCompletionReward claims once per drawing persistence ID.

Gallery/progress thumbnails use saved paint + outline/artwork rendering. CompletedArtworkDownload/DeviceGallerySave/GalleryShare handle exports/platform adapters. This is separate from core painting.

## Save and economy contracts

ColoringSaveService writes Application.persistentDataPath/ColoringSaves/<sanitized PersistenceId>.kcgpaint: magic/version/dimensions/count + RGBA bytes. Latest in-memory revision is readable before disk completion. Async writes are serialized, superseded revisions skipped, and lifecycle can flush synchronously. Same definition ID means shared progress across modes; paths do not contain a mode prefix. No automatic compatibility with legacy WeDraw .dat files is shown.

CoinManager persists balance/reward claims; BrushUnlocks shares ownership across modes using stable unlock IDs or IAP pack IDs. Source integration directly references global Purchaser, TF.ADMOB.AdHandler, localized price labels and reward/interstitial callbacks. Analytics references Firebase; UI presentation references ParticleImage/DOTween/NiceVibrations. No purchase/ad/analytics actions were invoked in review.

## Dependencies and next-session entry

Compiler confirmed missing Firebase, UnityLocalizationKit, TF and AssetKits namespaces. Additional source requirements include DOTween, MoreMountains.NiceVibrations, Unity Input System, Burst/Jobs/Collections, TMPro/uGUI, Purchaser and gallery/share platform adapters. Resolve only the subset the user authorizes; do not install SDKs, change monetization or run editor installers merely to understand code.

For future drawing changes start at ColoringSurface + ColoringInput/TapFillInput + ColoringDrawingDefinition. For integration start at PaintModeScreenController/ColorFillScreenController and the existing destination scene; inspect DrawingSceneInstaller/SetupService before adapting authoring. For unrelated presentation changes read the specific UI script rather than all153 files.

