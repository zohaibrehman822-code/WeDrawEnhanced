# Kids Coloring Game: Drawing and Color Fill AI Handoff

This is a standalone project brief for an AI working on the Unity game **Kids Coloring Game**. Use it to locate the relevant scripts and understand how pictures are authored, colored, and saved. It describes the existing system. Use the user's current request to decide what to change.

## Project locations

- Product scripts: `Assets/Kids Coloring Game/Scripts/`
- Drawing subsystem: `Assets/Kids Coloring Game/Scripts/Coloring/`
- Gameplay scene in Build Settings: `Assets/Kids Coloring Game/Scenes/MainMenu3_UI.unity`
- Drawing authoring scene used by the setup tool: `Assets/Kids Coloring Game/Scenes/MainMenu3_Test.unity`
- Drawing definition assets: `Assets/Kids Coloring Game/Coloring/Drawings/`
- Generated line art and outline PNGs: `Assets/Kids Coloring Game/Art/Coloring/Drawings/Generated/`

## The two modes

The scene and class names predate the current menu labels. Use the actual input component to identify the mode. These bindings were checked in the gameplay scene in the Unity Editor.

| Player-facing mode | Actual input | Scene canvas and panel | Runtime path |
|---|---|---|---|
| **Color Fill** | One tap fills a connected shape | `Canvas Paint Drawing` → `Paint Mode Panel Figma` | `PaintDrawingButton.cs` → `PaintModeScreenController.cs` → `TapFillInput.cs` → `ColoringSurface.cs` |
| **Paint** | Drag a brush to paint freehand within a region | `Canvas Color Fill Drawing` → `Color Fill Panel Figma` | `ColoringDrawingButton.cs` → `ColorFillScreenController.cs` → `ColoringInput.cs` → `ColoringSurface.cs` |

## How a drawing works

1. A drawing card points to a `ColoringDrawingDefinition` asset. The definition supplies the region source texture, transparent outline, thumbnail, stable save ID, background-coloring option, optional colored reference, per-mode timers and completion settings.
2. `FigmaPictureSelectionMotion.cs` and `FigmaDrawingTransition.cs` handle opening the artwork. The selected mode's screen controller loads the region source and outline. It passes the same `PersistenceId` for a drawing in both modes, so they share its saved coloring.
3. `ColoringRegionMapCache.cs` identifies dark outline pixels and groups the remaining pixels by four-way connectivity. If background coloring is disabled, it excludes regions touching the image edge. `ColoringSurface.cs` uses the map to constrain coloring and reuses prepared region data.
4. **Color Fill:** `TapFillInput.cs` converts a tap into artwork coordinates and calls `ColoringSurface.FillRegionWithRipple`. Touch assistance can snap a near miss to an unfinished small detail. `RegionFillBuffer.cs` provides the Burst-backed fill path for large regions.
5. **Paint:** `ColoringInput.cs` calls `ColoringSurface.BeginStroke`, `ContinueStroke` and `EndStroke`. A stroke stays inside its starting region. `ArtworkZoomPan.cs` prevents painting during navigation gestures in both modes. `DrawingTouchAssistance.cs` helps resolve touches near outline boundaries.
6. `ColoringHistory.cs` keeps pixel changes for Undo/Redo. `ColoringSaveService.cs` and `ColoringSaveLifecycle.cs` handle persistence. `DrawingProgressThumbnail.cs`, `SavedDrawingCoverage.cs` and `GalleryArtworkRenderer.cs` use saved art for thumbnails, completion indicators and Gallery visuals.

## How to add artwork in the Unity Editor

1. Open `MainMenu3_Test.unity` in Edit Mode. The setup service is explicitly scoped to this scene, so changes made there should not be assumed to appear in the build scene.
2. Open **Kids Coloring Game → Drawing Setup**. Supply a black-outline source PNG, give it a display name, and select whether the background is colorable. An existing definition can be reused.
3. Choose **Add to Both Modes + Gallery**. `DrawingSetupService.cs` checks the catalog for reuse. For new artwork, `DrawingArtworkImporter.cs` fits the picture to the shared import dimensions while preserving its aspect ratio and produces the line-art source, transparent outline and definition. `DrawingImportSettings.cs` holds the shared settings. The default dimensions in code are 1672 × 940.
4. `DrawingSceneInstaller.cs` connects the definition to both mode selectors, progress thumbnails and the Gallery. Existing drawings retain their asset identity and save IDs. To update the full ordered collection or drawing boards, use **Apply Collection + Board** in the same window.
5. Check the intended scene before shipping a drawing change. Confirm that both selector cards open the correct definition, the outline and paint layers align, and existing saves still restore.

