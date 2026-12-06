# AboveAndBelowEarth #06: The Parasites That Take Over Their Victims. PowerShell 7.
#   .\build.ps1 -Timeline            print timeline + YouTube chapters
#   .\build.ps1 -Preview [-Every 3]  half-res stills in preview\
#   .\build.ps1 -Stills 3.2,9.8      full-res stills in stills\
#   .\build.ps1 -Mix                 mix.wav
#   .\build.ps1 -Frames              full frames in frames\ (multi-process)
#   .\build.ps1 -Encode              renders\AABE_03_Neutron_Star.mp4
param([switch]$Short, [switch]$Thumb, [switch]$Timeline, [switch]$Preview, [double]$Every = 3, [double[]]$Stills = @(), [switch]$Mix, [switch]$Frames, [switch]$Encode,
      [double]$From = 0, [double]$To = 1e9, [int]$Workers = 12, [int]$R0 = -1, [int]$R1 = -1, [string]$OutDir = "")
$ErrorActionPreference = "Stop"
$d = Split-Path -Parent $MyInvocation.MyCommand.Path
$eng = (Resolve-Path "$d\..\..\engine").Path
$blender = "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe"
$src = @(Get-ChildItem "$eng\*.cs" | ForEach-Object FullName)
Add-Type -Path $src -IgnoreWarnings -ReferencedAssemblies System.Drawing, System.Drawing.Primitives, System.Drawing.Common, System.Collections.Concurrent, System.Threading.Tasks.Parallel, System.Collections, System.Runtime, System.Linq, System.Linq.Expressions, System.Threading, System.Text.RegularExpressions, System.Console, System.ComponentModel.Primitives, System.Runtime.InteropServices

