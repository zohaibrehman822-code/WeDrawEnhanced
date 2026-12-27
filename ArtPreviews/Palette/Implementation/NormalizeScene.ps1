$ErrorActionPreference = 'Stop'
$dir = 'ArtPreviews/Palette/Implementation'
if (!(Test-Path "$dir/unload-result.txt")) { throw 'Unload source scene before normalization.' }
$baseline = [IO.File]::ReadAllText((Join-Path $PWD 'Temp/PaletteRestore/Scene-before.unity.txt')).Replace("`r`n", "`n")
$path = Join-Path $PWD 'Assets/Scenes/SampleScene2.unity'
$current = [IO.File]::ReadAllText($path).Replace("`r`n", "`n")
$pattern = '(?ms)^--- !u!\d+ &(\d+)\n.*?(?=^--- !u!|\z)'
$old = @{}; [regex]::Matches($baseline, $pattern) | ForEach-Object { $old[$_.Groups[1].Value] = $_.Value }
$now = @{}; $matches = [regex]::Matches($current, $pattern); $matches | ForEach-Object { $now[$_.Groups[1].Value] = $_.Value }
$allowed = @{}; (Get-Content -Raw "$dir/authoring.json" | ConvertFrom-Json).allowedOriginalBlocks | ForEach-Object { $allowed[[string]$_] = $true }
foreach ($id in $old.Keys) { if (!$now.ContainsKey($id)) { throw "Existing block deleted: $id" } }
$output = [Text.StringBuilder]::new(); [void]$output.Append($baseline.Substring(0, [regex]::Match($baseline,$pattern).Index))
$resolved=@{}; $newBlocks=[Text.StringBuilder]::new()
$changed = 0; $restored = 0; $added = 0
foreach ($m in $matches) {
    $id = $m.Groups[1].Value; $after = $m.Value
    if (!$old.ContainsKey($id)) { [void]$newBlocks.Append($after); $added++; continue }
    $before = $old[$id]; $result = $before
    if ($allowed.ContainsKey($id)) {
        if ($before.Contains("`nRectTransform:`n")) {
            $section = '(?ms)^  m_Children:.*?(?=^  m_Father:)'
            $replacement = [regex]::Match($after, $section).Value
            $result = [regex]::Replace($before, $section, [Text.RegularExpressions.MatchEvaluator]{ param($unused) $replacement })
        } elseif ($before.Contains("`nGameObject:`n")) {
            if ($before -match '(?m)^  m_Name: (DrawingPanel|FillModePanel|Mode3Panel)$') {
                $section = '(?ms)^  m_Component:.*?(?=^  m_Layer:)'
                $replacement = [regex]::Match($after, $section).Value
                $result = [regex]::Replace($before, $section, [Text.RegularExpressions.MatchEvaluator]{ param($unused) $replacement })
            } else {
                if ($before -notmatch '(?m)^  m_Name: Gloss$') { throw "Unexpected GameObject: $id" }
                $result = [regex]::Replace($before, '(?m)^  m_IsActive: \d+$', '  m_IsActive: 0')
            }
        } elseif ($before.Contains('guid: fe87c0e1cc204ed48ad3b37840f39efc')) {
            foreach ($field in @('m_Material','m_Sprite','m_Type','m_PreserveAspect','m_PixelsPerUnitMultiplier')) {
                $line = '(?m)^  ' + $field + ':.*$'
                $replacement = [regex]::Match($after, $line).Value
                if (!$replacement) { throw "Missing Image field $id $field" }
                $result = [regex]::Replace($result, $line, [Text.RegularExpressions.MatchEvaluator]{ param($unused) $replacement })
            }
        } else { throw "Unexpected authorized block: $id" }
    }
    if ($result -ne $before) { $changed++ }
    if ($result -ne $after) { $restored++ }
    $resolved[$id]=$result
}
$inserted=$false
foreach($m in [regex]::Matches($baseline,$pattern)) {
    if($m.Value.Contains("`nSceneRoots:`n")) {[void]$output.Append($newBlocks.ToString());$inserted=$true}
    [void]$output.Append($resolved[$m.Groups[1].Value])
}
if(!$inserted){[void]$output.Append($newBlocks.ToString())}
$normalized = $output.ToString()
[IO.File]::WriteAllText($path, $normalized, [Text.UTF8Encoding]::new($false))
@{changedOriginalBlocks=$changed;addedBlocks=$added;deletedBlocks=0;serializationDriftRestored=$restored;originalColourValuesAndCallbacks='unchanged';originalTransforms='only authored selection children added'} | ConvertTo-Json | Set-Content "$dir/scope-report.json"
Get-Content "$dir/scope-report.json"
