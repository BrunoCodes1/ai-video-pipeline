# Rules and handoff notes

These are the standing rules the channel owner set for every video. They are the "human review" part of the pipeline: the AI proposes and builds, and these rules plus a person's sign-off decide what ships.

## Quality bar (visuals)
- A new shot about every 3 seconds: wide, big close-up, macro, point of view, low pass with foreground, action, reaction.
- Characters' faces act (curious, alarmed, chewing, sleepy). Never one fixed expression.
- Something happens in every shot. Long holds on one creature in one pose are rejected.
- Keep the 2D cartoon style, add depth and contrast (parallax layers, rim light, cast shadows, vignette). A 3D look was tried and rejected.
- See `AABE_Style_Bible.md` for the full visual and story rules.

## Story
- One subject and one story per video, told as a tense second-person journey rather than a list of fun facts.
- A strong hook in the first seconds, with the subject on screen from the first frame.
- No chapter cards, case numbering or description timestamps on the short-form format.
- Every fact is checked against sources. Anything uncertain is worded as "probably" or "scientists think".

## Sound
- A constant bed under the voice, with energy changes every 20-30 seconds. See `AABE_Sound_Design.md`.
- All music and effects are generated in code, so there is no sampled or copyrighted audio.
- Final loudness is normalised to about -14 LUFS.

## Review steps before anything is published
1. **Sample first.** Render and approve a 30-60 second sample before a full render.
2. **Frame audit.** Sample frames a few seconds apart and reject stretches where neighbours look alike.
3. **Watch the whole video.** A person watches the full render before upload.
4. **Upload pack.** Title options, description, pinned comment, thumbnails and playlist are written down before upload.
5. **Disclosure.** Descriptions say the voices are AI-generated and the visuals and audio are original.
6. **Wait for checks.** After upload, wait for processing and the copyright check to finish before setting the video Public. Never click "Publish anyway".
7. **Verify after publishing.** Reload the video's Details page and confirm the title, description, playlist and audience actually saved.
8. **Hands off tests.** Do not change the thumbnail or title of a video while an A/B test is running.

## Mistakes that became rules
- **Published while checks were still running.** An early Short was made public while YouTube's checks were at a few percent, which risks the video being limited. Rule 6 above exists because of it.
- **A description that did not save.** One Short went live with an empty description, so it had no AI-voice disclosure, even though the text had been typed in. Rule 7 exists because of it.
- **A visual style the owner rejected.** A 3D character was built and judged unpleasant, so the style rule is now "keep 2D, add depth" and 3D is not proposed again.
- **A secret pasted into chat.** The rule is that API keys live only in an environment variable (`SPEKO_API_KEY`), are never stored in files, and a key that is pasted anywhere is treated as leaked and rotated.

## Who does what
- **Automated:** research drafts, script drafting, voice generation, animation rendering, music and effects, mixing, encoding, thumbnails, and the upload pack text.
- **Done by a person:** choosing topics, approving scripts and samples, watching each video, picking files in the upload dialog, the final publish decision, and checking results afterwards.
