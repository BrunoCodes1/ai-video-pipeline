# Narration via Speko, voice "Daniel" (Soniox tts-rt-v1). One take per SCENE (natural flow), then split at the
# natural pauses into vo\NNN.wav per line; vo\gaps.txt keeps the real pause before each line.
# Cue tags {..} are stripped; names are spelled phonetically. Takes are cached by text hash (vo\takes\).
#   pwsh .\tts_speko.ps1 [-Force]
param([switch]$Force)
$ErrorActionPreference = "Stop"
$d = Split-Path -Parent $MyInvocation.MyCommand.Path
$key = [Environment]::GetEnvironmentVariable('SPEKO_API_KEY', 'User'); if (-not $key) { throw "SPEKO_API_KEY not set" }
Add-Type -AssemblyName System.Net.Http
$http = [System.Net.Http.HttpClient]::new(); $http.Timeout = [TimeSpan]::FromSeconds(180)
$http.DefaultRequestHeaders.Authorization = [System.Net.Http.Headers.AuthenticationHeaderValue]::new("Bearer", $key)
$cat = Get-Content "$d\..\..\voice_test\speko_all.json" -Raw | ConvertFrom-Json
$v = $cat | Where-Object { $_.name -eq 'Daniel' -and $_.vendor -eq 'soniox' } | Select-Object -First 1
$Voice = $v.use_with.voice; $Model = $v.use_with.model; $Provider = $v.use_with.provider
"voice $Voice / $Model / $Provider"

Add-Type -TypeDefinition @"
using System; using System.IO; using System.Collections.Generic;
public static class VoSplit {
  public static short[] Read(string p, out int rate) {
    var b = File.ReadAllBytes(p); int pos = 12, off = 0, len = 0; rate = 24000;
    while (pos + 8 <= b.Length) { string id = System.Text.Encoding.ASCII.GetString(b, pos, 4); int l = BitConverter.ToInt32(b, pos + 4);
      if (id == "fmt ") rate = BitConverter.ToInt32(b, pos + 12); if (id == "data") { off = pos + 8; len = Math.Min(l, b.Length - off); break; } pos += 8 + l + (l & 1); }
    var s = new short[len / 2]; for (int i = 0; i < s.Length; i++) s[i] = BitConverter.ToInt16(b, off + i * 2); return s; }
  public static void Write(string p, short[] s, int a, int e, int rate) {
    using (var w = new BinaryWriter(File.Create(p))) { int n = Math.Max(0, e - a);
      w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n * 2); w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
      w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
      w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(n * 2); for (int i = a; i < e; i++) w.Write(s[i]); } }
  // Returns cut points: for n lines, [start0,end0,start1,end1,...] in samples, plus gaps (seconds) before lines 1..n-1.
  public static double[] Split(short[] s, int rate, int n, double[] charFrac) {
    int fr = rate / 100; int F = s.Length / fr; var rms = new double[F]; double mx = 0;
    for (int f = 0; f < F; f++) { double a = 0; for (int i = 0; i < fr; i++) { double x = s[f * fr + i] / 32768.0; a += x * x; } rms[f] = Math.Sqrt(a / fr); mx = Math.Max(mx, rms[f]); }
    double th = mx * 0.045; var sil = new bool[F]; for (int f = 0; f < F; f++) sil[f] = rms[f] < th;
    int first = 0; while (first < F && sil[first]) first++; int last = F - 1; while (last > first && sil[last]) last--;
    var runs = new List<int[]>();
    for (int f = first; f <= last; ) { if (sil[f]) { int a = f; while (f <= last && sil[f]) f++; if (f - a >= 12) runs.Add(new[] { a, f }); } else f++; }
    // choose n-1 runs: prefer long runs near the expected (char-proportional) boundary
    var cuts = new List<int[]>(); double span = last - first;
    for (int k = 1; k < n; k++) {
      double exp = first + span * charFrac[k]; int[] best = null; double bs = -1e9;
      foreach (var r in runs) { if (cuts.Contains(r)) continue; double mid = (r[0] + r[1]) / 2.0; double score = (r[1] - r[0]) * 1.0 - Math.Abs(mid - exp) * 0.9; if (score > bs) { bs = score; best = r; } }
      if (best == null) return null; cuts.Add(best); }
    cuts.Sort((x, y) => x[0].CompareTo(y[0]));
    var outp = new double[n * 2 + (n - 1)];
    int st = first;
    for (int k = 0; k < n; k++) { int en = k < n - 1 ? cuts[k][0] : last + 1;
      outp[k * 2] = Math.Max(0, (st - 4)) * fr; outp[k * 2 + 1] = Math.Min(F, en + 8) * fr;
      if (k < n - 1) { outp[n * 2 + k] = (cuts[k][1] - cuts[k][0]) / 100.0; st = cuts[k][1]; } }
    return outp; }
}
"@

