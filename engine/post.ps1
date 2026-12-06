# Final encode with FFmpeg: bloom (bright areas bleed light), gentle grade, fine film grain, two-pass loudness
# mastering to YouTube's -14 LUFS / -1.5 dBTP, NVENC H.264 high quality.
#   pwsh post.ps1 -Frames <dir> -Wav <mix.wav> -Out <file.mp4> [-Prefix f] [-Bloom 0.55]
param([Parameter(Mandatory)][string]$Frames, [Parameter(Mandatory)][string]$Wav, [Parameter(Mandatory)][string]$Out, [string]$Prefix = "f", [double]$Bloom = 0.55, [double]$Grain = 4)
$ErrorActionPreference = "Stop"
$ff = (Get-Command ffmpeg -ErrorAction SilentlyContinue).Source
if (-not $ff) { $ff = (Get-ChildItem "$env:LOCALAPPDATA\Microsoft\WinGet\Packages" -Recurse -Filter ffmpeg.exe | Select-Object -First 1).FullName }
$inv = [cultureinfo]::InvariantCulture
# pass 1: measure loudness
$m = & $ff -hide_banner -nostats -i $Wav -af "loudnorm=I=-14:TP=-1.5:LRA=11:print_format=json" -f null - 2>&1 | Out-String
$j = ($m.Substring($m.LastIndexOf('{'))).Substring(0, $m.Substring($m.LastIndexOf('{')).IndexOf('}') + 1) | ConvertFrom-Json
$la = "loudnorm=I=-14:TP=-1.5:LRA=11:measured_I=$($j.input_i):measured_TP=$($j.input_tp):measured_LRA=$($j.input_lra):measured_thresh=$($j.input_thresh):offset=$($j.target_offset):linear=true"
$vf = "[0:v]format=gbrp,split[a][b];[b]curves=all='0/0 0.62/0 1/1',gblur=sigma=22[bl];[a][bl]blend=all_mode=screen:all_opacity={0},format=yuv420p,eq=contrast=1.05:saturation=1.1:gamma=0.98,noise=c0s={1}:c0f=t[v]" -f $Bloom.ToString($inv), $Grain.ToString($inv)
New-Item -ItemType Directory -Force (Split-Path $Out) | Out-Null
& $ff -hide_banner -y -loglevel error -stats -framerate 30 -start_number 1 -i (Join-Path $Frames "$Prefix%06d.jpg") -i $Wav `
  -filter_complex "$vf;[1:a]$la,aresample=48000[au]" -map "[v]" -map "[au]" `
  -c:v h264_nvenc -preset p7 -tune hq -rc vbr -cq 19 -b:v 0 -maxrate 24M -bufsize 48M -profile:v high -bf 3 `
  -c:a aac -b:a 320k -ar 48000 -movflags +faststart $Out
"loudness in: {0} LUFS -> -14 LUFS" -f $j.input_i
Get-Item $Out | ForEach-Object { "{0} ({1:N1} MB)" -f $_.FullName, ($_.Length / 1MB) }
