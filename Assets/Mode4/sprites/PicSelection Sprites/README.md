# Approved picture selection UI

Used by Paint, Color Fill and Drawing selectors in SampleScene2. Reference Canvas2560x1440. Background is shared from `../Mainmenu/Background.png`.

Generated with built-in imagegen from the approved selection concept: one transparent isolated object per request, matching glossy cyan board/white tile, blue SELECT DRAWING header, golden Back/chevron/category pill and pink Close. Four category-pill prompts specified exact rounded white/navy-outlined labels Fruits, Vegetables, Sea Creatures and Animals. Blank Category remains available as a reusable plate. No thumbnail/picture artwork was regenerated.

Each PNG has a named alpha-bounds sprite imported as Multiple; Tile has100px slice borders. Use Simple + Preserve Aspect for illustrated UI; Tile uses Sliced with PPU multiplier4. Texture imports preserve alpha, disable mipmaps/NPOT resizing and use uncompressed quality.

Actual layouts: cyan board1810x1080; header1200x180; category590x140; Back/Close180x180; category arrows154x154; first8 tiles340x244 and last2 centered tiles380x244. Existing picture sprites remain separate, fit280x204 with Preserve Aspect. Authored WhitePaper underlays ensure opaque white tile centers.

See `.ai/UI_SETUP.md` for scene hierarchy/anchors and `Temp/PicSelection` for native previews and verification. No runtime UI builder is required.
