# Approved main-menu sprites

Reference Canvas: **2560 x 1440**, landscape. Generated with the built-in imagegen tool from the approved menu concept, then exported at the sizes below without stretching illustrated content.

| Sprite | PNG size / recommended Image size |
| --- | --- |
| Background.png | 2560 x 1440 |
| Logo.png | 660 x 360 |
| Button_Settings.png | 188 x 188 |
| Card_Paint.png | 600 x 720 |
| Card_ColorFill.png | 600 x 720 |
| Card_Drawing.png | 600 x 720 |
| Card_Learn.png | 600 x 720 |
| Button_RateUs.png | 500 x 170 |
| Button_MoreGames.png | 600 x 170 |
| Button_Privacy.png | 500 x 170 |

Background is opaque and reusable on other panels: sky, clouds, rainbow and yellow corner paint only. Logo, settings, mode cards and footer buttons are separate RGBA sprites. Card illustrations and labels are baked into each complete card. No mascots, coins or VIP.

All imports: Sprite / Single, Full Rect, centered pivot, 100 PPU, bilinear, clamp, no mipmaps, no NPOT scaling, uncompressed. Background max size 4096 preserves its full width; other textures use 1024. Use Simple Images and Preserve Aspect; illustrated cards are not nine-slice frames.

Suggested center-anchored positions (Canvas units; positive Y is up):

| Sprite | X | Y |
| --- | ---: | ---: |
| Logo | 0 | 530 |
| Button_Settings | -1158 | 600 |
| Card_Paint | -872 | -10 |
| Card_ColorFill | -290 | -10 |
| Card_Drawing | 292 | -10 |
| Card_Learn | 874 | -10 |
| Button_RateUs | -590 | -617 |
| Button_MoreGames | -5 | -617 |
| Button_Privacy | 580 | -617 |

On wider viewports, cover the background at its native aspect and uniformly fit the menu composition. The native-size sprites already include transparent padding/shadows. The approved menu is now authored in SampleScene2 / Canvas Alphabet Selection / MainMenuPanel / ReferenceContent at these positions. Existing button callbacks and Canvas Scaler settings are preserved.

Prompt set: each transparent asset was requested individually as a faithful isolated recreation of its named object in the approved reference, keeping its glossy toy finish, artwork, exact label and full shadow, removing all surrounding sky/UI. Background prompt requested only the reference's blue/lavender sky, white clouds, sparkles, low rainbow wave and yellow corner splashes, removing all text, buttons, cards and logo. No extra characters, currency or VIP.

Verification: ten sprites loaded successfully in Unity at exact dimensions, alpha present in every foreground source, and assembled 2560 x 1440 export visually reviewed. Preview/evidence: `Temp/MainmenuSprites/Mainmenu-2560x1440.png`; approved reference and export script are alongside it. Unity scene composition is implemented. Native Unity previews and layout/navigation results: Temp/MainmenuImplementation. Background Android override uses4096 max and RGBA32/uncompressed to retain native quality; other sprite settings are unchanged.