function Get-CleanText([string]$t) {
  $t = $t -replace '\{[^}]*\}', ''
  $t = $t -replace "Earendel's", "Air-en-dell's" -replace 'Earendel', 'Air-en-dell'
  $t = $t -replace 'Pascale', 'Pas-kahl' -replace 'hákarl', 'how-kartl' -replace 'Skalugsuak', 'Skah-loog-soo-ak' -replace 'Phronima', 'Fro-nee-ma' -replace 'Sacculina', 'Sack-you-leena' -replace 'Gnocchi', 'Nyokee' -replace 'Lasagne', 'Lasanya'
  return $t.Trim()
}
$lines = Get-Content "$d\script.txt" | Where-Object { $_ -match '\S' -and $_ -notmatch '^#' }
$scn = @(); $txt = @()
foreach ($l in $lines) { $p = $l -split '\|'; $scn += $p[1].Trim(); $txt += $p[3].Trim() }
# the narrator's pace follows the "# mood:" of each line; a take never crosses a mood change
$pace = @{ calm = 0.94; wonder = 0.93; unease = 0.93; creeping = 0.89; dread = 0.86; horror = 0.9; chase = 1.04; hollow = 0.88; sorrow = 0.86; silence = 0.9 }
$mood = @(); $cur = "calm"
foreach ($raw in Get-Content "$d\script.txt") { if ($raw -match '^#\s*mood:\s*(\w+)') { $cur = $Matches[1] } elseif ($raw -match '\S' -and $raw -notmatch '^#') { $mood += $cur } }
$vo = "$d\vo"; New-Item -ItemType Directory -Force "$vo\takes" | Out-Null
Get-ChildItem $vo -Filter "???.wav" | Remove-Item
$gaps = @{}
$sha = [Security.Cryptography.SHA1]::Create()
$i = 0
while ($i -lt $lines.Count) {
  if ($txt[$i].StartsWith('@')) { $i++; continue }
  $solo = @("p6_open"); $j = $i; while (-not ($solo -contains $scn[$i]) -and $j + 1 -lt $lines.Count -and $scn[$j + 1] -eq $scn[$i] -and $mood[$j + 1] -eq $mood[$i] -and -not $txt[$j + 1].StartsWith('@')) { $j++ }
  $idx = $i..$j; $parts = $idx | ForEach-Object { Get-CleanText $txt[$_] }
  $text = [string]::Join("`n`n", $parts)
  $h = [BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes("$text|$Voice|$($pace[$mood[$i]])"))).Replace("-", "").Substring(0, 16)
  $take = "$vo\takes\$h.wav"
  if ($Force -or -not (Test-Path $take)) {
    $body = @{ text = $text; intent = @{ language = "en" }; voice = $Voice; model = $Model; provider = $Provider; workload = "narration"; speed = $pace[$mood[$i]] } | ConvertTo-Json -Depth 5
    for ($try = 1; $try -le 4; $try++) {
      $res = $http.PostAsync("https://api.speko.dev/v1/synthesize", [System.Net.Http.StringContent]::new($body, [Text.Encoding]::UTF8, "application/json")).GetAwaiter().GetResult()
      if ([int]$res.StatusCode -ne 429 -and [int]$res.StatusCode -lt 500) { break }; Start-Sleep -Milliseconds (1000 * $try)
    }
    if (-not $res.IsSuccessStatusCode) { throw "scene at line ${i}: HTTP $([int]$res.StatusCode) $($res.Content.ReadAsStringAsync().Result)" }
    $bytes = $res.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult(); $ct = "$($res.Content.Headers.ContentType)"
    if ($ct -notmatch 'pcm') { throw "unexpected content type $ct" }
    $rate = if ($ct -match 'rate=(\d+)') { [int]$Matches[1] } else { 24000 }
    $pcm = New-Object short[] ($bytes.Length / 2); [Buffer]::BlockCopy($bytes, 0, $pcm, 0, $bytes.Length)
    [VoSplit]::Write($take, $pcm, 0, $pcm.Length, $rate)
  }
  $rate = 0; $s = [VoSplit]::Read($take, [ref]$rate)
  $n = $idx.Count
  $lens = $parts | ForEach-Object { $_.Length }; $tot = ($lens | Measure-Object -Sum).Sum; $acc = 0; $cf = @()
  foreach ($L in $lens) { $cf += $acc / $tot; $acc += $L }
  $cut = if ($n -gt 1) { [VoSplit]::Split($s, $rate, $n, [double[]]$cf) } else { [VoSplit]::Split($s, $rate, 1, [double[]]@(0.0)) }
  if (-not $cut) { throw "could not split scene at line $i ($n lines)" }
  $msg = @()
  for ($k = 0; $k -lt $n; $k++) {
    [VoSplit]::Write(("{0}\{1:D3}.wav" -f $vo, $idx[$k]), $s, [int]$cut[$k * 2], [int]$cut[$k * 2 + 1], $rate)
    $sec = ($cut[$k * 2 + 1] - $cut[$k * 2]) / $rate; $exp = $lens[$k] / 15.5
    $msg += "{0:N1}s(~{1:N1})" -f $sec, $exp
    if ($k -gt 0) { $gaps[$idx[$k]] = $cut[$n * 2 + $k - 1] }
  }
  "{0,-13} lines {1}-{2}: {3}" -f $scn[$i], $i, $j, ($msg -join ' ')
  $i = $j + 1
}
$gaps.GetEnumerator() | Sort-Object Name | ForEach-Object { "{0} {1:0.000}" -f $_.Name, $_.Value } | Set-Content "$vo\gaps.txt"
"done"


