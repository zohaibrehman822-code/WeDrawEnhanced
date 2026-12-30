$ErrorActionPreference='Stop'
$dir='ArtPreviews/Settings/Implementation'
$path=Join-Path $PWD 'Assets/Scenes/SampleScene2.unity'
$before=[IO.File]::ReadAllText((Join-Path $PWD 'Temp/SettingsUIRestore/Scene-before.unity.txt')).Replace("`r`n","`n")
$after=[IO.File]::ReadAllText($path).Replace("`r`n","`n")
$pattern='(?ms)^--- !u!\d+ &(-?\d+)[^\n]*\n.*?(?=^--- !u!|\z)'
$old=@{};$now=@{};[regex]::Matches($before,$pattern)|ForEach-Object{$old[$_.Groups[1].Value]=$_.Value};[regex]::Matches($after,$pattern)|ForEach-Object{$now[$_.Groups[1].Value]=$_.Value}
$report=Get-Content -Raw "$dir/authoring.json"|ConvertFrom-Json
$allowed=@{};$report.allowedOriginalBlocks|ForEach-Object{$allowed[[string]$_]=$true}
$rootGo=$old.Values|Where-Object {$_ -match '(?m)^  m_Name: SettingOpenPanel$'}
$rootId=[regex]::Match($rootGo,'component: \{fileID: (\d+)\}').Groups[1].Value
if(!$old[$rootId].Contains("`nRectTransform:`n")){throw 'Expected Settings root RectTransform'}
$childSection=[regex]::Match($old[$rootId],'(?ms)^  m_Children:.*?(?=^  m_Father:)').Value
$directChildren=@{};[regex]::Matches($childSection,'fileID: (\d+)')|ForEach-Object{$directChildren[$_.Groups[1].Value]=$true;$allowed[$_.Groups[1].Value]=$true}
$resolved=@{};$changed=0;$excluded=0
foreach($id in $old.Keys){
 if(!$now.ContainsKey($id)){throw "Existing block deleted: $id"};$b=$old[$id];$n=$now[$id];$result=$b
 if($allowed.ContainsKey($id)){
  if($b.Contains("`nRectTransform:`n")){
   foreach($field in @('m_Father','m_AnchorMin','m_AnchorMax','m_SizeDelta','m_AnchoredPosition','m_LocalPosition','m_LocalRotation','m_LocalScale')){
    $line='(?m)^  '+$field+':.*$';$replacement=[regex]::Match($n,$line).Value
    $result=[regex]::Replace($result,$line,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
   }
   if($id -eq $rootId){$section='(?ms)^  m_Children:.*?(?=^  m_Father:)';$replacement=[regex]::Match($n,$section).Value;$result=[regex]::Replace($result,$section,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})}
  }elseif($b.Contains("`nGameObject:`n")){
   $section='(?ms)^  m_Component:.*?(?=^  m_Layer:)';$replacement=[regex]::Match($n,$section).Value;$result=[regex]::Replace($b,$section,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
  }elseif($b.Contains('guid: fe87c0e1cc204ed48ad3b37840f39efc')){
   foreach($field in @('m_Sprite','m_Color','m_RaycastTarget','m_Type','m_PreserveAspect')){
    $line='(?m)^  '+$field+':.*$';$replacement=[regex]::Match($n,$line).Value;$result=[regex]::Replace($result,$line,[Text.RegularExpressions.MatchEvaluator]{param($unused)$replacement})
   }
  }else{throw "Unexpected authorized block $id"}
 }
 if($result -ne $b){$changed++};if($result -ne $n){$excluded++};$resolved[$id]=$result
}
$extra=[Text.StringBuilder]::new();$added=0
foreach($m in [regex]::Matches($after,$pattern)){if(!$old.ContainsKey($m.Groups[1].Value)){[void]$extra.Append($m.Value);$added++}}
$output=[Text.StringBuilder]::new();[void]$output.Append($before.Substring(0,[regex]::Match($before,$pattern).Index));$inserted=$false
foreach($m in [regex]::Matches($before,$pattern)){if($m.Value.Contains("`nSceneRoots:`n")){[void]$output.Append($extra.ToString());$inserted=$true};[void]$output.Append($resolved[$m.Groups[1].Value])}
if(!$inserted){[void]$output.Append($extra.ToString())}
[IO.File]::WriteAllText($path,$output.ToString(),[Text.UTF8Encoding]::new($false))
@{changedExistingBlocks=$changed;addedAuthoredUIBlocks=$added;deletedBlocks=0;unrelatedSerializationExcluded=$excluded;oldDirectChildrenRetained=$directChildren.Count;scope='Settings viewport/input image;legacy child parents;original close visual/fit;new authored UI and SettingsPanelView only';preserved='All original Button actions/callers,Canvas Scalers and sorting,audio backend/sources,gameplay/brush/navigation components and other UI'}|ConvertTo-Json|Set-Content "$dir/scope-report.json"
Get-Content "$dir/scope-report.json"
