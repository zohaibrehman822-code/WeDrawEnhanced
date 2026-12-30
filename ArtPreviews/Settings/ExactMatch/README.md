# Settings reference match — corrected

The previous regenerated frame/row atlas and LiberationSans lettering were rejected by the user. Do not restore that approximation. The visible UI now uses the exact approved `ArtPreviews/Settings/v2/Settings-Premium-Preview.png` artwork.

`Assets/Mode4/sprites/SettingsPanel/SettingsApprovedParts-v2.png` is a byte-identical source atlas. Its15 metadata slices are separate sky bands, panel background, header, two cards, medallions, painted Music/Sound labels, two button states and Close. There is no whole-screen sprite. `SettingsArtMask.shader` extracts background/card sections through authored UV cutouts and clips the independent state-button art. Sky edge extension samples only reference sky edge pixels outside fitted content; it does not render a screenshot as the finished screen. All production objects and materials are authored in the scene/project. Source PNG pixels are unmodified.

The exact painted title/labels replace substituted fonts. Old TMP objects remain hidden as semantic state references. Music and Sound use original complete ON/OFF artwork, and `SettingsPanelView` swaps their authored UV materials alongside sprites. Existing mixer control, saving, original Close/callers and panel identity156308435 are preserved. No runtime UI or material creation was introduced.

Layout follows the original1672×941 pixel coordinate grid using proportional anchors and a fitted1672/941 aspect group. Every component uses Simple/PreserveAspect and uniform scale. The older setup menu delegates to `WeDrawSettingsExactSetup` so reapplying cannot regress to the rejected artwork/font.

Evidence:

- Reference-size native Unity render vs approved PNG: mean RGB error0,100% matching pixels at1672×941 for Music ON/Sound OFF. See comparison-report.json and Settings-1672x941.png.
-1089 visual checks/21 button-center hits/7 native renders passed:1672×941,2560×1440,1280×720,2340×1080,1920×1440,2560×1600,1080×1920. Relative positions,uniform scale,sprite aspect and clipping checked.
- Reverse state Music OFF/Sound ON:141 further visual checks/3 hits and a native capture passed. This confirms independent state artwork changes rather than a static page.
-574 isolated Play checks passed for state/mixer/material switching,rapid clicks,zero-volume restore,reopen/subscription cleanup,paused time,position stability,preferences,original Close and constant UI object count. QA used isolated preferences,which were removed; actual player mute choices were retained.
- Actual Unity Game View screenshot captured in the isolated Play fixture at2560×1440:GameView-ApprovedStates.png. Both actual Game View and camera-render previews were visually reviewed.
- Clean saved reload confirms original panel identity,15 sprite slices,painted labels,17 original audio sources and0 shader errors. Scope:30 existing Settings blocks changed/24 authored art blocks added/0 deleted. Original Button components and every original block outside Settings preserved; serializer drift excluded.

No full production gameplay/save flow,physical device,notch simulation or mobile build was run. Temporary QA assets removed from Assets and archived here; source backup in ignored Temp/SettingsExactRestore. Earlier Implementation screenshots/reports describe the rejected first version and are historical only.