## Script index

The folders below are relative to `Assets/Kids Coloring Game/Scripts/Coloring/`, except where noted. Each group includes the scripts to inspect when working on that feature.

| Area | Folder | Scripts |
|---|---|---|
| Region map, coloring, undo and coverage | `Core/` | `ColoringSurface.cs`, `ColoringRegionMapCache.cs`, `RegionFillBuffer.cs`, `ColoringHistory.cs`, `SavedDrawingCoverage.cs`, `GalleryArtworkRenderer.cs` |
| Input, zoom and touch assistance | `Input/` | `ColoringInput.cs`, `TapFillInput.cs`, `ArtworkZoomPan.cs`, `DrawingTouchAssistance.cs` |
| ScriptableObject data and brush presets | `Data/` | `ColoringDrawingDefinition.cs`, `ColoringPaletteDefinition.cs`, `FigmaBrushLibrary.cs`, `GradientBrushPreset.cs`, `BrushUnlockSettings.cs`, `FigmaBrushSelectionMotion.cs`, `PaletteSwitchMotionSettings.cs` |
| Mode, drawing cards and transitions | `UI/` | `FigmaGameNavigation.cs`, `ColorFillScreenController.cs`, `PaintModeScreenController.cs`, `ColoringDrawingButton.cs`, `PaintDrawingButton.cs`, `DrawingSelectionLayout.cs`, `DrawingProgressThumbnail.cs`, `FigmaPictureSelectionMotion.cs`, `FigmaDrawingTransition.cs`, `TransitionPanelShimmer.cs` |
| Brush, palette, sticker and eraser controls | `UI/` | `FigmaGameplayActions.cs`, `ColoringToolbar.cs`, `PencilColorSelector.cs`, `EraserControls.cs`, `FigmaSizeChooser.cs`, `DrawingBrushIndicator.cs`, `BrushPaletteTabs.cs`, `FigmaBrushOption.cs`, `FigmaBrushSelectionVisual.cs`, `FigmaBrushSelectionSpacing.cs`, `FigmaPaletteSwitchMotion.cs`, `FigmaSelectedBrushRipple.cs`, `FigmaStickerSelectionFeedback.cs` |
| Brush locks and unlocks | `UI/` | `BrushUnlocks.cs`, `BrushUnlockPopup.cs`, `BrushUnlockCelebration.cs`, `FigmaBrushCategoryLock.cs`, `LockedBrushTapFeedback.cs`, `UnlockOfferPanelMotion.cs` |
| Reference, tutorial and idle hints | `UI/` | `DrawingHintHold.cs`, `FillModeFirstVisitTutorial.cs`, `PictureSelectionFirstVisitTour.cs`, `SmallRegionIdleReminder.cs`, `HintIdleReminder.cs`, `IneffectiveTapGuidance.cs`, `GameplayFoxPeek.cs`, `NextButtonFirstCompletionGuide.cs` |
| Board layout and feedback | `UI/` | `FramedArtworkLayout.cs`, `GameplayResponsiveLayout.cs`, `GameplayEntranceMotion.cs`, `DrawingProgressFeedback.cs`, `UndoFeedback.cs`, `GameplayJuiceController.cs`, `GameplayHapticsFeedback.cs`, `GameHaptics.cs` |
| Timer, revive and completion reward | `Gameplay/` | `TimedDrawingSession.cs`, `RevivePanelController.cs`, `DrawingCompletionReward.cs` |
| Pause and completion presentation | `UI/` | `FigmaPauseControls.cs`, `PauseGameplayPresentation.cs`, `PausePanelMotion.cs`, `PauseButtonEffects.cs`, `PauseSparkleGraphic.cs`, `FigmaLevelCompleteControls.cs`, `LevelCompletePanelMotion.cs`, `CompletionConfettiLoop.cs`, `RandomCelebrationMascot.cs` |
| Save, share and device export | `Persistence/` | `ColoringSaveService.cs`, `ColoringSaveLifecycle.cs`, `DeviceGallerySave.cs`, `GalleryShare.cs` |
| Gallery and artwork feedback | `UI/` | `ArtGalleryController.cs`, `FigmaArtGalleryController.cs`, `GalleryFrame.cs`, `FigmaGalleryFrame.cs`, `GalleryArtworkPreview.cs`, `GalleryFrameReveal.cs`, `GalleryLayout.cs`, `GallerySafeArea.cs`, `SaveToGalleryFeedback.cs`, `CompletedArtworkDownload.cs`, `ArtworkDownloadFeedback.cs` |
| Drawing creation and scene binding | `Editor/` | `DrawingSetupWindow.cs`, `DrawingSetupService.cs`, `DrawingArtworkImporter.cs`, `DrawingImportSettings.cs`, `DrawingImportCatalog.cs`, `DrawingSceneInstaller.cs` |
| Collection, boards, thumbnails and Gallery setup | `Editor/` | `DrawingCollectionSetup.cs`, `DrawingBoardSetup.cs`, `DrawingThumbnailSetup.cs`, `ArtGallerySetup.cs` |
| Mode, gesture, timer and demo setup | `Editor/` | `MainMenu3ColorFillSetup.cs`, `MainMenu3PaintModeSetup.cs`, `DrawingAccessibilitySetup.cs`, `TimedDrawingSetup.cs`, `ColoringDemoSetup.cs`, `DragonTestDrawingSetup.cs` |
| Brush, eraser and palette authoring | `Editor/` | `FigmaBrushArtworkSetup.cs`, `FigmaBrushColorSetup.cs`, `FigmaBrushOptionEditor.cs`, `GradientBrushPresetEditor.cs`, `EraserSetup.cs`, `PalettePresentationSetup.cs` |
| Audio during drawing | `Audio/` | `GameSfx.cs`, `SfxAudioManager.cs`, `SfxButtonPolicy.cs`, `BgmMusicManager.cs`, `BgmMenuMusicTrigger.cs` |
| Audio and coin presentation setup | `Editor/` | `SfxAudioSetup.cs`, `BgmMusicSetup.cs`, `CoinPresentationSetup.cs` |

