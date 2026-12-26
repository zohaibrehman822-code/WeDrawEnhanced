# Selected pen: Golden Glider preview

Status: USER APPROVED; selected-only effect now applied to Paint, Color Fill and Drawing. Original GIFs retained as approved visual reference. See AppliedEvidence for implementation verification.

- SelectedPen-GoldenGlider.gif:440x180 close-up,120 frames/25fps/4.8s, infinite loop.
- SelectedPen-GoldenGlider-Toolbar.gif:440x720 context with all5 pens; same timing.
- GoldenGlider-still.png: representative native Unity render.
- verification.json: GIF container/frame/timing information.
- Source: archived temporary Unity Edit Mode capture helper and preview shader, outside Assets.

Selected blue crayon stays selected for the entire preview. Existing20-unit press/selection offset shown. Persistent fine gold rim; clipped diagonal warm-gold glider sweeps for1.25s every2.4s;3 tiny phased twinkles. Other tools remain still. Two full cycles, no audio. Rim remains during the sweep pause.

Rendered from temporary clone of current Paint toolbar with approved premium sprites, preserving image aspect. Original sprites/scene/gameplay unchanged. Frames were encoded with native Windows WPF GIF conversion; timing and infinite-loop metadata added without changing encoded frame pixels.120 decoded frames/40ms delays verified; sampled frames visibly differ.

Temporary preview objects, shader and helper removed from Assets; Splash restored. Future production implementation must preserve preauthored UI workflow and lifecycle/selected-only behavior; this capture helper is not a runtime UI builder to install in the game.
