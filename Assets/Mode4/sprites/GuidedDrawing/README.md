# Guided tracing UI sprites

Used by existing Mode4DrawingPanel and NumberDrawingPanel in SampleScene2 / Canvas GuideMode Drawing Panel.

- LetterHeader.png: generated TRACE THE LETTER capsule from approved concept.
- NumberHeader.png: matching TRACE THE NUMBER variant.
- InstructionTray.png: generated blank blue/cyan pill for original dynamic instruction text and completion action backgrounds.
- Reset.png: generated gold/navy reset icon.
- Board.png: copy of existing DrawingPanel/BoardFrame.png, transparent center,110px slice borders. Original source untouched.
- Back.png: copy of existing LearningSelection/Back.png, source untouched.

Shared Mainmenu/Background.png and original RoundedPaper sprite reused. Real alpha; metadata-cropped sprites,no mips,uncompressed,max4096,no Android override. Existing glyph/template/clip images,letter paths,ink and lesson assets unchanged.

Original1600x900 Content and600x600 tracing coordinates preserved. Existing layout uniformly fits both panels to unchanged2560x1440 Canvas. Board1250x650 legacy units; paper1230.6x630.6. Gold Back/Reset at(+/-710,365),125sq. Header(0,390),880x110; instruction at(0,-400) using original TMP text. Stroke indicator dock offsets display-only indicators by+50 so source controller's existing -337 positions fit inside board. New tray appended to reward.tracingDetails for existing completion/Rewrite visibility lifecycle.

Native3-size QA:108 glyph fits,1035 actual controller mappings,12 tracing-control hits/bounds; completion60 control viewport bounds. Isolated cloned A/10 lessons: opening demo no ink,Reset,genuine pointer strokes,reward,Rewrite passed. Live progress untouched.20 original Button blocks and8 gameplay configs identical;200 original lesson dependencies Git-unchanged. No production script changes.

Evidence Temp/GuidedDrawingUI; source-scene baseline Temp/restore/GuidedDrawingUI reconstructed from current HEAD after Unity restart cleared initial Temp evidence. Current implementation previews and reports regenerated after restart.