Related systems under `Assets/Kids Coloring Game/Scripts/` include `Analytics/DrawingAnalytics.cs`, `Economy/CoinManager.cs`, `Economy/CoinBalanceDisplay.cs`, `Economy/CoinHudVisibility.cs`, `Manager/CartoonClockShake.cs`, and `Manager/UISpriteFrameAnimation.cs`. `Coloring/UI/BannerPanelVisibility.cs` also participates in the drawing transition's ad window. These are supporting systems outside the paint/fill engine.

## Where to start when changing something

| User asks for | Start here |
|---|---|
| A new drawing, a new thumbnail, or a collection edit | `DrawingSetupWindow.cs`, `DrawingSetupService.cs`, `DrawingArtworkImporter.cs` and the intended scene wiring |
| Tap Fill hits the wrong area, or color leaks across an outline | `TapFillInput.cs`, `DrawingTouchAssistance.cs`, `ColoringRegionMapCache.cs`, and `ColoringSurface.cs` |
| Brush drag, eraser, brush color or size behavior | `ColoringInput.cs`, `ColoringSurface.cs`, and the specific brush/eraser control |
| Undo or saved colors are wrong | `ColoringHistory.cs`, `ColoringSaveService.cs`, and the drawing definition's `PersistenceId` |
| Wrong drawing opens or transition behavior changes | The mode-specific drawing button and screen controller, `FigmaPictureSelectionMotion.cs`, and `FigmaDrawingTransition.cs` |
| Timer, completion, or the winning panel | `TimedDrawingSession.cs`, `FigmaLevelCompleteControls.cs`, and `DrawingCompletionReward.cs` |

If you only have this Markdown file, use it as a map and ask for the relevant source files when exact implementation details matter. If the Unity project is available, verify the current scene references and code before editing. Keep the shared save ID and scene-authored bindings stable unless the requested change requires otherwise.
