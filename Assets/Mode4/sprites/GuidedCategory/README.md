# Guided category UI sprites

Approved concept: C:/Users/Zohaib/.codex/generated_images/01a289c5-09f9-7421-b470-5ff8d79eaf0e/exec-9d83ade9-178a-4f98-999b-d312ca46e083.png
Destination: SampleScene2 / Canvas Alphabet Selection / GuidedCategoryPanel.

Five separate imagegen sprites, generated from approved concept, real alpha:
- Panel.png: glossy cyan frame with pale-blue empty panel interior.
- Header.png: CHOOSE WHAT TO TRACE capsule with gold paint drops.
- AlphabetsCard.png: ABC tracing illustration and static ALPHABETS label.
- NumbersCard.png:123 tracing illustration and static NUMBERS label.
- Close.png: gold/navy X button.

Shared BG remains ../Mainmenu/Background.png, aspect-covering independently.
Imports: sprite metadata alpha crop, no mipmaps, uncompressed,max4096, no Android downsampling override. Original PNGs remain intact; alpha cropping uses sprite metadata.

Layout in centered2560x1440 Content, unchanged existing Expand Canvas:
- Panel center(0,-55),1930x910.
- Header center(0,470),1450x215.
- Original Alphabets/Numbers buttons centers(-402,-62)/(402,-62),730x682; aspect preserved, old TMP labels retained inactive.
- New Close center(830,340),200x200; hides category/shows original mainmenu.

Original2 Button blocks/callbacks byte-identical. No production scripts or runtime UI builder added. Native2560x1440/1280x720/2340x1080 renders,9 button hits/bounds/aspect checks and Play routes passed. Evidence Temp/GuidedCategoryUI; prechange scene Temp/restore/GuidedCategoryUI.
