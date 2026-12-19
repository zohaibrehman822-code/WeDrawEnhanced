# Active Task
Status: COMPLETE

## Objective
Implement approved third-mode concept under Canvas GuideMode Drawing Panel, preserving original preview pictures/functions, rounded frame fit and responsive2560x1440 layout.

## Saved result
- SampleScene2 / Canvas GuideMode Drawing Panel/Mode3Panel.
- Existing AlphabetBoardLayout fits1600x900 root; fixed2560x1440 ReferenceContent scale.625. Shared Canvas settings unchanged, separate aspect-cover BG.
- Main board1560x960 at(-150,25) in design units, same existing cyan frame/rounded backing. Each original drawing target has new RoundedPaperClip around original RawImage; original preview Image remains child of original target and fits separate ReferenceCard at(930,335),550x360.
- Original40 reference sprites/RawImages,target bindings and activation retained. Compact original5 tool slots under card; original25 palette colors,Back/Settings,eraser,Undo and working brush-size slider retained.
- New HeaderDrawing.png and ReferenceLabel.png in Assets/Mode4/sprites/DrawingPanel. Other sprites/BG reused. No runtime code changes.

## Verification
- Native2560x1440,1280x720,2340x1080:12 corner pixels,27 screen/UV mappings,120 preview fits,102 button center hits and viewport bounds passed. Actual blank/current Apple and wide clipping previews inspected.
- Play: original menu PaintButton -> Mode3 selector Apple -> migrated panel;25 colors,5 brushes,eraser,original size slider,Settings open/Close,Back;Banana opens its original2Mango preview; selector Back to menu passed.
- No test paint/Undo/clear applied to user history. Original39 Button blocks,40 targets,40 RawImages,manager+slider configs identical.40 preview sprite refs retained;all22 save hashes identical (5Mode3 dat +17wdcolor). Mode3Image/DrawingImage prefs restored.
- Scope276 existing blocks changed,372 additions,zero deletions/unrelated changes. Paint/Fill unchanged. Saved clean,menu active,Play stopped. Console known unrelated ReferenceFillImageManager error. No device/build test.

## Evidence / resume
- Temp/restore/Mode3DrawingUI: prechange scene,22 actual save bytes/hashes,component snapshots,prefs.
- Temp/Mode3DrawingUI: build/render/final scripts,results and native previews. ExistingDrawing-2560x1440.png shows current Apple surface and original preview.
- User review next. Do not change reference artwork or legacy save IDs without request.
