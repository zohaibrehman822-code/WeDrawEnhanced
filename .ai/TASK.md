# Active Task
Status: COMPLETE

## Objective
Modify original AlphabetSelectionPanel/NumberSelectionPanel to approved concepts, preserve choices/functions/Back, new sprite folder under Assets/Mode4/sprites, responsive2560x1440 composition.

## Result
- Both existing roots stay Canvas Alphabet Selection in SampleScene2. Original letters A-Z, numbers1-10,38 Buttons and36 lesson handler configs retained.
- Alphabet ReferenceContent fixed centered2560x1440; Number original Content now same. Original Expand Canvas unchanged; separate shared Mainmenu BG.
- Cyan sliced board,gold Back,matching headers; alphabet7x4 last5 centered; number5x2. Original TMP choice labels kept inactive,helper retained/styled. New visible tiles match original values.
- New folder Assets/Mode4/sprites/LearningSelection:6 PNGs including26-letter/10-number atlases,2 headers,copies of approved board/back;40 sprite subassets plus original-font helper material.
- Original Back routes preserved (alphabet->mainmenu,number->category). No runtime code,lesson data,other panel changes.

## Verification
- Native2560x1440,1280x720,2340x1080:114 Button center hits/bounds,aspect/fixed-composition checks passed. Alpha native/small and number wide previews inspected;36 glyph mappings checked.
- Play original Learn/category routes,A/Z/1/10 open correct lessons,lesson Back,selector Back,category Close passed. No tracing/completion applied.
- Original38 Button blocks and36 lesson handlers identical. Scope127 old selection blocks changed,28 new;zero deletions/unrelated changes. Scene saved clean/mainmenu active/Play stopped. Console only known unrelated ReferenceFillImageManager error. No physical device/build test.

## Evidence / next
- Temp/restore/LearningSelectionUI: original scene and both panel component snapshots.
- Temp/LearningSelectionUI: import/build/render scripts,reports,6 native previews,Play/final results.
- User review next. Do not alter old lesson assignments/Back behavior without request.
