# "Above or Below?" #2.  pwsh -NoProfile -File .\build2.ps1 [-Check]   (voice: voice.ps1)
param([switch]$Check)
$ErrorActionPreference = "Stop"
$d = $PSScriptRoot; $root = (Resolve-Path "$d\..\..").Path; $eng = "$root\engine"
Add-Type -Path "$d\Run.cs", "$d\Round2.cs", "$d\Aftermath.cs", "$eng\AabeAudio.cs" -IgnoreWarnings -ReferencedAssemblies System.Drawing, System.Drawing.Primitives, System.Drawing.Common, System.Collections, System.Runtime, System.Linq, System.Console, System.ComponentModel.Primitives, System.Runtime.InteropServices, System.Threading.Tasks.Parallel, System.Threading, System.Threading.Thread
$vo = @(0..11 | ForEach-Object { "{0}\vo\{1:D3}.wav" -f $d, $_ })
$dur = @($vo | ForEach-Object { [AabeMix]::VoiceDur($_) })
# gaps after each line leave room for Pip's noises and the impact
$gap = @(0.1, 0.1, 0.55, 1.45, 0.1, 0.15, 0.55, 0.8, 0.05, 0.55, 0.45, 0.9)
$ls = [double[]]::new(12); $le = [double[]]::new(12); $t = 0.05
for ($i = 0; $i -lt 12; $i++) { $ls[$i] = $t; $le[$i] = $t + $dur[$i]; $t = $le[$i] + $gap[$i] }
$total = [math]::Ceiling($t * 30) / 30
[RunTest]::Comment = "$d\comment.png"
$font = (Get-ChildItem "$root\assets" -Recurse -Filter 'Anton*.ttf' | Select-Object -First 1).FullName
$cut = [RunTest]::Setup($ls, $le, $total, $font)
"total {0:N1}s; cuts {1}" -f $total, (($cut | ForEach-Object { "{0:N1}" -f $_ }) -join ' ')
$fr = "$d\frames2"; if (Test-Path $fr) { Remove-Item $fr -Recurse -Force }; New-Item -ItemType Directory $fr | Out-Null
if ($Check) {
  # two frames from every shot
  $idx = [int[]]@(for ($i = 0; $i -lt $cut.Count; $i++) { $end = if ($i + 1 -lt $cut.Count) { $cut[$i + 1] } else { $total }; foreach ($k in 0.4, 0.82) { [int](($cut[$i] + ($end - $cut[$i]) * $k) * 30) } })
  [RunTest]::Render($fr, 30, $idx)
  ffmpeg -y -loglevel error -framerate 1 -i "$fr\f%06d.jpg" -vf "scale=270:480,tile=7x4" -frames:v 1 "$d\check2.png"
  "check sheet: $($idx.Count) frames"; return
}
# Pip: "Uh oh" after line 2, "Waaah" on the impact, "Eep" after line 7, "Yay" at the end
$pip = [string[]]@(4, 2, 5, 6 | ForEach-Object { "$d\vo\pip$_.wav" })
$pipT = [double[]]@(($le[2] + 0.02), ($cut[5] + 0.05), ($le[7] + 0.05), ($le[11] + 0.05))
[RunTest]::Mix([string[]]$vo, $pipT, $pip, $total, "$d\mix2.wav")
[RunTest]::Render($fr, 30, $null)
New-Item -ItemType Directory -Force "$d\renders" | Out-Null
& "$eng\post.ps1" -Frames $fr -Wav "$d\mix2.wav" -Out "$d\renders\AABE_AboveOrBelow_02.mp4" -Bloom 0.3 -Grain 2
