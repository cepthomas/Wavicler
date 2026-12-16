
# Wavicler

Tool for manipulating and slicing audio waves. The general idea is to use it to
chop up pieces of audio into chunks that can be used in a music production DAW. The
selection can be by sample, time, or beats (based on user supplied BPM). Note that internally
everything is referenced by sample index.

Caveats:
- Mono only.
- Everything internal is set by `AudioLibConfig.SampleRate` (default 32 bit fp 44.1kHz).
- Uses int for sample index. This gives us a theoretical maximum clip time of about 1.3 hours.
  In actuality it uses a setting from AudioLib to limit this (default is 10 minutes).
  This gives plenty of time for the purpose of this application.

# UI

- Standard file menu.
- Open an audio file in a wave display with zoom and scroll
- If it's a stereo file it is converted to mono
- Select a region by:
  - Time
  - Sample
  - Beat (requires valid tempo set)
- Selection play, rewind, loop on/off, auto-start on/off
- Selection snap
- Simple marker with navigation
- [Wave Viewer](https://github.com/cepthomas/AudioLib#waveviewer)

## Tools
- Split stereo file into two wavs
- Combine stereo file into mono wav
- Resample file to `AudioLibConfig.SampleRate`
- Edit settings
- About
