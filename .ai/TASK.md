# Active Task
Status: COMPLETE — PREMIUM PICTURE SELECTORS

## Result
- Refined existing PictureSelectionMotion on Paint DrawingModeFruitsPanel,Fill ImageFillModeMainPanel,Drawing Mode3FruitsPanel. Allunder Canvas GuideMode Drawing Panel.
- Opening.855s:header viewport-top;Back/Close viewport-left/right;board25px rise/.97->1/.4 OutCubic;Drawings rise/fade;10 cards.9->1/rise18/.32/.035 stagger/OutBack.65 plus.018 jelly.
- Press.96->1.025/.18 thenreverse closing.36,total.54 beforeoriginal navigation. Tiles reverse-stagger scale.94/fade/down;header up,board down,controls outward.
- Category card exit softened.94;all original categories/wrap,phase-preserving shell ambient andsequential shines retained. No new idle loops.
- Inspector exposes global enable,easing,shell overshoot,card rise,selection scale plusoriginaltimings. Pointer pressed-state avoids phantom hover-exit feedback;owned handles killed/restored ondisable/reopen/destruction.

## Relevant files
- Assets/Scripts/UI/PictureSelectionMotion.cs
- Assets/Scripts/UI/PictureSelectionButtonMotion.cs
- Assets/Scenes/SampleScene2.unity (only3 controller settings blocks)

## Verification / limits
-348 isolated Play assertions:116 perpanel. Opening/tile stagger,board no bounce,first+last picture Button on4 categories,category Next/Previous wrap,shell stability,Back/Close defer,rapid-tap lock,cancel/reopen,global disable andpointer cancellation.
-528 native checks+168 button-center hits at2560x1440,1280x720,2340x1080,2048x1536. True CanvasScaler/layout;offscreen shell entry/exit,board/header bounds,settled tiles verified. Entrance/reference andactual Play screenshot reviewed.
- Actual timeScale0 all3 openings completed. Final destruction-only change compiled;stop/cleanup showed no new errors.
- Source comparison:exactly3 controller blocks changed,0 added/deleted;all original eventlists,Images,Rects andgameplay config unchanged. Fresh reload verified132 proxy events withnon-nulltargets,120 tiles/12 pages,inactive roots,clean scene.
- QA destinations used;no user prefs/progress/device/full production navigation tested. Existing intermittent empty-JSON Console error remains.
- QA deleted,Play stopped,original Splash active clean;TimeManager restored;git diff --check passed.
- Backup Temp/restore/PremiumSelectors;evidence Temp/PremiumSelectors.

## Next
- Await feedback/next task. Preserve existing category/page/action wiring.
