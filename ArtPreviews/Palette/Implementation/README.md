# Approved satin palette — applied

Saved in `Assets/Scenes/SampleScene2.unity` on Paint (`Canvas Alphabet Selection/DrawingPanel`), Color Fill (`Canvas GuideMode Drawing Panel/FillModePanel`) and Drawing (`Canvas GuideMode Drawing Panel/Mode3Panel`).

Each panel retains its original 25 colour buttons, RGB values, button actions, anchors and entrance/exit groups. The existing `Gloss` children are disabled. A satin turquoise/gold/ivory tray and matte wells replace the previous art. `SelectedColour/GoldRing` and `SelectedColour/Tick` are scene-authored, non-raycastable decorations. Exactly one matching swatch is decorated; duplicate colours prefer the most recently clicked matching button. Eraser hides the colour marker. Brush changes follow actual existing colour state.

Production art lives in `Assets/NewUI/Palette/SatinV1`. Original generated PNG bytes are unchanged; Sprite metadata trims transparent margins. `SatinColourWell.shader` fills a uniform matte face using the original Image tint, with restrained dark edge shading and no specular highlight or animated shine. A shared material handles all 75 wells.

`SatinPaletteSelection` adds/removes only its own cached click observers, reads existing manager/bridge state, and toggles saved objects. It creates no UI, materials or per-frame collections. Existing paint callbacks still consume the original Image colour. `ColoringModeBridge.SelectedColor` is read-only. Existing pen glider and motion controllers are unchanged.

Edit Mode maintenance: `Tools > WeDraw > Apply Approved Satin Palette (First Three Modes)` from clean SampleScene2. The reusable Editor utility preserves existing sprite IDs on reapply and verifies original Button, artwork RawImage and drawing/animation controller serialization. Adjust art/slices in that utility; adjust saved ring/tick child rectangles in the scene.

Verification:

- 4,468 isolated Play assertions passed across legacy and configured backends: all 75 buttons, duplicate colours, original RGB callbacks, rapid switches, eraser, disable/re-enable, paused time and stable UI-object count.
- 3,084 native visual assertions, 300 control-center raycasts and 12 rendered views passed at 2560×1440, 1280×720, 2340×1080 and 1920×1440.
- Satin shader has no compiler errors; saved scene reload verifies three presenters and 75 fully wired, initially hidden selection markers. Play stopped; clean SampleScene2 reopened.
- Scene scope: 231 existing blocks changed, 828 new blocks, zero deleted blocks. Existing poses, colour values, callbacks and artwork components preserved. Unrelated native serialization changes excluded.
- Test fixtures were corrected to activate their isolated canvases and respect the existing legacy Fill eraser behaviour (colour click alone does not leave that eraser). Gameplay behaviour was preserved.

Archived QA sources are outside Assets. No full production painting/save flow or physical-device build was run. New Unity-authored YAML retains Unity's usual blank-string trailing spaces.

`provenance.json`, `authoring.json`, `scope-report.json`, `visual-report.json`, `play-report.json`, `persistence-result.txt` and native screenshots contain the evidence. One-time scene baseline is in ignored `Temp/PaletteRestore`.
