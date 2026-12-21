# Active Task
Status: COMPLETE — SMOOTH LOADING-TO-SCENE HANDOFF

## Result
- Fixed SplashLoadingController.cs fading the splash before destination activation,which could expose an empty/black frame.
- Original8s minimum,async preparation,actual progress and target build index1 preserved.
- When ready,the existing splash Canvas root temporarily persists above the destination at high runtime sorting order.
- LoadingScreenMotion.PlayCompletion(false) settles100% and pulses without fading. Loader activates the prepared Single-load scene,waits for activation/first layout frames,then PlayExitFade/.25s reveals it. Retained splash root is destroyed afterward.
- Missing/disabled motion keeps original direct-progress/frame fallback. Default PlayCompletion() remains compatible for direct callers.

## Files / scope
- Assets/Mode4/scripts/SplashLoadingController.cs
- Assets/Scripts/UI/LoadingScreenMotion.cs
- Documentation only elsewhere. Production Splash scene,art,layout,CanvasScaler and destination menu untouched by this task.
- Previous uncommitted menu/animation/AGENTS/TimeManager changes preserved.

## Verification
- Native compilation passed;no Console errors.
- Actual asynchronous transition tested with temporary UI-only source/receiver scenes,not production drawing/menu initialization. Source QA minimum2s;production remains8s.
-598 observed frames at timeScale0:100% while opaque,destination initially covered,persistent splash above destination,crossfade only after receiver activation,final splash cleanup passed. No early fade/wrong sorting.
- Original build order Splash0/SampleScene2 index1 and runInBackground restored. Temporary QA scenes removed. Play stopped,production Splash active clean.
- Production Splash file hash unchanged;no live production scene/device/player build test.

## Evidence / resume
- Temp/LoadingHandoff/handoff.json and temporary authoring/test scripts.
- Temp/restore/LoadingHandoff:pre-task controller/motion/Splash/build/time settings.
- Complete;await feedback. Settings remains LAST.
