# Narrator lines for Round 2 (Speko, inworld "Alex"). Key comes from the user's env var.
$ErrorActionPreference = "Stop"
$d = $PSScriptRoot; $root = (Resolve-Path "$d\..\..").Path
$lines = @(
  "Run, Pip!"
  "Above: the last day of the dinosaurs."
  "This looks bad."
  "That is worse."
  "Searing heat! Wildfires! Giant waves!"
  "Soot and sulfur block the sun. Everything freezes."
  "Pip taps out."
  "Below: giant sea bugs."
  "Their little cousins love tongues. Fish tongues, usually."
  "Gross. Not deadly."
  "Below wins! One all. You pick the tiebreaker!"
  "This video came from one of our subscribers' comments. So, thank you!"
)
$key = [Environment]::GetEnvironmentVariable('SPEKO_API_KEY', 'User'); if (-not $key) { throw "SPEKO_API_KEY not set" }
$v = Get-Content "$root\voice_test\speko_all.json" -Raw | ConvertFrom-Json | Where-Object { $_.id -eq 'inworld:Alex' } | Select-Object -First 1
for ($i = 0; $i -lt $lines.Count; $i++) {
  if (Test-Path ("{0}/vo/{1:D3}.wav" -f $d, $i)) { continue }   # delete a file to re-record it
  $body = @{ text = $lines[$i]; intent = @{ language = "en" }; voice = $v.use_with.voice; model = $v.use_with.model; provider = $v.use_with.provider; workload = "narration"; speed = 1.1 } | ConvertTo-Json -Depth 5
  $r = Invoke-WebRequest -Uri "https://api.speko.dev/v1/synthesize" -Method Post -Headers @{ Authorization = "Bearer $key" } -ContentType "application/json" -Body $body -TimeoutSec 180
  $ct = "$($r.Headers['Content-Type'])"; if ($ct -notmatch 'pcm') { throw "unexpected content type $ct" }
  $rate = if ($ct -match 'rate=(\d+)') { [int]$Matches[1] } else { 24000 }
  $b = $r.RawContentStream.ToArray()
  # trim silence at both ends
  $a = 0; $z = [int]($b.Length / 2) - 1
  while ($a -lt $z -and [math]::Abs([BitConverter]::ToInt16($b, $a * 2)) -lt 400) { $a++ }
  while ($z -gt $a -and [math]::Abs([BitConverter]::ToInt16($b, $z * 2)) -lt 400) { $z-- }
  $a = [math]::Max(0, $a - 600); $z = [math]::Min([int]($b.Length / 2) - 1, $z + 2400); $len = ($z - $a + 1) * 2
  $w = [IO.BinaryWriter]::new([IO.File]::Create(("{0}\vo\{1:D3}.wav" -f $d, $i)))
  $w.Write([Text.Encoding]::ASCII.GetBytes("RIFF")); $w.Write([int](36 + $len)); $w.Write([Text.Encoding]::ASCII.GetBytes("WAVEfmt "))
  $w.Write([int]16); $w.Write([int16]1); $w.Write([int16]1); $w.Write([int]$rate); $w.Write([int]($rate * 2)); $w.Write([int16]2); $w.Write([int16]16)
  $w.Write([Text.Encoding]::ASCII.GetBytes("data")); $w.Write([int]$len); $w.Write($b, $a * 2, $len); $w.Close()
  "line $i  {0:N1}s" -f ($len / 2 / $rate)
}
