# Fedia Morge

**A free, open-source media viewer and converter for Windows — with offline, real-time subtitle translation and zero third-party dependencies. Also for macOS and Linux.**

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)
![Windows 10/11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
![macOS and Linux](https://img.shields.io/badge/macOS%20%7C%20Linux-preview-orange)
![Dependencies: none](https://img.shields.io/badge/third--party%20dependencies-none-success)

Fedia Morge views and converts images and videos, plays videos with track and speed control, plays music and
internet radio with playlists, **composes endless original music in 61 genres**, opens and creates **archives**, adds
**"Convert to ▸"** and **"Add to archive"** entries to the Explorer right-click menu, and translates subtitles **on your PC** while you watch —
no cloud services, no API keys, nothing uploaded.

The Windows app is built only from **.NET 11**, the **Windows App SDK** (WinUI 3) and **native Windows APIs**
(Windows Imaging Component, Media Foundation, the Shell and the Registry). It contains no FFmpeg, no VLC, no
ImageSharp and no ML runtime: the WebP encoder, the MKV/MP4 subtitle readers and the neural translation engine are written
from scratch in C#.

| Image viewer | Live subtitle translation |
| --- | --- |
| ![Image viewer](docs/screenshots/image-viewer.png) | ![Real-time offline subtitle translation](docs/screenshots/live-translation.png) |
| **Music generator** | **Skins** |
| ![Music generator with 61 genres](docs/screenshots/music-player.png) | ![One of the 23 built-in skins](docs/screenshots/skin.png) |

### Which system gets what

| | Windows | macOS and Linux (preview) |
| --- | --- | --- |
| Music generator, 61 genres | ✔ | ✔ (saves as WAV; MP3, M4A, WMA and FLAC with ffmpeg) |
| Open, extract and create archives | ✔ | ✔ |
| 23 animated skins, your own skins, 50 languages | ✔ | ✔ |
| Image viewer and conversion | ✔ | ✔ (HEIC, AVIF, TIFF and a few more need ffmpeg) |
| Playlists and internet radio | ✔ | ✔ with ffmpeg |
| Video player and conversion | ✔ | ✔ with ffmpeg |
| Offline subtitle translation | ✔ | ✔ with ffmpeg |
| File manager menu, tray icon, mini player, media keys, conversion queue | ✔ | – |

On macOS and Linux, music, radio and video use the free program [ffmpeg](https://ffmpeg.org), which you install yourself
(`brew install ffmpeg` or `sudo apt install ffmpeg`). Fedia Morge starts it as a separate program; it is not part of
the download. The Windows app needs nothing of the kind.

The feature list below describes the Windows app.

---

## Features

### Universal conversion
- **Images:** PNG, JPEG, WebP, BMP, GIF, TIFF, ICO, JPEG XR, TGA and QOI, plus HEIC and AVIF when Windows has those
  encoders. Every format Windows can decode is accepted as input (including WebP, HEIC and AVIF with the free
  Microsoft Store extensions).
- **Videos:** MP4 (H.264/AAC), MP4 (HEVC/AAC), WMV, animated GIF, and audio-only M4A and MP3. Input is anything Media
  Foundation can read: MP4, MKV, MOV, AVI, WMV, TS/M2TS, 3GP, and WebM with the VP9/AV1 extensions.
- **Track control:** keep **all**, **only selected**, or **no** audio tracks; same for subtitle tracks.
- **Fast when possible:** streams the target already supports are copied without re-encoding. If that fails, the
  conversion falls back to re-encoding, then to software encoding.
- **Safe output:** files are written next to the original as `name_converted.ext` (never overwriting anything),
  through a temporary file that is only moved into place after success.
- **Live progress:** percentage, elapsed time and time left, **pause/resume** for videos, and taskbar progress.

### Built-in viewer and player
- **Image viewer:** smooth animated zoom around the mouse cursor, drag to pan, touch pinch, fit to window, 100 %
  (pixel-exact), double-click to fit. EXIF orientation is honored.
- **Video player:** seeking, speed from 0.5× to 3×, volume and mute, audio-track switching, subtitle-track switching
  (embedded and side-car `.srt`/`.vtt`). Keyboard: Space, ←, →.
- **Full screen** with F11, Enter, a double-click or a mouse-wheel click (Esc leaves it). Only the picture is shown: the
  controls slide in when the mouse reaches the bottom edge, and minimize / leave full screen / close buttons appear in
  the top-right corner.
- **Drag and drop** any file onto the window.
- **Remembers your choices:** volume, mute, playback speed, translation language, last target formats, conversion
  options and window sizes and positions are kept in `%APPDATA%\FediaMorge\settings.json`.

### Music and internet radio
- **Music & radio** in the toolbar opens an AIMP-style player. It plays every format Windows can decode: MP3, FLAC,
  WAV, AAC/M4A, Ogg Vorbis, Opus, WMA, AIFF and more.
- **Playlists:** create, rename, delete and switch between saved playlists. Add files, whole folders (recursively) or
  stream addresses; drag and drop to reorder; search instantly; shuffle (every track once per round) and repeat
  all / one / off. Import and export **M3U/M3U8**, **PLS** and Fedia Morge's own readable JSON format **.fmplaylist**.
- **Internet radio:** a station list with name, stream address, genre and description (a few well-known stations
  are included to start with). Direct Icecast/Shoutcast streams and `.pls`/`.m3u` station links both work. The song
  on air ("now playing") is read from the stream's ICY metadata, with the station's genre and bit rate.
- **Now playing:** title, artist, album, year and **cover art**, read by Fedia Morge's own **ID3v2 (2.2/2.3/2.4),
  ID3v1 and FLAC** tag readers; other formats use the Windows property system.
- Volume, mute, **balance**, a seek bar, and Ctrl+← / Ctrl+→ for previous/next. **Media keys** and the Windows media
  flyout control the player too.
- **Mini player:** a compact window that stays on top of other windows, with the cover, title, transport buttons
  and volume. Open it from the player or the tray menu; its full-player button (or closing it) brings the main
  window back.
- **Minimize to the notification area** (Settings): the window hides next to the clock while the music keeps
  playing, and the tray icon's menu offers Play/Pause, Previous, Next, Open and Exit.
- Playlists live in `%APPDATA%\FediaMorge\Playlists`, stations in `%APPDATA%\FediaMorge\radio-stations.json`.

### Music generator
- The **Generator** tab of the music player composes, plays and mixes **original music on the spot** in
  **61 genres**: techno, house, trance, psytrance, hardstyle, eurodance, drum & bass, jungle, dubstep, UK garage,
  synthwave, electro, chiptune, future bass, ambient, lo-fi hip-hop, chillout, vaporwave, meditation, piano
  nocturne, trap, drill, phonk, boom bap, reggaeton, rock, metal, punk, grunge, surf rock, blues, jazz, big band,
  reggae, funk, disco, soul, gospel, ska, classical, baroque, ragtime, folk, Celtic, medieval, country, bluegrass,
  polka, bossa nova, salsa, tango, flamenco, Middle Eastern, Indian, East Asian, Balkan, afrobeat, steel band,
  heroic, dark thriller and march. Many have several styles: metal can be thrash, traditional or doom, blues a
  shuffle, a slow twelve-eight or a boogie.
- No samples and no internet: every note is **synthesized in real time** (subtractive, FM, plucked-string, piano and
  organ voices, a guitar amplifier, a synthesized drum kit with hand percussion) and **composed** from a vocabulary
  written for that genre: hooks, solo licks, guitar riffs, bass lines, drum beats and fills, chord progressions in
  ten modes and song forms with build-ups, drops, key changes and solos. The mix adds reverb, ping-pong delay,
  sidechain pumping, filter sweeps, wobble bass, tape wow and a bitcrusher where the genre calls for them.
  [How the generator works](docs/MUSIC-GENERATOR.md) explains all of it, and how to add a genre.
- Every song gets a generated title and **cover art**. **Next** writes a new song in the same genre, **Previous**
  goes back through the songs already heard, **Surprise me** picks a genre at random, and seeking works anywhere.
  Every song has a proper ending in the manner of its genre: a chord that rings out, two hits together, or an echo.
- **Mix:** tick several genres (or **Select all**) and press **Play mix**: each new song is composed in one of
  them at random. The selection is remembered.
- **Save song** renders it to **MP3, M4A (AAC), WMA, FLAC or WAV**. A song is fully defined by its genre and seed,
  so the same seed always gives the same song.

### Skins
- Like Winamp and AIMP skins, a Fedia Morge skin changes the **whole look**: background (gradients, glows, a picture,
  a line grid, animated particles), colors, shapes, fonts and the **layout**. The navigation can be at the top, on
  the left or at the bottom, the cover on either side, and the player buttons under the cover or along the bottom.
- **23 animated built-in skins** that cannot be deleted, from calm to loud:
  - **Classic:** Windows Mica and your accent color, with a few soft drifting lights.
  - **Neon Grid**, **Night City** (cyberpunk), **Digital Rain** and **Retrowave Sunset** for electronic nights.
  - **Gothic Cathedral** (candle embers and bats), **Pumpkin Night** (Halloween), **Inferno** and **Thunderstorm**
    for dark moods.
  - **Cosmos**, **Aurora**, **Deep Ocean**, **Firefly Night**, **Forest**, **Autumn Leaves** and **Sakura** for nature.
  - **Royal Velvet**, **Brass & Steam** (steampunk) and **Coffee House** for warm, rich looks.
  - **Winter Frost**, **Candy Pop**, **Desert Dunes** and **Zen Garden** as light themes.
- Particles come in eleven shapes (stars, hearts, snowflakes, flapping bats, bubbles, soft glows, gems…) and nine
  motions (rising, falling, twinkling, shooting, wandering, rain, floating, wind, embers), all animated by the
  Windows compositor so they cost the UI nothing.
- **Make your own** with a single `skin.json`, no code: **Settings → Skins → Create my own** copies the current skin
  to `%APPDATA%\FediaMorge\Skins` and every save shows up immediately. Share skins as `.fmskin` (zip) files and
  install them with **Install skin…**. See the [skin guide](docs/SKINS.md).

### Archives
- **Open** 7Z, ZIP, TAR, TAR.GZ/TGZ, TAR.BR and GZ files like folders: walk through them with the path bar, see each file's
  size, packed size and date, and open a picture, video or song inside directly in Fedia Morge (**Back to archive**
  returns to the folder you were in). Other files open in their usual program.
- **Extract** everything next to the archive, everything into a folder you choose, or only the selected files and
  folders, with progress and **Cancel**. Entries that would escape the target folder ("zip slip") are refused.
  Existing files are never replaced silently: you choose to keep both, replace or skip them, and *keep both* is preselected.
- **Compress** (toolbar) packs files and folders into 7Z, ZIP, TAR, TAR.GZ or TAR.BR with a chosen level, from
  **Store** to **Ultra**. Drop files on the list or add them with the buttons; the archive appears only once it is
  complete, so a cancelled run leaves nothing behind.
- **7Z with Fedia Morge's own LZMA2 compressor**, written from the format specification: solid blocks with files of
  the same type side by side, a 64 MB dictionary and price-optimised parsing at **Ultra**, and the x86 BCJ filter for
  programs and libraries. The result is within a few percent of 7-Zip's own `-mx9` and opens in 7-Zip and Windows'
  built-in `tar`. Archives made by 7-Zip open too, including LZMA, LZMA2, BCJ/BCJ2, Deflate and uncompressed blocks
  (encrypted 7z archives are not supported yet).
- In Explorer, archives get **Open in Fedia Morge** and **Extract here**, and every file and folder gets
  **Add to archive**; selecting many items gathers them in one Compress window.

### Offline subtitle translation
- Pick **"Translate subtitles to"** in the player. Fedia Morge reads the subtitles (side-car SRT/VTT/ASS, or text tracks
  embedded in MKV or MP4), translates them on your PC, and shows them in sync with playback.
- **Real time:** the cues around the playback position are translated first; seeking moves the priority. Timestamps
  are never changed.
- **Natural results:** sentences wrapped over two lines are translated as one sentence and re-wrapped; dialogue cues
  (`- Hi!` / `- Hello.`) are translated per speaker; italics are kept.
- **Save** the translation as `.srt`, or have the converter write translated subtitles next to the converted video.
- Uses the open **OPUS-MT** models (University of Helsinki), which cover hundreds of language pairs. Pairs without a
  direct model are translated **through English** automatically. All interface languages work in both directions, except
  *from* Persian and *to* Burmese, for which there is no model of usable quality yet.

### Explorer integration
- One toggle in Settings adds **Convert to ▸** to the right-click menu of every supported image, video and audio file
  (audio files get the audio formats). You choose which image, video and audio formats appear.
- **Open in Fedia Morge** is added for images, videos, audio files and playlists. Songs opened while Fedia Morge is
  running join the playlist of the open window instead of starting another player.
- Conversions run **in the background** in a compact progress window: every file gets a card with its percentage,
  elapsed time and an estimate of the time left, plus **Pause/Resume**, **Cancel**, **Open** and **Show in folder**.
  Progress also appears on the taskbar button. When everything succeeds the window closes itself and a notification
  can open the new file.
- Selecting many files works: one background process queues every job into the same window and runs several at once.
- Archives get **Open in Fedia Morge** and **Extract here**; every file and folder gets **Add to archive**. Both can be
  switched off separately in Settings.
- Everything is written under `HKEY_CURRENT_USER`, so no administrator rights are needed, and removal is clean.

### 50 languages
The UI is available in English (the default) and 49 other widely spoken languages, including right-to-left layout
for Arabic, Hebrew, Persian and Urdu. You can switch instantly in Settings without restarting.

The translations are complete but machine-made, and most have not been reviewed by native speakers. Corrections are very
welcome: see [Translating the UI](CONTRIBUTING.md#translating-the-ui).

---

## Requirements

- Windows 10 version 2004 (build 19041) or later, or Windows 11, on x64. ARM64 builds are produced the same way but
  have not been tested yet.
- Optional free Microsoft Store extensions for more formats: *WebP Image Extensions*, *HEIF Image Extensions*,
  *HEVC Video Extensions*, *VP9 Video Extensions*, *AV1 Video Extension*.
- **macOS and Linux (preview):** macOS 14 or later (Apple silicon or Intel), or a desktop Linux with glibc on x64 or ARM64
  with X11 or XWayland, ALSA (`libasound2`), fontconfig and ICU, which desktop distributions normally have. Music, radio and
  video need `ffmpeg` with `ffprobe` (tested with versions 8 and 9). These builds
  are new and have had little testing on real computers: please report what does not work.
- About 300–950 MB of disk space per translation model (downloaded on demand).

The published app is **one self-contained file**, `FediaMorge.exe` (about 47 MB): the .NET runtime, the Windows App
SDK runtime, all 50 UI languages and the assets are bundled and compressed inside it, so nothing has to be installed.
On the first start it unpacks its native parts once to `%TEMP%\.net\FediaMorge` (a few seconds); later starts take
about a second.

## Installation

1. Download `FediaMorge.exe` from the [Releases](../../releases) page (or the latest build artifact).
2. Put it anywhere (for example `%LOCALAPPDATA%\Programs\FediaMorge`) and run it.
3. Optional: open **Settings → Explorer context menu** and turn on **"Convert to"**.

**macOS:** unpack `FediaMorge-osx-arm64.zip` (Apple silicon) or `FediaMorge-osx-x64.zip` (Intel) and move `FediaMorge.app` to
*Applications*. The app is not notarized by Apple, so macOS blocks the first start: open **System Settings → Privacy &
Security** and choose **Open Anyway**.

**Linux:** unpack `FediaMorge-linux-x64.tar.gz` or `FediaMorge-linux-arm64.tar.gz` and run `./FediaMorge`.

On both, install ffmpeg for music, radio and video: `brew install ffmpeg`, `sudo apt install ffmpeg`, or the command of
your distribution. Fedia Morge finds it by itself.

To uninstall on Windows, turn the context menu off (or run `FediaMorge.exe --unregister-shell`) and delete the file.

## Building from source

Prerequisites: the [.NET 11 SDK](https://dotnet.microsoft.com/download) on Windows. An IDE is optional (any Visual
Studio version that supports .NET 11, with the *WinUI application development* workload); the command line is enough.

```powershell
git clone https://github.com/Sanvirtus/FediaMorge.git
cd FediaMorge
dotnet build FediaMorge.slnx
dotnet run --project src/FediaMorge.App -p:Platform=x64
```

Create the distributable single file with the build script in the repository root (it runs the self-tests first):

```powershell
.\build.cmd                                # or .\build.ps1  ->  publish\FediaMorge.exe (x64)
.\build.ps1 -Architecture all -SkipTests   # also publish\arm64\FediaMorge.exe
```

The script runs `dotnet publish src/FediaMorge.App -c Release`, which trims unused framework code
(`TrimMode=partial`: Fedia Morge's own assemblies stay complete), compiles the code ahead of time (ReadyToRun, so
windows open about twice as fast) and bundles and compresses everything into the executable: **one ~47 MB file**
instead of a 170 MB folder with hundreds of files. The `bin` folders that `dotnet build` or an IDE produce keep the
normal multi-file layout for fast debugging; they are not meant to be shipped.

### macOS and Linux

The Windows app uses WinUI 3, Media Foundation and WIC, so it is built and run on Windows. macOS and Linux have their own
app, `FediaMorge.Desktop`, with the same libraries behind an [Avalonia](https://avaloniaui.net) window:

```bash
dotnet run --project src/FediaMorge.Desktop   # start it
bash build.sh                                 # tests, then publish/<system>/ with the .app or the executable
```

### Tests

Run the dependency-free test suite (images, codecs, subtitles, MKV extraction, video conversion, localization):

```powershell
dotnet run -c Release --project tests/FediaMorge.SelfTest
# Include the translation tests by pointing at a downloaded model folder:
$env:FEDIAMORGE_TEST_MODEL = "$env:LOCALAPPDATA\FediaMorge\Models\opus-mt-en-de"
```

---

## Using offline translation

1. Open **Settings → Offline translation**, choose a language pair (for example *English → Deutsch*), and click
   **Download**. The official OPUS-MT files (`config.json`, `vocab.json`, `source.spm`, `target.spm`,
   `pytorch_model.bin`) are downloaded once from Hugging Face into `%LOCALAPPDATA%\FediaMorge\Models`.
2. Open a video that has subtitles, then choose **Translate subtitles to**.
3. After the download, everything runs locally. You can also copy model folders (`opus-mt-<src>-<tgt>`) onto offline
   machines by hand.

To prepare a computer for working offline, **Download all languages** fetches the models between English and every
supported language in both directions; with those, any pair works through English. The button shows the number of
models and the estimated size first (0.3–0.95 GB each), and the download can be cancelled at any time.

A sentence takes roughly 100–200 ms on a modern CPU, so subtitles are translated well ahead of playback.

## Command line

| Command | Effect |
| --- | --- |
| `FediaMorge.exe` | Start the app. |
| `FediaMorge.exe <file>` | Open an image or video, or play an audio or playlist file. |
| `FediaMorge.exe --convert <file> --to <format>` | Convert in the background next to the original (used by the context menu). Formats: `png jpg webp bmp gif tiff ico heic avif jxr tga qoi` for images; `mp4 hevc wmv gif m4a mp3` for videos. |
| `FediaMorge.exe --extract <archive>` | Open the archive and unpack it into a new folder next to it. |
| `FediaMorge.exe --archive <file or folder>` | Open the Compress window with this item; further launches add to the same window. |
| `FediaMorge.exe --register-shell` | Install the Explorer menu (for installers). |
| `FediaMorge.exe --unregister-shell` | Remove the Explorer menu (for uninstallers). |

Errors are always logged to `%LOCALAPPDATA%\FediaMorge\Logs\FediaMorge.log` (**Settings → About → Open log folder**).
The log stays on your PC and is never sent anywhere; it can contain file names, so look through it before attaching it to
a bug report. Set `FEDIAMORGE_DIAGNOSTICS=1` to add a detailed trace of background conversions to the same file.

---

## How it works

| Feature | Implementation |
| --- | --- |
| Image decoding/encoding | Windows Imaging Component through `Windows.Graphics.Imaging` |
| WebP output | Own **lossless VP8L encoder** (subtract-green + predictor transforms, LZ77, package-merge Huffman codes), verified bit-exact against Windows' WebP decoder |
| ICO, QOI, TGA | Own encoders/decoders |
| Video conversion | Media Foundation **Source Reader → Sink Writer** through hand-written COM interop (needed for per-track selection) |
| Animated GIF from video | Media Foundation frame decoding + WIC multi-frame GIF encoder |
| Playback | Windows `MediaPlayer` / WinUI `MediaPlayerElement` |
| Audio tags | Own **ID3v2/ID3v1** and **FLAC** (Vorbis comment + PICTURE) readers; Windows property system as fallback |
| Playlists | Own M3U/M3U8, PLS and `.fmplaylist` (JSON) readers and writers |
| Archives | .NET's `System.IO.Compression` (ZIP, GZip, Brotli) and `System.Formats.Tar` (PAX), with own path checks, folder browsing and atomic writes |
| 7z | Own LZMA/LZMA2 range coder and decoder, binary-tree match finder, optimal parser, BCJ/BCJ2 filters and 7z header reader/writer, all from the published specifications |
| Internet radio | Windows `MediaPlayer` for the audio, own **ICY metadata** reader for "now playing", own `.pls`/`.m3u` link resolver |
| Music generator | Own **synthesizer** (band-limited oscillators, state-variable filters, FM, Karplus-Strong strings, drum synthesis), **composer** (roman-numeral progressions, song forms, melody, bass and drum writers) and **mixer** (reverb, delay, sidechain, master bus), streamed as PCM through a `MediaStreamSource`; own WAV and PNG writers |
| Skins | WinUI resource overrides (accent, surfaces, corner radii, fonts), composition-animated particle layers, layouts rearranged per skin, `FileSystemWatcher` for live editing |
| Tray icon | `Shell_NotifyIcon` with a native popup menu, messages caught by subclassing the main window |
| Embedded subtitles | Own **Matroska/EBML** and **MP4 (tx3g/WebVTT)** readers |
| Subtitle files | Own SRT, WebVTT and ASS/SSA parsers and SRT/VTT writers |
| Translation | Own **MarianMT transformer** in C# (SIMD via `System.Numerics.Vector<T>`), **SentencePiece** unigram tokenizer, **PyTorch checkpoint (pickle) and safetensors loaders**, greedy decoding with a key/value cache |
| Context menu | `HKCU\Software\Classes\SystemFileAssociations\<ext>\shell` cascading verbs; `*` and `Directory` verbs for "Add to archive" |
| Background jobs | Windows App SDK `AppInstance` redirection (one host process, many launches) |
| Progress | Own queue window, `ITaskbarList3` taskbar progress and `AppNotificationManager` completion toasts |
| Localization | `.resx` resources with satellite assemblies and automatic English fallback |

On macOS and Linux, `FediaMorge.Desktop` replaces the Windows parts:

| Feature | Implementation |
| --- | --- |
| Images | Skia, which Avalonia draws with, plus the own ICO, QOI and TGA codecs; other formats through ffmpeg |
| Music, radio, video | The installed `ffmpeg` decodes to PCM and BGRA through pipes; the sound card is the clock for the pictures |
| Sound output | ALSA and AudioToolbox called directly |
| Conversion | The installed `ffmpeg` and `ffprobe`; subtitles and translation are the same code as on Windows |

### Project layout

```text
FediaMorge.slnx
├── src/
│   ├── FediaMorge.Library.props    # shared settings of the feature libraries (no NuGet packages)
│   ├── FediaMorge.WindowsLibrary.props  # the same for Shell, which calls Windows
│   ├── FediaMorge.MultiLibrary.props    # the same for Imaging and Media: a shared part and a Windows part
│   ├── FediaMorge.Common/          # settings, localization (Strings.resx + 49 translations), format catalog
│   ├── FediaMorge.Compression/     # LZMA/LZMA2 coders, BCJ/BCJ2 filters, CRC-32
│   ├── FediaMorge.Archives/        # ZIP, 7z, TAR, GZIP, Brotli                  → Compression
│   ├── FediaMorge.Imaging/         # WIC wrapper, WebP/QOI/TGA/ICO/GIF coders
│   ├── FediaMorge.Subtitles/       # SRT/VTT/ASS, MKV (EBML) and MP4 subtitle readers
│   ├── FediaMorge.Translation/     # tokenizer, checkpoint loaders, transformer  → Subtitles
│   ├── FediaMorge.Media/           # Media Foundation transcoder and inspector   → Imaging, Music, Subtitles, Translation
│   ├── FediaMorge.Music/           # generator (76 styles), playlists, radio, tags
│   ├── FediaMorge.Skins/           # skin.json, validation, .fmskin packages, built-in skins
│   ├── FediaMorge.Audio/           # sound output: winmm, AudioToolbox, ALSA
│   ├── FediaMorge.FFmpeg/          # plays and converts with the installed ffmpeg  → Audio, Media, Music
│   ├── FediaMorge.Presentation/    # view models that both apps share             → Archives, Media, Music
│   ├── FediaMorge.Shell/           # Explorer context menu                        → Archives
│   ├── FediaMorge.App/             # WinUI 3 app (MVVM)
│   │   ├── Views/  ViewModels/     # one subfolder per feature: Main, Music, VideoPlayer, ImageViewer,
│   │   │                           # Archives, Conversion, Settings, Skins
│   │   ├── Helpers/                # shared helpers, plus Chrome/, Skins/, Music/, ... per feature
│   │   ├── Services/  Interfaces/  Models/  Enums/
│   │   └── Program.cs              # interactive vs. headless launch modes
│   └── FediaMorge.Desktop/         # the app for macOS and Linux (Avalonia, MVVM)
├── tests/FediaMorge.SelfTest/      # dependency-free test runner: Tests/<feature>/, WindowsOnly/
├── build.cmd, build.ps1            # one-step build of publish\FediaMorge.exe
├── build.sh, packaging/            # the same for macOS and Linux
└── docs/                           # SKINS.md (skin guide), MUSIC-GENERATOR.md (how songs are made), screenshots/
```

Every library depends only on `FediaMorge.Common` and the libraries after its arrow, so the dependencies never form a
cycle, and each one keeps the usual `Enums/ Models/ Interfaces/ Services/ Helpers/` folders. They all end up inside
the single published `FediaMorge.exe`.

The code follows strict conventions: one type per file, small files and methods, descriptive names, named
constants, and interfaces for every service. See [CONTRIBUTING.md](CONTRIBUTING.md).

---

## Known limitations

- **Output containers** are limited to what Windows can write natively: MP4, WMV, MP3/M4A and GIF. Writing MKV or WebM
  is not built into Windows.
- **Subtitles in converted videos** are saved as side-car `.srt` files next to the output, because Media Foundation's
  MP4 and WMV writers cannot store text subtitle tracks.
- **Image-based subtitles** (Blu-ray PGS, DVD VobSub) cannot be translated; only text subtitles can.
- **WebP output** is lossless, unless a WIC WebP encoder is installed, in which case it is used for lossy output.
- **Multi-frame images** (animated GIF/WebP, multi-page TIFF) are converted using their first frame. Video → GIF is
  limited to the first 60 seconds at 10 fps and 480 px width.
- **Archive formats:** RAR is not supported yet; it can never be *created* (the format is proprietary), and reading it
  needs an own decoder. 7z archives that are encrypted or use PPMd/BZip2 cannot be opened yet, and 7z compression runs
  on one CPU core (about 1–2 MB/s at Ultra).
- **Windows 11's compact context menu:** the classic verbs appear under *Show more options*. A top-level entry
  requires an MSIX-packaged shell extension.
- **Translation quality** is that of the OPUS-MT models with greedy decoding: good for following a film, not
  publication quality.

## License

Fedia Morge is created by **[Sanvirtus](https://github.com/Sanvirtus)** and released under the
[MIT License](LICENSE): you may use, study, change and share the code, also commercially and in closed-source programs,
as long as the copyright line and the license text stay with it. It comes without any warranty.

The published Windows app also contains Microsoft components, which keep their own licenses:

- The **.NET runtime** is © .NET Foundation and Contributors and licensed under the MIT License.
- The **Windows App SDK** is © Microsoft and distributed under the Microsoft Software License Terms, the **WebView2**
  part of it under a BSD-style license, and the .NET projection of the **Windows SDK** under the
  [Windows SDK license terms](https://aka.ms/WinSDKLicenseURL). By using or redistributing the published app you accept
  these terms for the Microsoft components in it.

The app for macOS and Linux contains the .NET runtime, **Avalonia** (MIT), **SkiaSharp** and **HarfBuzzSharp** (MIT) instead.

The license texts are inside the app (**Settings → About → Third-party licenses**); [NOTICE](NOTICE) has the overview.

The **OPUS-MT** translation models are © Language Technology Research Group at the University of Helsinki and licensed
under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). They are not bundled; they are downloaded at the
user's request. See [Helsinki-NLP/Opus-MT](https://github.com/Helsinki-NLP/Opus-MT).
