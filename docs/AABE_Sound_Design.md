# AboveAndBelowEarth: sound design rules (all episodes)

All audio is generated in code (AabeAudio.cs), not sampled: no copyright risk. Narration comes from a text-to-speech service (see the README).

## The bed never stops (except on purpose)
There is always something under the voice, so a pause never sounds like a dead video. The bed has three layers:
1. **Drone:** a sub-bass tone (Above: warm sine; Below: darker, with slow "pressure" swells).
2. **Pad:** slow evolving chords, one chord every ~8 s, with a filter that slowly opens and closes. This carries the emotion.
3. **Texture:** Above = high shimmer and sparkle "star" plinks. Below = muffled water rumble, sonar-like pings, bubbles.

The bed automatically **ducks under the narration** (about −10 dB while he talks) and comes back up in the gaps. That "breathing" keeps the energy moving without fighting the voice.

## Energy map for a 10-min video
| Moment | What the audio does |
|---|---|
| Cold open (0:00–0:45) | Starts sparse (drone + shimmer). Hits on text slams. **Hard silence** on the big open-loop line. Riser into a boom on the reveal, then the full pad blooms. |
| Chapter starts | Whoosh + soft hit on the title card, then a new chord colour (changes key or texture each chapter so it never feels looped). |
| Explanations (diagrams) | Lighter bed + a gentle slow pulse (~60 bpm "heartbeat"), so it feels like progress. |
| Reveals / big numbers | Riser 1–2 s before, impact + bell on the number. |
| Emotional beats ("we're looking at a ghost") | Everything drops to the drone alone, then one sustained chord. |
| The twist (Ch. 5) | Minor key, detuned pad, a ticking pulse that speeds up slightly. Glitch stutter on the "2025" card. |
| Ending | Biggest, warmest chord of the video, swell under the comment question, then the "ABOVE" bell sting. |

## Rules
- Something changes in the audio at least every 20–30 s (a chord, texture, hit or drop). Never the same 8-bar loop for a whole chapter.
- At most **2 total silences** per video; they're the payoff for the biggest lines.
- Impacts only on text slams and reveals, not on every cut (it numbs viewers).
- Mix targets: voice peaks around −3 dBFS; bed about −24 dB under speech, about −14 dB in gaps. Loudness about −14 LUFS for YouTube.
- Above episodes are brighter (major/lydian colours, shimmer). Below episodes are darker (lower key, muffled, sonar). The two sound like siblings, not the same track.
