
# Wavicler

Tool for manipulating and slicing audio waves. The general idea is to use it to
chop up pieces of audio into chunks that can be used in a music production DAW. The
selection can be by sample, time, or beats (based on user supplied BPM). Note that internally
everything is referenced by sample index.

Caveats:
- Mono only.
- Everything internal is set by AudioLibConfig.SampleRate (default 32 bit fp 44.1kHz).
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
- Selection snap TODO2 options)
- Simple marker with navigation

## Keys
- G - reset gain
- H - reset to initial full view
- M - go to marker
- S - go to selection

## Mouse
- scroll => X pan
- ctrl-scroll => zoom
- shift-scroll => Y gain
- dblclick-left sets marker
- ctrl-dblclick-left sets selection start
- shift-dblclick-left sets selection end/length
- click-right opens context menu

## Tools
- split stereo file into two wavs
- combine stereo file into mono wav
- resample file to AudioLibConfig.SampleRate
- edit settings.
- about.
