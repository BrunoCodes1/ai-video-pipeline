# AI video pipeline (portfolio project)

A one-person, AI-assisted workflow that turns a topic into a finished, narrated, animated YouTube video, with written quality rules and human review steps before anything is published. It was built for a small science and deep-sea channel, *AboveAndBelowEarth*, and this repo is the cleaned-up code and rules behind it.

**Example output:**

- [AboveAndBelowEarth](https://www.youtube.com/@AboveAndBelowEarth): space and deep-sea science. The code in this repo is from this channel.
- [AllThingzBall](https://www.youtube.com/@AllThingzBall): animated football stories and quizzes, made with a similar Claude Code workflow.

**Results:** about 49,000 views across the two channels (public counts on 7 December 2026; both channels were under two weeks old).

**How much is Claude:** Claude Code writes the scripts, builds the visuals and sound, plans the schedule, and does much of the publishing work in YouTube Studio through browser automation. I set the direction, approve samples and publishing, and pick the files to upload.

> This is a working project from a real channel, shared as a portfolio piece. It is not a polished product. See "What is not included" and "Limits" below.

## What it does, from topic to finished video

1. **Topic and research.** A person picks a topic (sometimes a viewer comment). The AI gathers and cross-checks facts against sources.
2. **Script.** A script is drafted, fact-checked and tightened into one tense story. Each line carries a scene name, an on-screen caption, the narration, and a pause length. `# mood:` lines tell the audio and narrator pacing what to feel like. See `examples/long_video_ep06/script.txt`.
3. **Voiceover.** Each line is sent to a text-to-speech service and saved as its own audio file, with natural pauses kept.
4. **Animation.** Custom C# drawing code renders every frame of a 2D cartoon: parallax layers, lighting, shadows, camera moves, characters with acting faces. Frames render in parallel across several worker processes.
5. **Sound.** Music, ambience and sound effects are generated in code (`engine/AabeAudio.cs` and the `AbScore*.cs` files), then mixed under the voice with automatic ducking.
6. **Encode.** FFmpeg adds bloom, grade and film grain, normalises loudness to about -14 LUFS, and encodes H.264 (`engine/post.ps1`).
7. **Thumbnails and upload pack.** Thumbnail variants are rendered by code. Title options, description (with AI-voice disclosure), pinned comment and playlist are written into an upload pack.
8. **Upload and checks.** A person picks the file in YouTube Studio. Claude fills in the details, waits for the checks, schedules or publishes once a person approves, and verifies what saved.

## Tools used at each step

| Step | Tool |
|---|---|
| Orchestration, code writing, running builds | Claude Code |
| Script drafting | A smaller Claude model, then fact-checked and edited by the main model and a person |
| Voice | Speko text-to-speech API (voices from several providers) |
| Animation | C# with `System.Drawing` (GDI+), compiled on the fly with PowerShell 7 `Add-Type` |
| Audio | Generated in code (`AabeAudio.cs`) |
| Encoding | FFmpeg, NVIDIA NVENC hardware encoding |
| Optional encode for some Shorts | Blender (`encode_short.py`) |
| Upload, scheduling and A/B tests | YouTube Studio, with browser automation and human approval |

## Quality rules and human review

The full list is in [`docs/RULES.md`](docs/RULES.md), with the visual and story rules in [`docs/AABE_Style_Bible.md`](docs/AABE_Style_Bible.md) and the audio rules in [`docs/AABE_Sound_Design.md`](docs/AABE_Sound_Design.md). In short:

- A new shot about every 3 seconds, faces that act, something happening in every shot, one story per video.
- Facts checked against sources; AI voice disclosed in every description; original visuals and audio only.
- A person approves a short sample before a full render, watches the whole video before upload, waits for YouTube's checks, and verifies the saved details after publishing.

## Mistakes that became rules

- **Publishing before checks finished.** A Short was made public while YouTube's checks were still running. Now the rule is to wait for processing and checks and never click "Publish anyway".
- **A description that did not save.** A Short went live with an empty description, so it had no AI-voice disclosure. Now every publish ends with reloading the Details page and confirming what saved.

## How to run it

Requirements (Windows): PowerShell 7, FFmpeg on PATH, an NVIDIA GPU for the NVENC encode (change the encoder in `engine/post.ps1` otherwise), and a Speko API key.

```powershell
# Put the key in an environment variable. Never put it in a file.
[Environment]::SetEnvironmentVariable('SPEKO_API_KEY', '<paste your key here>', 'User')
```

The example builds expect these folders next to `engine/`, which are **not** in the repo:

- `assets/` for fonts (for example Anton) and any imagery. `engine/AbAssets.cs` documents what it looks for.
- `voice_test/speko_all.json`, a list of the TTS provider's voices that the voice scripts read.

Then, from an example folder (for example `examples/long_video_ep06`):

```powershell
.\tts_speko.ps1          # record narration, one file per line
.\build.ps1 -Timeline    # print the timeline
.\build.ps1 -Preview     # half-size preview stills
.\build.ps1 -Mix         # generate and mix the soundtrack
.\build.ps1 -Frames      # render all frames across worker processes
.\build.ps1 -Encode      # final encode with bloom, grade and loudness
```

I checked that all of `engine/` compiles in this cleaned copy, but I have not rendered a full video from it on a fresh machine. The code is what ran on the original project, with only relative paths adjusted for the new folder layout.

## What is automated and what is manual

- **Automated:** script drafting, voice generation, frame rendering, music and effects, mixing, encoding, thumbnails, upload-pack text, filling in upload details and scheduling.
- **Manual:** choosing topics, approving scripts, samples and publishing, watching every video, picking files in the upload dialog, and reviewing results.

## Repository layout

- `engine/` shared C# animation and audio code, plus `post.ps1` (final encode)
- `examples/long_video_ep06/` build and voice scripts and the script for one long video
- `examples/pip_short_02/` source for a vertical Short with a cartoon character
- `docs/` the written rules

## What is not included

Video, audio and image files, third-party model and asset packs, sound-effect bundles, voice test files, the voice catalogue, API keys, and anything about the channel's account or its viewers.

## Limits

- Windows only as written. The rendering code uses GDI+ and PowerShell.
- The view count above is a snapshot of a very new project, not a claim about revenue or growth.
- Voices are AI-generated and are disclosed as such on every video.
