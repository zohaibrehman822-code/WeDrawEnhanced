# Reference-matched Level Complete art

Separate transparent sprites authored from `../ApprovedReference.png` with the built-in image generation tool, following the user's compact reference. Original atlas, sprite IDs, background and frame art remain intact.

- `Title.png`: wide glossy blue/yellow LEVEL COMPLETE! banner.
- `Subtitle.png`: coral Great colouring! text and yellow splash accents.
- `Replay.png`: broad gold Replay capsule.
- `Next.png`: broad green Next capsule.

One named sprite per texture, alpha-component bounds sliced in the Unity Sprite Editor provider, stable name/ID registration, uncompressed RGBA, no mipmaps, FullRect mesh, PPU100. Canvas Images retain the imported sprite aspect ratio. Keep the PNGs and their `.meta` files together.

Saved destination: `Assets/Scenes/SampleScene2.unity`, `Canvas GuideMode Drawing Panel/LevelCompletePanel`. The panel background and drawing frame reuse the existing sliced art. Reference composition is authored in 2560x1440 coordinates with the established uniform fitting parent; the backdrop covers the viewport independently.

Artwork stays live and mode-specific. No apple/mockup has been baked into the finished UI. Replay/Close, Next and ConfettiFullscreen keep their existing scene bindings. All UI is scene-authored; no runtime UI builder was added.

Generation specifications are in `PROMPTS.md`. Native layout renders and checks: `Temp/LevelCompleteReference` (temporary evidence, not player assets).
