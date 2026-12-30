# Mode 4 alphabet completion fix

Production change: Assets/Mode4/scripts/AlphabetTracingController.cs only.

The last pointer position can arrive on PointerUp without a matching OnDrag. Previously it was discarded, leaving a visibly traced letter incomplete. Release now validates that point through the existing path rules, including queuing it when a connected stroke is pending. Validated progress completes a stroke without waiting for displayedProgress damping to cross a second threshold.

Before-fix captures reproduce A at progress .84, fast joined A at .90, and H at progress 1 with displayedProgress .9974862. See before-fix-*.txt.

Verification on final source:
- All 26 actual letter assets: pointer Down/Drag/Up through an isolated clone of the real panel, final endpoint delivered only on release, completion and visible reward passed (after-fix-all-letters.txt).
- Ten negative-input checks passed: pointer ownership, off-path/partial release, blocked/demo states, closed-loop start and required-lift boundary (safety.txt).
- Fast connected A diagonals and release endpoint passed (joined-release.txt).
- A completion with runtime timeScale 0 passed (paused-release.txt).
- Scene, project settings and all 26 letter asset hashes unchanged from pre-fix state. Reward and screen-animation production scripts unchanged.
- Temporary Editor QA scripts/prefabs archived/removed; final import/compile passed, no Console errors, Play stopped, active Splash scene clean.

QA source is archived as text, outside Assets. No physical-device or full game-flow test performed.
