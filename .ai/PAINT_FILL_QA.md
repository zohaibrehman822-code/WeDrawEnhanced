# First Ten Paint / Color Fill — Final QA

Project: M:/FunsolUnity/WeDrawEnhanced
Scene: Assets/Scenes/SampleScene2.unity
Scope: Apple, Banana, Cherry, Grapes, Mango, Orange, Pear, Guava, Strawberry, Pineapple; Paint and Color Fill.

## Outcome
Core coloring, small/background regions, region isolation, Undo/Redo and persistence passed at2560x1440,1280x720,2340x1080.
One reproducible issue remains: Paint Spray can leave a few edge pixels when an eraser repeats the same stroke. No production fix was applied during this verification task.

## Checks / Evidence
-60 picture/mode/resolution cases: all current picture IDs, ink/paper world-corner alignment and native outline aspect checked.
-420 region/mode/resolution checks: Solid tested every region, including all small areas/backgrounds.
-900 brush/region cases: all five UI brush callbacks tested; four textured styles additionally tested smallest enclosed area and BG for each picture.
-1920 actual EventSystem raycast/pointer gestures: drag Paint, tap Fill; color stayed within the starting region even when dragging out.
-900 exact Undo plus Redo/undo-eraser buffer checks passed.
-Eraser removed ink in every case.54 of900 same-path erase checks left2–28 canonical pixels, exclusively Paint/Spray. This reproduces18 cases per resolution, across the tested small/BG regions. All other brush/fill eraser cases cleared the test stroke completely.
-30 held-finger autosave checks: save/flush kept capture active and one Undo removed the entire gesture.
-60 exact disk reopen checks after clearing the progress cache;60 exact RGBA checks after a full Stop/Play restart.
-Paint/Fill same-save-ID isolation: red Paint and blue ColorFill persisted separately after cache reset.
-10 minimum-radius long-drag interpolation tests:1460 consecutive centerline pixels covered without gaps; Undo restored exact blank.
-Native wide captures inspected: Fill Pineapple BG/small area and Paint Apple. Temporary test coloring only.

## Remaining Issue / Narrow Resume
File: Assets/Scripts/WeDrawColoring/ColoringSurface.cs, Stamp.
Spray rounds a continuous random circle sample to integer pixel coordinates. Some rounded cells can land outside the discrete ellipse used by regular/eraser Stamp (square>1). This is the likely cause of the reproducible fringe leftovers; verify this hypothesis with the retained same-path test before fixing.
Suggested next task: align Spray's discrete footprint with the eraser footprint, then rerun the focused Spray/eraser/Undo cases. Preserve grain/density, region locking and existing saves.
Existing unrelated startup error remains: ReferenceFillImageManager reports ImageFillManager not found. No new coloring/save exception during completed test runs.

## Preservation / Cleanup
17 existing wdcolor saves and10 approved source PNG hashes unchanged. SampleScene2 bytes unchanged from QA start.
No game scripts, source artwork, UI, callbacks or region data changed. Original Game view selection restored; temporary custom sizes removed; runInBackground restored; Play stopped.
73 uniquely prefixed QA save files archived outside normal progress folders. Temporary imported Editor harness removed after copying its source to Temp.
Evidence: Temp/FinalColoringQA/2560.json,1280.json,2340.json (exact cases/findings/save hashes), smooth.txt, mode-isolation.txt, final.txt, config.json and PNGs. harness.cs retains the temporary Editor runner; TestSaves contains only QA files.
No physical phone, touch hardware, player build, performance/FPS or subjective child-usability study was run. Long-drag coverage verifies interpolation, not performance.