$lines = Get-Content "$d\script.txt" | Where-Object { $_ -match '\S' -and $_ -notmatch '^#' }
$n = $lines.Count
$chap = @(); $scn = @(); $caps = @(); $text = @(); $gapB = @()
foreach ($l in $lines) { $p = $l -split '\|'; $chap += [int]$p[0]; $scn += $p[1].Trim(); $caps += $p[2].Trim(); $text += $p[3].Trim(); $gapB += $(if ($p.Count -gt 4 -and $p[4].Trim()) { [double]$p[4] } else { -1 }) }
$moods = @(); $cur = "calm"
foreach ($raw in Get-Content "$d\script.txt") { if ($raw -match '^#\s*mood:\s*(\w+)') { $cur = $Matches[1] } elseif ($raw -match '\S' -and $raw -notmatch '^#') { $moods += $cur } }
$vo = @(); $dur = @()
for ($i = 0; $i -lt $n; $i++) {
  if ($text[$i].StartsWith('@')) { $vo += $null; $dur += [double]$text[$i].Substring(1) }
  else { $f = "{0}\vo\{1:D3}.wav" -f $d, $i; $vo += $f; $dur += [AabeMix]::VoiceDur($f) }
}
# natural pauses from the narrator's scene takes
$nat = @{}; if (Test-Path "$d\vo\gaps.txt") { Get-Content "$d\vo\gaps.txt" | ForEach-Object { $a, $b = $_ -split ' '; $nat[[int]$a] = [double]::Parse($b, [cultureinfo]::InvariantCulture) } }
for ($i = 0; $i -lt $n; $i++) { if ($gapB[$i] -lt 0 -and $nat.ContainsKey($i) -and $i -gt 0 -and $scn[$i] -eq $scn[$i - 1]) { $gapB[$i] = [math]::Min(0.95, [math]::Max(0.3, $nat[$i] + 0.05)) } }
# timeline: gap before each line (explicit/natural, else 0.8 on a scene change)
$lead = @{ "reveal" = 2.25; "dot_doubt" = 1.05; "ch_card" = 0 }
$ls = New-Object double[] $n; $le = New-Object double[] $n; $sh = New-Object double[] $n
# reading time: a headline that pops on a late word (the last line of a scene, or a caption line) must stay up >= $hold s,
# so stretch the pause after that line instead of cutting away while the viewer is still reading
$hold = 2.6
$lastF = New-Object double[] $n
for ($i = 0; $i -lt $n; $i++) {
  $lastF[$i] = -1
  if ($text[$i].StartsWith('@')) { continue }
  $plain = $text[$i] -replace '\{[^}]*\}', ''; $shift = 0
  foreach ($m in [regex]::Matches($text[$i], '\{([^}]*)\}')) { $lastF[$i] = ($m.Index - $shift) / [math]::Max(1, $plain.Length); $shift += $m.Length }
}
$t = 0.0
for ($i = 0; $i -lt $n; $i++) {
  $newScene = ($i -eq 0) -or ($scn[$i] -ne $scn[$i - 1])
  $gap = if ($gapB[$i] -ge 0) { $gapB[$i] } elseif ($newScene) { 0.8 } else { 0.42 }
  if ($i -gt 0 -and $lastF[$i - 1] -ge 0 -and ($newScene -or $caps[$i - 1])) {
    $tail = $dur[$i - 1] * (1 - $lastF[$i - 1])          # seconds from the pop-up word to the end of the line
    $gap = [math]::Max($gap, [math]::Min($hold, $hold + 0.25 - $tail))
  }
  $t += $gap; $ls[$i] = $t; $le[$i] = $t + $dur[$i]
  $ld = if ($lead.ContainsKey($scn[$i])) { [math]::Min($lead[$scn[$i]], $gap) } else { [math]::Min(0.25, $gap) }
  $sh[$i] = if ($i -eq 0) { 0 } else { $ls[$i] - $ld }
  $t = $le[$i]
}
for ($i = 1; $i -lt $n; $i++) { if ($scn[$i] -eq $scn[$i - 1]) { $sh[$i] = [math]::Max($sh[$i], $le[$i - 1]) } }
$total = [math]::Ceiling(($t + 0.2) * 30) / 30
$nf = [int]($total * 30)
# word-timed cues: {name} lands on the following word; time = line start + duration * character fraction
$cT = New-Object System.Collections.Generic.List[double]; $cN = New-Object System.Collections.Generic.List[string]; $cL = New-Object System.Collections.Generic.List[int]
for ($i = 0; $i -lt $n; $i++) {
  if ($text[$i].StartsWith('@')) { continue }
  $plain = $text[$i] -replace '\{[^}]*\}', ''
  $ms = [regex]::Matches($text[$i], '\{([^}]*)\}')
  $shift = 0
  foreach ($m in $ms) {
    $pos = $m.Index - $shift; $shift += $m.Length
    $cT.Add($ls[$i] + $dur[$i] * ($pos / [math]::Max(1, $plain.Length)) - 0.03); $cN.Add($m.Groups[1].Value); $cL.Add($i)
  }
}
[Ab]::Theme = "parasite"
[Ab]::Init($ls, $le, $sh, [string[]]$caps, [string[]]$scn, [int[]]$chap, $total)
[Ab]::SetCues($cT.ToArray(), $cN.ToArray(), $cL.ToArray())
[Ab]::UseAssets((Resolve-Path "$d\..\..\assets").Path)

