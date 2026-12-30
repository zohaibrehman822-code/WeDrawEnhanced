# Active Task
Status: COMPLETE - replaced with a more animated cartoon bubble sound

Objective: cute bubble pop on button press except brush/colour selectors; Sound mixer control.

Files:
- Assets/Mode4/Audio/BubbleButtonPop.wav: new cartoon bwip-bloop/pop,96044 bytes,0.5 seconds;original GUID preserved.
- Assets/Scripts/Sounds/ButtonPressSound.cs: left pointer press and Submit; inactive/noninteractable controls ignored.
- Assets/Scripts/Sounds/Editor/WeDrawButtonSoundSetup.cs: idempotent authoring,actual pen/palette exclusions,correct ClipPath.
- SampleScene2:286 buttons share SoundManager/Button Sound source;Gameplay SFX,volume0.65,2D,no autoplay/loop.93 brush/colour selectors excluded.

Verification:
- WAV duration0.5s,peak-5.91dBFS,RMS-20.21dBFS,quiet tail0.3s; not silent.
- Imported clip assigned;286 components and mixer route verified;reload persistence checked.
-514 unrelated serializer blocks restored;existing callbacks preserved;Splash/Edit Mode restored.
- No task compile errors;pre-existing SearchDatabase empty-JSON exception remains.
- Acoustic listening unavailable;no physical-device/full game-flow test.

Evidence ArtPreviews/ButtonBubble;backup Temp/restore/ButtonBubble.
Next: user can test button sound and Sound mute in game.

Latest replacement: original take backed up ArtPreviews/ButtonBubble/Source/OriginalButtonPop.wav;new source/continuation ArtPreviews/ButtonBubble/CartoonV2. Forced import and identical file hash verified; no scene/code/routing changes.
