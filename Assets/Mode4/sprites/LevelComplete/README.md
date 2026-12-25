# Level Complete artwork and setup

Approved concept: ApprovedReference.png. Do not use the complete screenshot as runtime UI.

- LevelCompleteAtlas.png:8 separately sliced sprites (Panel,ArtworkFrame,Title,Subtitle,Replay,Next,Close,NextCompact). Real alpha,uncompressed,no mipmaps. Panel/frame have resize borders;other elements remain independent Images.
- Background.png:opaque sky/cloud/rainbow background,aspect-covering.
- Built-in imagegen produced both project assets fromthe approved reference. Prompt specification recorded in PROMPTS.md. Originalreference andall assets remain here.
- Saved scene:Assets/Scenes/SampleScene2.unity / Canvas GuideMode Drawing Panel / LevelCompletePanel (initially inactive).
- Only Paint DrawingPanel andFillModePanel have LevelCompleteNextButton inRightToolsAnchor. Replay/Close preserve current pixels/Undo;panelNext invokes existingBack route toPicture Selection.
- Artwork is existing liveink texture plusconfiguredoutline andpreauthored ColoringBoardMesh. No UI,Texture2D,Sprite,Camera orGameObject creation at runtime by these scripts.
- OriginalConfettiFullscreen prefab is instantiated inEdit Mode andremains connected. Scene-only overrides:manual/unscaled playback,rootloop/45 persecond,children24-particle bursts/nonlooping,raycasts off. Optionaltrails disabled onthisinstance toavoid Particle.cs/ParticleTrailRenderer indexerrors;originalprefab/vendor code unchanged.
- Runtime bindings:LevelCompleteEntry,LevelCompleteArtwork,LevelCompletePanel inAssets/Scripts/UI. Inspector opening/closing timing/scale adjustable;underlyingPaintScreenAnimationController handlesnewbutton entrance/exit.
-110 isolatedPlay checks +124 nativechecks/20 controlhits/64 UV mappings across4 sizes passed. Confettiloop verified after3.5s at timeScale0 with129 activeparticles/noConsole errors. RuntimeUI count unchanged. No devicebuild/full production progress run.
