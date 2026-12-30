$ErrorActionPreference='Stop'
$dir='ArtPreviews/Settings/ExactMatch'
$path=Join-Path $PWD 'Assets/Scenes/SampleScene2.unity'
$before=[IO.File]::ReadAllText((Join-Path $PWD 'Temp/SettingsExactRestore/Scene-before.unity.txt')).Replace("`r`n","`n")
$after=[IO.File]::ReadAllText($path).Replace("`r`n","`n")
$pattern='(?ms)^--- !u!\d+ &(-?\d+)[^\n]*\n.*?(?=^--- !u!|\z)'
$old=@{};$now=@{};[regex]::Matches($before,$pattern)|ForEach-Object{$old[$_.Groups[1].Value]=$_.Value};[regex]::Matches($after,$pattern)|ForEach-Object{$now[$_.Groups[1].Value]=$_.Value}
$root=$old.Values|Where-Object{$_ -match '(?m)^  m_Name: SettingOpenPanel$'}
$rootId=[regex]::Match($root,'&(-?\d+)').Groups[1].Value
$allowed=@{};$queue=[Collections.Generic.Queue[string]]::new();$queue.Enqueue($rootId)
while($queue.Count -gt 0){
 $id=$queue.Dequeue();if($allowed.ContainsKey($id)){continue};$allowed[$id]=$true
 foreach($m in [regex]::Matches($old[$id],'component: \{fileID: (-?\d+)\}')){
  $cid=$m.Groups[1].Value;$allowed[$cid]=$true;$block=$old[$cid]
  if($block.Contains("`nRectTransform:`n")){
   $section=[regex]::Match($block,'(?ms)^  m_Children:.*?(?=^  m_Father:)').Value
   foreach($c in [regex]::Matches($section,'fileID: (-?\d+)')){
    $child=$old[$c.Groups[1].Value];$go=[regex]::Match($child,'m_GameObject: \{fileID: (-?\d+)\}').Groups[1].Value
    if($go){$queue.Enqueue($go)}
   }
  }
 }
}
$resolved=@{};$changed=0;$excluded=0
foreach($id in $old.Keys){
 if(!$now.ContainsKey($id)){throw "Existing block deleted $id"};$result=$old[$id]
 if($allowed.ContainsKey($id) -and !$old[$id].Contains('guid: 4e29b1a8efbd4b44bb3f3716e73f07ff')){$result=$now[$id]}
 if($result -ne $old[$id]){$changed++};if($result -ne $now[$id]){$excluded++};$resolved[$id]=$result
}
$extra=[Text.StringBuilder]::new();$added=0
foreach($m in [regex]::Matches($after,$pattern)){if(!$old.ContainsKey($m.Groups[1].Value)){[void]$extra.Append($m.Value);$added++}}
$output=[Text.StringBuilder]::new();[void]$output.Append($before.Substring(0,[regex]::Match($before,$pattern).Index));$inserted=$false
foreach($m in [regex]::Matches($before,$pattern)){if($m.Value.Contains("`nSceneRoots:`n")){[void]$output.Append($extra.ToString());$inserted=$true};[void]$output.Append($resolved[$m.Groups[1].Value])}
if(!$inserted){[void]$output.Append($extra.ToString())}
[IO.File]::WriteAllText($path,$output.ToString(),[Text.UTF8Encoding]::new($false))
@{changedExistingSettingsBlocks=$changed;newAuthoredArtBlocks=$added;deletedBlocks=0;unrelatedSerializerChangesExcluded=$excluded;scope='Settings subtree visual/layout/art references only;original Button components retained byte-for-byte';outsideSettings='All original blocks preserved,including audio,gameplay,brushes,other UI and navigation'}|ConvertTo-Json|Set-Content "$dir/scope-report.json"
Get-Content "$dir/scope-report.json"
