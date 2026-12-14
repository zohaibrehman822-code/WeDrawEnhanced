# Unity UI Guidelines

Updated: 2026-12-15. Active project: M:/FunsolUnity/WeDrawEnhanced.

Read STATE.md and TASK.md first, then this guide for UI work. [UI_SETUP.md](UI_SETUP.md) describes the saved screens and their special cases. Source scenes, scripts and current user instructions take precedence over these notes.

## User preferences

- Target landscape phones, using the established 2560x1440 reference Canvas setup where applicable.
- For current screens, preserve the existing design, arrangement, sprites and behavior while fixing layout/proportions.
- New designs and new sprites may arrive later. When the user requests a redesign, implement the new reference; existing artwork/style is not a permanent restriction.
- Keep the visual composition stable across landscape sizes: aligned centers/edges, consistent spacing and uniform scaling. Icons must retain their native sprite proportions.
- Author every panel, image, label, button and effect object in the scene/prefab. Runtime code may show, animate and update saved objects; it must not construct the UI hierarchy.
- Keep content editable and organized. Reuse established components and fonts. Preserve button wiring, scene object references, sprite GUIDs and user audio assignments.
- Ask about unresolved essential design/behavior choices instead of inventing them. Routine anchoring and implementation decisions can follow the approved reference and these rules.

## Before editing

1. Confirm the connected Unity project's Application.dataPath, target scene and exact Canvas/panel path. This chat's filesystem workspace can differ from the active Enhanced project.
2. Read the current panel hierarchy, active state, Canvas/Scaler, sorting, assigned art, fonts, callbacks and Animator bindings. Inspect only the requested screen and direct dependencies.
3. Capture the existing appearance before moving an established panel. For a supplied new design, identify its reference resolution, artwork and typography.
4. Preserve unsaved work and create a restore copy under Temp/restore/<task> before changing a scene.
5. Use the unity-canvas-ui-implementation skill for Canvas implementation and its relevant authoring/asset guide. Existing sprites can go directly to composition; no atlas slicing or new image generation is needed unless the task requires it.

## Canvas and layout

- Existing dedicated Canvases use Scale With Screen Size, reference 2560x1440. Expand supports a fixed reference composition while allowing extra viewport area on wider screens.
- Keep the assigned Canvas settings unless the requested change requires a modification. Older Canvas panels can still use a different scaler; migrating one screen does not authorize changing every screen.
- Use center anchors and reference-unit offsets for a composition that should stay centered. Use appropriate edge anchors for corner paint, headers or other viewport-attached decoration.
- Backgrounds can cover the viewport at their original aspect with deliberate cropping. UI controls remain in their intended reference composition.
- Repeated content can use a layout group or explicit reference positions. Each size/position should have one controlling mechanism; account for existing fitters and animations.
- Inspect real text bounds, sprite transparency/padding and visible artwork. A RectTransform's center/bounds and the visible sprite's shape are related but not identical.
- Preserve the existing safe-area behavior. Physical notch/inset support needs a separate representative device/simulator check; the current landscape checks do not establish it.

## Sprite proportions

- Enable Image Preserve Aspect for icons, logos and artwork that should retain their native shape.
- Keep ancestor scaling uniform. A nonuniform parent scale can distort art even when Preserve Aspect is enabled.
- Use suitable sliced sprites for resizable borders/plates. Simple geometric progress fills can resize deliberately; illustrated icons should not be stretched to fit arbitrary rectangles.
- Preserve source PNG/JPEG files, importer settings, GUIDs and slice IDs unless changing them is part of the task.
- For a new sprite, inspect its actual slice/rect and transparent padding. The first auto-sliced sprite is not necessarily the intended object; the existing Whale source is a known example.
- Use separate source elements to rebuild a supplied screen. A complete screenshot/mockup is a reference, not the finished production screen image.

## Reparenting existing screens

1. Record reference-size control centers, sizes, object identities and persistent event targets/arguments.
2. Convert geometry into the destination coordinate system. Retaining world position alone does not establish responsive anchors.
3. Preserve existing GameObjects and references wherever possible. Recheck GameManager and all return buttons after moving a panel.
4. Inspect animation curves before changing anchors, pivots, parents or scale. A clip writing anchoredPosition.y=0 expects its original baseline.
5. Maintain a fixed reference frame for legacy animation coordinates when needed. The main menu's FooterActions is an intentional example; its scale is specific to that migration.
6. Recheck Canvas sorting and raycasters. A moved menu can cover a popup left on a lower-order Canvas.
7. Test both activation and saved inactive states of nested Canvas overrides. In this project, setting overrideSorting while a newly added Canvas was inactive did not initially persist as expected; activate/register it, apply the override, restore inactive state and verify in Play.

## Existing behavior and new design work

- A visual task preserves existing callbacks, public serialized references, audio, navigation and enabled/disabled controls.
- Add functional changes when the user requests them, as with the Splash controller. For visual-only new controls, leave actions empty until their behavior is specified.
- Decorative Images should not intercept clicks. Controls need appropriate target graphics and useful hit rectangles; visible transparency should not accidentally cause overlap with other controls.
- New artwork/design may change layout and hierarchy intentionally. Confirm necessary gesture/navigation changes, then implement the approved design without retaining obsolete visual choices merely because they existed before.
- Keep labels and changing values editable where practical. Static supplied logo/lettering artwork may remain a sprite to match the design.

## Verification and handoff

- Start with the affected screen/component; avoid broad game runs after every small edit.
- For responsive UI, use native Canvas/Game view rendering at 2560x1440, 1280x720 and 2340x1080. Extend to other targets only when relevant.
- Check native sprite proportions, alignment/spacing, text clipping/wrapping, control bounds, layering and intended edge placement.
- Use global EventSystem raycasts at control centers to catch overlapping graphics and higher-order Canvases. A local raycaster alone cannot prove a modal is topmost.
- If navigation/hierarchy changes, test affected open/close/Back/Next routes. Test animation behavior in Play as well as static Edit Mode placement.
- Read concise relevant Console errors. Keep unrelated pre-existing faults separate from the UI task.
- Restore preview settings and active states, remove temporary cameras/helpers, stop Play and save via Unity. Do not leave verification code in runtime scripts.
- Report what was checked and any material limitation. Current native landscape checks do not equal physical device/notch or full build validation.
- Update UI_SETUP.md when the saved setup changes; update STATE/TASK after meaningful work. Temp captures are disposable evidence, not the only project memory.
