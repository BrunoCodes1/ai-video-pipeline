"""Blender VSE encoder for vertical Shorts: JPEG folder + WAV -> 1080x1920 H.264/AAC MP4, 30 fps.
Usage: blender -b --factory-startup --python encode_short.py -- <mix.wav> <out.mp4> <frames_dir>"""
import bpy, os, sys
wav, out, d = sys.argv[sys.argv.index("--") + 1:][:3]
sc = bpy.context.scene
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1080, 1920, 100
sc.render.fps, sc.render.fps_base = 30, 1
sc.view_settings.view_transform = 'Standard'
sc.view_settings.look = 'None'
ed = sc.sequence_editor_create()
coll = ed.strips if hasattr(ed, "strips") else ed.sequences
files = sorted(f for f in os.listdir(d) if f.endswith(".jpg"))
strip = coll.new_image("short", os.path.join(d, files[0]), 1, 1)
for f in files[1:]:
    strip.elements.append(f)
sc.frame_start, sc.frame_end = 1, len(files)
if wav and os.path.exists(wav):
    coll.new_sound("a", wav, 2, 1)
r = sc.render
try:
    r.image_settings.media_type = 'VIDEO'
except Exception:
    pass
r.image_settings.file_format = 'FFMPEG'
r.ffmpeg.format = 'MPEG4'
r.ffmpeg.codec = 'H264'
r.ffmpeg.constant_rate_factor = 'PERC_LOSSLESS'
r.ffmpeg.ffmpeg_preset = 'GOOD'
r.ffmpeg.gopsize = 30
r.ffmpeg.audio_codec = 'AAC'
r.ffmpeg.audio_bitrate = 256
r.ffmpeg.audio_channels = 'STEREO'
r.ffmpeg.audio_mixrate = 48000
r.filepath = out
bpy.ops.render.render(animation=True)
print("ENC done", out, len(files), "frames")
