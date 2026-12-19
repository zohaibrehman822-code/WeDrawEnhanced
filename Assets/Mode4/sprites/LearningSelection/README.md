# Learning selection UI assets

Used by existing AlphabetSelectionPanel and NumberSelectionPanel in SampleScene2, Canvas Alphabet Selection. Reference2560x1440, unchanged Expand scaler, separate reusable ../Mainmenu/Background.png.

- LettersAtlas.png:26 complete themed tiles, metadata slices A-Z. Generated from approved alphabet concept; uniform7x4 source grid,last row V-Z left aligned in sheet. UI centers final5.
- NumbersAtlas.png:10 complete themed tiles, metadata slices Number1-Number10,source5x2.
- LetterHeader.png / NumberHeader.png: generated matching capsule titles.
- Board.png: copied original GuidedCategory/Panel.png, new metadata150px sliced borders. Original asset untouched.
- Back.png: copied original DrawingPanel/Back.png, gold/navy arrow. Original asset untouched.
- SelectionHelper.mat: separate material for original TMP helper text; existing font retained.

Six PNGs,40 total sprite subassets. Real alpha, no mips, uncompressed,max4096,no Android override. Atlas cells separated at alpha-density gutters and cropped inside each cell; source PNG bytes intact. All generated glyphs visually checked for A-Z/1-10 completeness/order.

Original38 Button components/callbacks and36 AlphabetLessonButton configs retained. Original TMP choice text objects retained inactive; tile art displays the same values. Existing Back behavior preserved: alphabet->mainmenu,number->category.

Native2560x1440/1280x720/2340x1080:114 control center hits/bounds/aspect checks passed; Play A/Z/1/10 lesson open/Back and selector/category navigation passed. No runtime builders/scripts. Evidence Temp/LearningSelectionUI; original scene/components Temp/restore/LearningSelectionUI.

Approved concepts: exec-f0fa9856-b2a2-4513-922f-3d3246036539.png and exec-44628903-52ad-4d0b-bb5b-5aa228ca9150.png under C:/Users/Zohaib/.codex/generated_images/01a289c5-09f9-7421-b470-5ff8d79eaf0e.