if ($Thumb) { [Ab]::Thumb("$d\AABE_03_Neutron_Star_thumb.jpg"); "thumb ok"; return }
if ($Short) {
  # cold open as a vertical Short: from 0 to the channel sting, then a 3.5 s end card (sting audio plays under it)
  $iSting = [array]::IndexOf([string[]]$scn, "sting"); $t1 = $sh[$iSting] + 0.2
  $idx = 0..($iSting - 1) | Where-Object { -not $text[$_].StartsWith('@') }
  $capS = [double[]]($idx | ForEach-Object { $ls[$_] }); $capE = [double[]]($idx | ForEach-Object { $le[$_] })
  $capT = [string[]]($idx | ForEach-Object { ($text[$_] -replace '\{[^}]*\}', '').Trim() })
  $hookSwitch = $sh[[array]::IndexOf([string[]]$scn, "dot_doubt")]
  $sd = "$d\short_frames"; Remove-Item $sd -Recurse -ErrorAction SilentlyContinue
  [Ab]::ComposeShort("$d\frames", $sd, 0, $t1, 3.5, $capS, $capE, $capT, "THE FARTHEST STAR`nEVER SEEN...", "...MIGHT NOT BE`nA STAR?", $hookSwitch)
  [Ab]::CutWav("$d\mix.wav", "$d\short_mix.wav", 0, $t1 + 3.5, 0.8)
  New-Item -ItemType Directory -Force "$d\renders" | Out-Null
  & $blender -b --factory-startup --python "$eng\encode_short.py" -- "$d\short_mix.wav" "$d\renders\AABE_03_Neutron_Star_SHORT.mp4" "$sd" 2>&1 | Select-String "ENC|Error|Traceback" | ForEach-Object { $_.Line }
  "short: {0:N1}s" -f ($t1 + 3.5); return
}
if ($R0 -ge 0) { [Ab]::Render($OutDir, $R0, $R1, 1, 1.0, "f", 1); return }

if ($Timeline) {
  for ($i = 0; $i -lt $n; $i++) { "{0,3} {1,7:N2} {2,7:N2}-{3,7:N2} c{4} {5,-13} {6}" -f $i, $sh[$i], $ls[$i], $le[$i], $chap[$i], $scn[$i], $caps[$i] }
  "total {0:N1}s ({1}:{2:D2}), {3} frames" -f $total, [int][math]::Floor($total / 60), [int]($total % 60), $nf
  return
}
if ($Preview) {
  Remove-Item "$d\preview" -Recurse -ErrorAction SilentlyContinue
  $f0 = [int]($From * 30); $f1 = [int][math]::Min([double]$nf, $To * 30)
  [Ab]::Render("$d\preview", $f0, $f1, [int]($Every * 30), 0.5, "p", 8)
  return
}
if ($Stills.Count) {
  New-Item -ItemType Directory -Force "$d\stills" | Out-Null
  foreach ($s in $Stills) { $f = [int]($s * 30); [Ab]::Render("$d\stills", $f, $f + 1, 1, 1.0, ("s{0:N2}_" -f $s).Replace(',', '.'), 1) }
  return
}
if ($Mix) {
  [AbScoreParasite]::Build([string[]]$vo, $ls, $le, $sh, [string[]]$scn, [string[]]$moods, $cT.ToArray(), $cN.ToArray(), $cL.ToArray(), $total, "$d\mix.wav")
  "mix.wav ({0:N1}s)" -f $total; return
}
if ($Frames) {
  $dir = "$d\frames"; Remove-Item $dir -Recurse -ErrorAction SilentlyContinue; New-Item -ItemType Directory -Force $dir | Out-Null
  $clock = Get-Date; $per = [math]::Ceiling($nf / $Workers); $exe = (Get-Process -Id $PID).Path; $procs = @()
  for ($k = 0; $k -lt $Workers; $k++) {
    $s0 = $k * $per; $s1 = [math]::Min($nf, $s0 + $per); if ($s0 -ge $s1) { continue }
    $procs += Start-Process -FilePath $exe -PassThru -WindowStyle Hidden -RedirectStandardOutput "$d\w$k.log" -RedirectStandardError "$d\w$k.err" `
      -ArgumentList @("-NoProfile", "-File", "`"$d\build.ps1`"", "-R0", "$s0", "-R1", "$s1", "-OutDir", "`"$dir`"")
  }
  $procs | Wait-Process
  "frames: {0} of {1} in {2:N0}s" -f (Get-ChildItem $dir -Filter *.jpg).Count, $nf, ((Get-Date) - $clock).TotalSeconds
  return
}
if ($Encode) { pwsh -NoProfile -File "$eng\post.ps1" -Frames "$d\frames" -Wav "$d\mix.wav" -Out "$d\renders\AABE_06_Tongue.mp4"; return }
