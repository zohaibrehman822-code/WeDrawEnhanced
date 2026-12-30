$ErrorActionPreference='Stop'
$dir='ArtPreviews/AudioMixer'
$path=Join-Path $PWD 'Assets/Scenes/SampleScene2.unity'
$before=[IO.File]::ReadAllText((Join-Path $PWD 'Temp/AudioMixerRestore/Scene-before.unity.txt')).Replace("`r`n","`n")
$after=[IO.File]::ReadAllText($path).Replace("`r`n","`n")
$pattern='(?ms)^--- !u!\d+ &(-?\d+)[^\n]*\n.*?(?=^--- !u!|\z)'
$old=@{};$now=@{};[regex]::Matches($before,$pattern)|ForEach-Object{$old[$_.Groups[1].Value]=$_.Value};[regex]::Matches($after,$pattern)|ForEach-Object{$now[$_.Groups[1].Value]=$_.Value}
$allowed=@{};(Get-Content -Raw "$dir/authoring.json"|ConvertFrom-Json).allowedOriginalBlocks|ForEach-Object{$allowed[[string]$_]=$true}
$bgGuid=[regex]::Match((Get-Content -Raw Assets/Scripts/Sounds/BackgroundSoundManager.cs.meta),'guid: (\w+)').Groups[1].Value
$selectionGuid=[regex]::Match((Get-Content -Raw Assets/Scripts/UI/ChooseLetterAnimationController.cs.meta),'guid: (\w+)').Groups[1].Value
$resolved=@{};$changed=0;$excluded=0
foreach($id in $old.Keys){
 if(!$now.ContainsKey($id)){throw "Existing block deleted: $id"};$b=$old[$id];$n=$now[$id];$result=$b
 if($allowed.ContainsKey($id)){
  if($b.Contains("`nAudioSource:`n")){
   $line='(?m)^  OutputAudioMixerGroup:.*$';$replacement=[regex]::Match($n,$line).Value
   $result=[regex]::Replace($result,$line,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
   $auto=[regex]::Match($n,'(?m)^  m_PlayOnAwake:.*$').Value
   if($auto -ne [regex]::Match($b,'(?m)^  m_PlayOnAwake:.*$').Value){
    # Only the existing BackgroundMusic source changes startup ownership.
    if($auto -ne '  m_PlayOnAwake: 0'){throw 'Unexpected autoplay change'}
    $result=[regex]::Replace($result,'(?m)^  m_PlayOnAwake:.*$',$auto)
   }
  }elseif($b.Contains("`nGameObject:`n")){
   $section='(?ms)^  m_Component:.*?(?=^  m_Layer:)';$replacement=[regex]::Match($n,$section).Value
   $result=[regex]::Replace($b,$section,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
  }elseif($b.Contains("guid: $bgGuid")){
   $replacement=[regex]::Match($n,'(?m)^  audioMixer:.*$').Value;if(!$replacement){throw 'Missing mixer backend reference'}
   $result=$b.TrimEnd()+"`n"+$replacement+"`n"
  }elseif($b.Contains("guid: $selectionGuid")){
   $result=[regex]::Replace($b,'(?m)^  masterVolume:.*$','  masterVolume: {fileID: 0}')
  }else{throw "Unexpected authorized block $id"}
 }
 if($result -ne $b){$changed++};if($result -ne $n){$excluded++};$resolved[$id]=$result
}
$extra=[Text.StringBuilder]::new();$added=0;$componentsAdded=0;$prefabRootsMaterialized=0
foreach($m in [regex]::Matches($after,$pattern)){
 if(!$old.ContainsKey($m.Groups[1].Value)){
  if($m.Value.Contains('Assembly-CSharp::GameAudioMixer')){$componentsAdded++}
  elseif($m.Value -match '^--- !u!224 &\d+ stripped'){
   $prefab=[regex]::Match($m.Value,'m_PrefabInstance: \{fileID: (\d+)\}').Groups[1].Value
   if(!$old.ContainsKey($prefab)){throw 'Unexpected new prefab root'}
   $prefabRootsMaterialized++
  }else{throw 'Unexpected new scene block'}
  [void]$extra.Append($m.Value);$added++
 }
}
if($componentsAdded -ne 1){throw "Expected only one authored GameAudioMixer component, found $componentsAdded"}
$output=[Text.StringBuilder]::new();[void]$output.Append($before.Substring(0,[regex]::Match($before,$pattern).Index));$inserted=$false
foreach($m in [regex]::Matches($before,$pattern)){if($m.Value.Contains("`nSceneRoots:`n")){[void]$output.Append($extra.ToString());$inserted=$true};[void]$output.Append($resolved[$m.Groups[1].Value])}
if(!$inserted){[void]$output.Append($extra.ToString())}
[IO.File]::WriteAllText($path,$output.ToString(),[Text.UTF8Encoding]::new($false))
@{changedExistingBlocks=$changed;newAudioComponentBlocks=$componentsAdded;existingPrefabRootReferencesMaterialized=$prefabRootsMaterialized;totalNewBlocks=$added;deletedBlocks=0;unrelatedSerializerChangesExcluded=$excluded;preserved='All clips,source gains,loops,UI layout,existing callbacks,brushes,artwork and other controllers';scope='17 mixer outputs;BG autoplay ownership;SoundManager backend/component;two selection SFX legacy-volume references;Unity serialized the already-existing prefab root transform'}|ConvertTo-Json|Set-Content "$dir/scope-report.json"
Get-Content "$dir/scope-report.json"
