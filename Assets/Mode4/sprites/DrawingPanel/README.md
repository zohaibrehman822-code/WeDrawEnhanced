# Paint drawing UI sprites

Approved revised concept, implemented only for Paint, reference2560x1440.
Destination: SampleScene2 / Canvas Alphabet Selection / DrawingPanel.

- BoardFrame.png: sliced glossy cyan board rim.
- PaletteDock.png: narrow two-column palette backing.
- Header.png: PAINT title.
- Back.png, Settings.png, Eraser.png, Undo.png: separate transparent controls.
- SliderTray.png: Brush Size tray with static baked label.
- GlossCircle.png, RoundedPaper.png: deterministic antialiased UI primitives authored with Unity Texture2D.

Eight decorative sprites generated with imagegen from approved concept: bright children's coloring-game UI, glossy cyan/white/gold, navy icon details, isolated transparent assets. No full-screen mockup used as production sprite.
Concept: C:/Users/Zohaib/.codex/generated_images/01a289c5-09f9-7421-b470-5ff8d79eaf0e/exec-fefb72fb-97ed-43d3-91a0-d8b3c366c6de.png

Reuse ../Mainmenu/Background.png separately. Existing five tool slices remain Assets/NewUI/PaintPens/ApprovedTools.png. Original colors and all callbacks retained.

Imports: alpha transparency, no mipmaps, uncompressed; generated assets cropped by sprite metadata. Board uses sliced borders. See .ai/UI_SETUP.md for layout and Temp/PaintRedesign for evidence.

HeaderColorFill.png: matching COLOR FILL header edit of Header.png, generated2026-12-19. Used only by second Color Fill drawing panel under Canvas GuideMode Drawing Panel. Real alpha, cropped sprite metadata; all original Paint sprites unchanged.

HeaderDrawing.png and ReferenceLabel.png: approved third-mode concept labels generated2026-12-19. HeaderDrawing edits existing PAINT header word to DRAWING. ReferenceLabel recreates only approved cyan REFERENCE badge. Imported transparent alpha-cropped sprites, no mips/uncompressed. Preview card/main board reuse original BoardFrame/RoundedPaper; original40 preview picture sprites preserved.
