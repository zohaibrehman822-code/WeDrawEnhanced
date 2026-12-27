$ErrorActionPreference='Stop'
$dir='ArtPreviews/Palette/SoftPop'
$path=Join-Path $PWD 'Assets/Scenes/SampleScene2.unity'
$before=[IO.File]::ReadAllText((Join-Path $PWD 'Temp/PaletteSoftPopRestore/Scene-before-fix.unity.txt')).Replace("`r`n","`n")
$after=[IO.File]::ReadAllText($path).Replace("`r`n","`n")
$pattern='(?ms)^--- !u!\d+ &(\d+)\n.*?(?=^--- !u!|\z)'
$old=@{}; $new=@{}; [regex]::Matches($before,$pattern)|ForEach-Object {$old[$_.Groups[1].Value]=$_.Value};[regex]::Matches($after,$pattern)|ForEach-Object {$new[$_.Groups[1].Value]=$_.Value}
$allowed=@{};(Get-Content -Raw "$dir/authoring.json"|ConvertFrom-Json).allowedOriginalBlocks|ForEach-Object {$allowed[[string]$_]=$true}
$motionGuid=[regex]::Match((Get-Content -Raw Assets/Scripts/UI/PaintScreenAnimationController.cs.meta),'guid: (\w+)').Groups[1].Value
$selectionGuid=[regex]::Match((Get-Content -Raw Assets/Scripts/UI/SatinPaletteSelection.cs.meta),'guid: (\w+)').Groups[1].Value
$resolved=@{}; $changed=0;$excluded=0
foreach($id in $old.Keys){
 if(!$new.ContainsKey($id)){throw "Deleted existing block $id"};$b=$old[$id];$n=$new[$id];$result=$b
 if($allowed.ContainsKey($id)){
  if($b.Contains("`nRectTransform:`n")){
   $section='(?ms)^  m_Children:.*?(?=^  m_Father:)';$replacement=[regex]::Match($n,$section).Value
   $result=[regex]::Replace($result,$section,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
   if([regex]::Match($b,'(?m)^  m_Father:.*$').Value -ne [regex]::Match($n,'(?m)^  m_Father:.*$').Value){
    foreach($field in @('m_Father','m_AnchorMin','m_AnchorMax','m_SizeDelta','m_AnchoredPosition','m_LocalPosition','m_LocalRotation','m_LocalScale')){
     $line='(?m)^  '+$field+':.*$';$replacement=[regex]::Match($n,$line).Value
     $result=[regex]::Replace($result,$line,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
    }
   }
  }elseif($b.Contains("guid: $motionGuid")){
   $section='(?ms)^  palette:.*?(?=^  brushes:)';$replacement=[regex]::Match($n,$section).Value
   $result=[regex]::Replace($b,$section,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
  }elseif($b.Contains("guid: $selectionGuid")){
   foreach($field in @('selectedScale','animateSelection','popDuration','popOvershoot')){
    $line=[regex]::Match($n,'(?m)^  '+$field+':.*$').Value;if(!$line){throw "Missing setting $field"};$result=$result.TrimEnd()+"`n"+$line+"`n"
   }
  }else{throw "Unexpected allowed block $id"}
 }
 if($result -ne $b){$changed++};if($result -ne $n){$excluded++};$resolved[$id]=$result
}
$added=0;$extra=[Text.StringBuilder]::new();foreach($m in [regex]::Matches($after,$pattern)){if(!$old.ContainsKey($m.Groups[1].Value)){[void]$extra.Append($m.Value);$added++}}
$output=[Text.StringBuilder]::new();[void]$output.Append($before.Substring(0,[regex]::Match($before,$pattern).Index));$inserted=$false
foreach($m in [regex]::Matches($before,$pattern)){if($m.Value.Contains("`nSceneRoots:`n")){[void]$output.Append($extra.ToString());$inserted=$true};[void]$output.Append($resolved[$m.Groups[1].Value])}
if(!$inserted){[void]$output.Append($extra.ToString())}
[IO.File]::WriteAllText($path,$output.ToString(),[Text.UTF8Encoding]::new($false))
@{changedExistingBlocks=$changed;newWrapperBlocks=$added;deletedBlocks=0;unrelatedSerializationExcluded=$excluded;scope='Entrance wrappers, colour-button parent/fit, motion targets, selection settings only'}|ConvertTo-Json|Set-Content "$dir/scope-report.json"
Get-Content "$dir/scope-report.json"
