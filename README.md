# Jezero Crater: Perseverance Mission

Drive NASA's Perseverance rover across a 3D Jezero Crater built from real Mars elevation data and orbital photos.
Find and scan four hidden science targets, drill rock cores with the robotic arm, drop the sealed tubes at the
Three Forks sample depot and get them onto the Mars Sample Return lander before the mission clock runs out.
Or switch to **Free Roam** and explore the crater and the land around it with no timer at all.

Runs in the browser on computers, Chromebooks, phones and tablets. No install, no build step.

**Play now: https://jj7774829.github.io/jezero-rover-game/** (Chrome or Edge recommended; first load downloads about 25 MB).

## How to play

**Mission Mode (10:00 on the clock)**
1. Drive to an *area of interest* (dashed circle on the map) and find the exact target rock: use a Survey Scan (**G**) or
   look at it through the matching Mastcam-Z vision mode in Rover Cam (**C**, then **1–4**).
2. Drive into the white ring and press **E** to scan it. Each scan earns Science Points (SP) and +2:00 mission time.
3. Drill rock-core samples with **F**, carry up to 5, and drop them at the Sample Depot with **F**.
4. Avoid hazards (steep slope on the north rim, hidden soft ground, Séítah sand, dust storms): they cost points and time.
5. Scan all 4 targets for **MISSION COMPLETE** (time left becomes bonus points), or the rover powers down at 0:00.

**Free Roam:** pure exploration. No timer, score or hazards. Hidden discoveries, Ingenuity, photos and an autosave.

### Controls (keyboard + mouse)
| Key | Action |
|---|---|
| W A S D / arrow keys | Drive · turn |
| Mouse drag · wheel | Orbit the camera · zoom |
| E | Scan a target (hold in Rover Cam = analyze an anomaly) |
| G | Survey Scan (360° panorama) |
| F | Arm: drill a sample · drop a tube · load the lander (hold = all) |
| R | Manual arm mode |
| C · 1–4 | Rover Cam (Mastcam-Z) · vision modes |
| N · M | Full map (click to set an AutoNav route) · minimap |
| X | Cancel AutoNav |
| I · Space/Shift | Launch Ingenuity (once found) · fly up/down |
| L | Launch Mars Sample Return at the lander |
| Q | Take a photo (Rover Cam / Photo Mode) |
| J · T · Tab · O | Codex · telemetry · mission log · mission panel |
| H / V | Hide / show the HUD |
| [ · ] | Lower / raise the speed limit (6–40 m/s, both modes) |
| Esc / P | Pause menu |

**Touch:** joystick bottom-left, SCAN / ARM buttons appear when useful, everything else is in the ≡ menu. Landscape only.
**Game controller:** left stick drives, right stick camera, A/✕ scan, X/□ arm, Y/△ Rover Cam, Start pause (remappable in Settings).

## Features
- 3D Jezero Crater from real USGS/NASA elevation data with the real orbital photo, streamed in LOD tiles
- NASA's official Perseverance 3D model (compressed, with a lighter copy for phones and distance)
- Mission Mode: 4 hidden science targets, rock-core sampling, Three Forks depot, Mars Sample Return finale
- Countdown timer with time bonuses, streak multiplier, penalties, ranks, high score and a score breakdown
- Hazards: steep slope, hidden soft ground, deep sand, dust storms with MEDA weather warnings
- Mastcam-Z vision modes (Natural, Enhanced Color, Multispectral, Range/Hazcam) and 15 hidden discoveries
- Robotic arm with drilling, dropping and loading animations, plus manual arm mode
- AutoNav with A* pathfinding on a full orbital map
- Ingenuity helicopter scout, an alien Easter egg, achievements and a 31-entry Discovery Codex with real NASA facts
- Free Roam over 405 × 405 km of real Mars terrain, with day/night, real stars (Hipparcos) and NASA's Milky Way
- Photo Mode with long exposure and a photo album
- Real Mars sounds recorded by Perseverance and Ingenuity, plus a generated soundtrack
- Graphics presets Auto / Low / Medium / High / Ultra / Performance, render scale, sharpening, anti-aliasing
- Phones and tablets: touch controls, installable as an app (PWA), offline cache; game controller support
- Saving: Mission resume, Free Roam autosave

## Roadmap
**More Free Roam features coming soon.**

## Run it locally
The data files can't load from `file://`, so use a small web server in this folder:
```
powershell -ExecutionPolicy Bypass -File serve.ps1
```
then open http://localhost:8080. (`python -m http.server 8080` also works.)

## Credits and licenses
- **Rover model:** NASA/JPL-Caltech, official Perseverance 3D model (NASA 3D Resources). Compressed with gltfpack (meshoptimizer, MIT) and Basis Universal KTX2 (Apache-2.0).
- **Terrain elevation:** USGS Astrogeology / NASA, Mars 2020 Terrain Relative Navigation CTX DTM (20 m), blended with MOLA MEGDR (NASA/GSFC, PDS Geosciences Node). Public domain.
- **Ground imagery:** NASA/JPL-Caltech/MSSS/USGS, Mars 2020 TRN CTX orthomosaic (6 m). Land around Jezero: MOLA MEGDR + Viking MDIM 2.1 color mosaic (NASA/USGS via NASA Mars Trek). Public domain.
- **Ground textures and rock scans:** [Poly Haven](https://polyhaven.com) (CC0): Terrain Red 01, Aerial Sand, Rock Boulder Cracked, Sandy Gravel 02, Moon Rock 01–07, Rock 07, Boulder 01, Namaqualand Boulder 03/04.
- **Night sky:** NASA Scientific Visualization Studio, "Deep Star Maps 2020" Milky Way (public domain). Stars: ESA Hipparcos Catalogue via NASA HEASARC.
- **Sounds:** NASA/JPL-Caltech recordings from Perseverance (Sol 16 driving, Martian wind) and Ingenuity (NASA/JPL-Caltech/LANL/CNES/CNRS/ISAE-Supaéro), science.nasa.gov.
- **Lander, sample tubes, arm and depot layout:** modeled in code from NASA/JPL-Caltech references (PIA25682, PIA23711, rover component pages).
- **Ambient occlusion:** N8AO by N8python (ISC), pmndrs postprocessing (Zlib).
- **QR code:** qrcode-generator by Kazuhiko Arase (MIT).
- **Fonts:** Inter, JetBrains Mono, Space Grotesk (SIL Open Font License, Google Fonts).
- Mission facts: NASA Mars 2020 / Perseverance, Ingenuity and Mars Sample Return public information.

NASA material is used under NASA's media guidelines; this is a student project and is not endorsed by NASA.

**Built with [Three.js](https://threejs.org) (MIT).**
