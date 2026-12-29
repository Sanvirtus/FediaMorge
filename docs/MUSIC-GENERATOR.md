# How the music generator works

This document explains how Fedia Morge writes music: what happens between pressing **Play** and hearing a song, which
file is responsible for what, and how to add or fix a genre. It is written so that someone who has never seen the code,
or never studied music, can follow it from top to bottom. If you only want to change a genre, jump to
[Recipes](#recipes).

The document is checked against the program: the self-test `MusicStyleTests` fails when the
[genre table](#genres) and `GenreCatalog.cs` disagree. When you change how something works, change its section here in
the same commit.

- [The idea in one minute](#the-idea-in-one-minute)
- [Words you need](#words-you-need)
- [What happens when you press Play](#what-happens-when-you-press-play)
- [Writing the notes](#writing-the-notes)
- [Making the sound](#making-the-sound)
- [Notation](#notation)
- [A style, read line by line](#a-style-read-line-by-line)
- [Recipes](#recipes)
- [Rules that must not break](#rules-that-must-not-break)
- [How we know a genre sounds right](#how-we-know-a-genre-sounds-right)
- [Genres](#genres)

## The idea in one minute

There are no recordings, no samples, no neural network and no internet. A song is made in three layers:

1. **A style** is a page of written musical material for one genre: tempos, chord progressions, song forms, drum beats,
   bass lines, short melodic phrases, guitar riffs, instruments, and how much echo to add. People wrote it, and it is
   plain data.
2. **The composer** picks from that page and develops what it picked into a whole song, the way a songwriter would. It
   repeats the hook, answers it, brings the chorus back and ends the song properly.
3. **The renderer** plays the notes on instruments that are pure arithmetic (oscillators, vibrating-string models,
   filters) and mixes them.

All choices come from one number, the **seed**. The same genre and the same seed always give exactly the same song,
which is why a song can be saved, replayed, or rewound without storing any audio.

The most important design decision: **the generator does not invent notes at random.** Random notes in the right scale
sound like a machine, and they sound the same in every genre. What makes tango tango is a small vocabulary of rhythms
and phrases, so that vocabulary is written down for each genre, and chance only decides which parts are used and how
they are combined.

## Words you need

| Word | Meaning here |
| --- | --- |
| **Seed** | The number all of a song's choices are derived from |
| **Genre** | What the user picks: Techno, Jazz... An entry in `GenreCatalog.cs` |
| **Style** | One way to play a genre, a `MusicStyle`. A genre can have several (Metal has thrash, traditional and doom); the seed picks one |
| **Tick** | The unit of musical time: 12 ticks are a quarter note, so a 4/4 bar is 48 ticks and a 3/4 or 6/8 bar is 36. Twelve divides by 2, 3 and 4, so sixteenths and triplets both land on whole ticks |
| **Bar** | The repeating group of beats you count: one-two-three-four |
| **Section** | A stretch of the song: intro, verse, chorus, drop, solo... |
| **Slot** | A letter, `A`, `B` or `C`, on each section. Sections with the same letter share chords and melody, so a chorus is recognizably the same chorus every time |
| **Layer** | A track that may or may not play in a section: drums, bass, chords, pad, lead, arpeggio, texture |
| **Energy** | 0 to 1 for each section. It chooses fuller drum beats, louder playing and brighter filters |
| **Hook** | A short written phrase, normally two bars, that melodies are built from |
| **Lick** | A written phrase a soloist would play |
| **Riff** | A written figure played by the guitar and the bass together |
| **Groove** | A drum beat |
| **Comping** | The rhythm in which chords are played under the melody |
| **Voicing** | The actual notes chosen for a chord |
| **Send** | How much of a track goes to the shared reverb or echo |

## What happens when you press Play

```
 genre + seed
      │
      ▼
 MusicGeneratorService.StyleFor      which style of the genre
      │
      ▼
 SongComposer (constructor)          key, tempo, progressions, form, instruments
      │
      │   SongRenderer asks for bars one at a time, just before they are due
      ▼
 SongComposer.GenerateBar ──► DrumGenerator ─ BassGenerator ─ ChordGenerator ─ MelodyGenerator ─ SongEnding
      │                                             └──── RiffPlayer ────┘         │
      │                                                                 ThemeWriter │ Improviser
      ▼
 ScheduledNote list                  exact sample times, with swing and human timing already applied
      │
      ▼
 SongRenderer                        32 samples at a time
      ├─ MixerTrack × 7              voices ► amplifier ► filters ► volume and pan
      ├─ Reverb, PingPongDelay       shared effects
      └─ MasterBus                   compressor, limiter, vinyl or 8-bit colour
      │
      ▼
 PCM: played through a MediaStreamSource (Windows app) or FediaMorge.Audio (macOS and Linux),
     or written to WAV, MP3, M4A, WMA or FLAC (on macOS and Linux all but WAV need ffmpeg)
```

Nothing is calculated ahead of time. A song starts at once, and jumping to the middle simply composes the bars up to
that point without playing them.

| Folder in `src/FediaMorge.Music` | What it does |
| --- | --- |
| `Helpers/Generation/GenreCatalog.cs` | The list of genres and their styles |
| `Helpers/Generation/Styles/` | The written material: one static `MusicStyle` for each style |
| `Helpers/Generation/Theory/` | Scales, chord names, voicings |
| `Helpers/Generation/Composition/` | Everything that writes notes |
| `Helpers/Generation/Instruments/` | Settings of every instrument and drum kit |
| `Helpers/Generation/Synthesis/` | The sound sources and filters |
| `Helpers/Generation/Mixing/` | Tracks, amplifier, reverb, echo, automation, master |
| `Models/Generation/` | Plain data types: `MusicStyle`, `MelodySettings`, `Hook`, the instrument patches... |
| `Services/MusicGeneratorService.cs` | The entry point the app uses |

## Writing the notes

### The plan of the song: `SongComposer`

The constructor makes the big decisions once, always in the same order: tempo within the style's range, key, a chord
progression for each slot (all in one mode), a song form, and one instrument for each track from the style's candidates.
Where a style lists several instruments, any combination must make sense, because any combination can come up.

### Chords: `Progression`, `Voicing`, `ChordGenerator`

Progressions are written as Roman numerals, so they work in any key. `Voicing` then chooses the inversion that moves
least from the previous chord, which is what a pianist's hand does. `ChordGenerator` plays the voicing in one of the
style's comping rhythms, holds pads, and runs arpeggios.

### Bass: `BassGenerator`

Plays written patterns whose letters mean *root*, *fifth*, *octave* and so on, so one pattern fits every chord. Jazz
uses a walking line instead, and ambient holds a drone. `BassLow` sets the register.

### Riffs: `RiffPlayer`

Rock, metal and blues are not chords with a bass under them: guitar and bass play one figure together. When a style has
`Riffs`, they replace both tracks in verses and solos, and choruses open up into normal chords (unless `RiffInChorus`).
Every fourth bar the end of a second riff answers, so that the loop doesn't sound like a loop.

### Melody: `ThemeWriter`

This is the part that decides whether a song seems written by a person.

1. Take one of the genre's hooks. Often it is crossed with another of similar density: the rhythm of the first with
   the notes of the second. This gives many different tunes that all speak with the genre's accent.
2. Lay it out as a sentence. The usual form is *statement, restatement, contrast, cadence*: say it, say it again with
   another ending, say something else, come home. With `CallAndResponse` the second phrase is left empty and the band
   answers. A twelve-bar blues has its own form.
3. `PhraseFitter` moves long and accented notes onto the chord playing at that moment, and passing notes onto the
   scale. Notes with a written `b` or `#` stay as they are: a blue note is wrong on purpose.
4. `PhrasePerformer` plays it: accents, uneven loudness, grace notes, and scoops into long notes. The finished phrase
   swells toward its highest note and relaxes after it, as a singer does.

The theme is composed once per slot and reused whenever that slot returns. In the last big chorus it may jump up an
octave.

### Solos: `Improviser`

Sections marked `Solo` are improvised from the style's licks. Each lick starts near where the last one ended, a lick
is sometimes repeated a step away, and the line climbs to a high point three quarters of the way through.

### Drums: `DrumGenerator`

Plays the fullest groove the section's energy allows. At the end of a section it plays one of the written fills. At the
end of a four-bar phrase it sometimes plays only the last beat of one. Crashes, risers and the silence before a drop
come from the section's flags.

### Endings: `SongEnding`

`Ring` lets the last chord die away, `Stinger` cuts the whole band off with two hits, and `Echo` leaves one stab to the
delay. `Ring` is the default.

### Timing: `SongComposer.Emit`

Every note passes through here and gets its exact time. **Swing** delays every second note of a pair.
`SwingPairTicks` says whether eighths (12) or sixteenths (6) swing. **Humanize** adds a few milliseconds of
unevenness, and it is zero for machine music. **SnareDelay** drags the backbeat, which is most of what makes a hip-hop
beat feel lazy.

## Making the sound

### Sound sources

| Voice | How it works | Used for |
| --- | --- | --- |
| `SubtractiveVoice` | Bright oscillators, then a filter that takes away | Synths, pads, strings, brass, voices, accordion, most basses |
| `PluckVoice` | A burst of noise travelling round a loop one string-length long (Karplus-Strong) | Guitars, harp, harpsichord, sitar, wooden double bass |
| `FrequencyModulationVoice` | One sine wave bending another | Electric piano, bells, marimba, steel pan |
| `PianoVoice` | Up to 32 sine waves worked out by `PianoSpectrum`: slightly stretched partials, two strings a little out of tune, a hammer knock | Pianos |
| `OrganVoice` | A sum of sine drawbars with a rotating speaker | Organs, harmonium |
| `DrumVoice` | A small recipe for each drum. Kits marked `Acoustic` use `DrumMembrane` (a skin with uneven modes) and `CymbalPlate` (forty crowded metal modes); the others are drum machines | All drums and risers |

A few details do most of the work of making these sound real:

- **Formants** (`FormantBank`) are resonances that stay at one frequency whatever note is played. This is how the ear
  tells a violin from a voice.
- **Scoop** starts a note slightly flat, the way lips and voices do.
- **Vibrato that arrives late**, after the note has settled.
- **Drift** (`PlayerDrift`): each player of a section wanders in pitch and loudness by themselves. Without it a string
  section is a synthesizer.
- **Acoustic drums for acoustic music.** A kick that sweeps down in pitch, or a ride with one clear tone, says "machine"
  at once: with those, jazz and country are taken for dance music, whatever the notes.
- **A round bass.** A real bass in a mix has almost nothing above 1 kHz. This was the biggest single improvement of the
  whole generator: replacing the bright plucked-string basses with filtered triangle and saw ones made rock, metal, funk,
  soul and jazz recognizable at once. If a genre sounds wrong, listen to its bass first.
- **One amplifier for the whole guitar** (`Amplifier`). Distorting the sum of the strings, not each string, makes the
  notes of a chord interact, and that growl is the sound of a power chord. `DoubleTracked` adds a second, slightly late
  guitar on the other side.

### Mixing

Each track is a `MixerTrack` with a fixed set of voices, so no memory is allocated while playing. `SongRenderer` then
applies:

- **Sidechain**: the kick pushes everything else down for a moment, the "pumping" of dance music;
- **Automation**: filters opening through an intro or a build-up, the acid line's moving cutoff, dubstep wobble, tape
  wobble, echo throws;
- **Reverb and echo**, shared by all tracks through their sends;
- **`MasterBus`**: evens out the loudness, keeps peaks below full scale, and adds vinyl crackle or 8-bit grain where a
  style asks for it.

## Notation

All musical material is short strings. A string that doesn't parse makes a self-test fail and name it.

### Phrases: hooks, licks and riffs (`HookParser`)

```
5 - 1' ~b3' - 1' b7 5 | 1 - - - . . . .
```

Bars are separated by `|` and steps by spaces. The number of steps sets the grid: 8 are eighths, 12 are triplets and 16
are sixteenths.

| Token | Meaning |
| --- | --- |
| `1` to `9` | A note of the scale; `1` is the key note |
| `-` | Keep holding the previous note |
| `.` | Silence |
| `'` / `,` after a note | An octave higher / lower |
| `b` / `#` before a note | A semitone lower / higher, and never corrected to fit the chord |
| `~` before a note | Slide into it |
| `!` after a note | Accent |
| `*` after a note | Power chord (riffs only) |

**Hooks and licks count in the mode of the song**: in a minor key `3` already is the minor third. **Riffs count in the
major scale from the root of the current chord**: there a minor third is always `b3`. All hooks of a style have the same
number of bars.

### Drums (`Groove`, `DrumPattern`)

```
K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.
```

One row for each drum, with rows separated by `|`. `X` is an accent, `x` a hit, `o` a ghost note, `?` a ghost note on
some bars only and `.` a rest. ` / ` starts the next bar of a longer beat. Rows may have different lengths, each setting
its own grid.

`K` kick · `S` snare · `C` clap · `R` rim · `H` closed hat · `O` open hat · `Y` ride · `Z` shaker · `T` tambourine ·
`L` `M` `U` low, middle, high tom · `P` timpani · `A` taiko · `G` conga · `N` low conga · `B` bongo · `W` cowbell ·
`V` clave · `D` darbuka · `F` finger snap

`FillPatterns` use the same notation. Write a full bar: only the end of it, a beat or a half bar, is played.

### Bass (`BassPatterns`)

`R` root · `2` `3` `4` `5` `6` `7` that step above it · `L` the fifth below · `O` octave · `U` octave reached by a slide
(808) · `A` a semitone below the next chord's root · `-` hold · `.` rest. Separate bars with `/`; an empty bar repeats
the one before.

### Chords (`CompingPatterns`)

`X` full chord · `x` soft chord · `1` to `9` one note of the chord from the bottom · `B` the root an octave down ·
`R` `5` `O` root, fifth, octave · `-` hold · `.` rest. Bars as for the bass.

### Progressions (`ProgressionTemplate`)

`"i7 | IV7 | bVImaj7 V7 | %"`: bars separated by `|`, two chords in a bar separated by a space, `%` for "same again".
Upper case is major and lower case minor, always counted from the major scale, so the usual minor-key chords are `bIII`,
`bVI` and `bVII`. Suffixes: `7 maj7 9 maj9 6 add9 sus2 sus4 7sus4 ° °7 ø7 + 5`.

### Wobble bass (`WobblePatterns`)

One digit for each beat: how many times the filter opens during it (1, 2, 3, 4 or 6; 0 holds it half open).

## A style, read line by line

```csharp
public static readonly MusicStyle Ska = new()
{
    TempoMinimum = 140, TempoMaximum = 168, Swing = 0.15f,          // fast, with a slight bounce
    Progressions = [new ProgressionTemplate(MusicalMode.Ionian, "I | vi | IV | V")],
    Forms = [[Section(Verse, 8, 0.7f, Drums | Bass | Chords | Lead) with { Fill = true }, ...]],
    Chords = [SkankGuitar], CompingPatterns = ["..X...X...X...X."], // chords only between the beats
    Bass = [PickedBass, UprightBass], BassMode = BassLineMode.Walking,
    Lead = [Trumpet, Trombone, Saxophone],
    Melody = new MelodySettings
    {
        Hooks = ["5 . 5 . 1' - . 7 | 6 . 6 . 5 - . .", ...],        // short, bright horn lines
        RangeLow = 12, RangeHigh = 29,                              // semitones above the key note
        Legato = 0.6f,                                              // detached
        HarmonySteps = [-2]                                         // a second horn a third below
    },
    Kit = DrumKits.Studio, Ending = EndingKind.Stinger
};
```

Every property of `MusicStyle` and `MelodySettings` is described in its own XML comment.

A second style of the same genre is usually written as a change to the first one, for example
`DoomMetal = Metal with { TempoMinimum = 66, ... }`.

## Recipes

### Add a genre

1. Write a `MusicStyle` in the fitting file of `Styles/`. Start by copying the closest style.
2. Add a line to `GenreCatalog.cs`: id, English name, category, colour, styles.
3. Add `Genre_<id>` to `Strings.resx` and the other language files in `FediaMorge.Common/Localization`.
4. Add a row to the [table below](#genres).
5. Run `MusicStyleTests`, `MusicGeneratorTests` and `LocalizationTests` (see [CONTRIBUTING](../CONTRIBUTING.md)).
6. Listen to at least ten seeds.

### Make a genre sound more like itself

Work in this order; the first items matter most.

1. **Drums and tempo.** Most genres are recognized within a bar by their beat.
2. **How bass and chords lock together.** Compare with a transcription of a typical song.
3. **Instruments.** One wrong instrument in the list spoils every song that picks it. A shorter list is better.
4. **Hooks and licks.** Write three to six, each one something you could hum, with silence in it.
5. **Chords.** Remove progressions that belong to other genres.
6. **Space.** Dry for funk and punk, very wet for ambient and surf.

### Add an instrument

Add a preset to `InstrumentLibrary.*.cs` with one of its helper methods (`Subtractive`, `Pluck`, `Piano`...). Give it a
loudness similar to its neighbours, because the mixer does not correct it.

### Add a sub-style

Write it as `Existing with { ... }`, add it to the genre's list in `GenreCatalog.cs`, and raise the number of styles in
the table. Adding a style changes which style each seed picks, so existing seeds of that genre become other songs.

## Rules that must not break

- **The same seed gives the same song.** Use only `song.Random`, and ask it in a fixed order. No clocks, no
  `Random.Shared`, nothing that depends on the machine. Any change to the composing code or to a style changes the
  songs of existing seeds; that is allowed, but mention it in the release notes.
- **Bars are always composed in order**, also when seeking, so generators may remember what they did in earlier bars.
- **No allocation while rendering.** Voices and buffers are created once for each song.
- **Faster than real time.** The self-test requires at least four times real time.
- **No samples and no third-party code.** Everything heard is calculated here, which keeps the music free of anybody
  else's rights.

## How we know a genre sounds right

- `MusicStyleTests` checks every written string, and this document.
- `MusicGeneratorTests` renders every genre with several seeds and checks peaks, loudness, length, speed and
  repeatability.
- Neither can hear. During development each genre was also judged by a neural network that matches audio with text
  (CLAP): rendered songs were compared with descriptions of all genres, to see whether each song was closest to its own.
  It is a development aid only; it is not part of the program or of this repository.
- In the end people have to listen. If a genre is not recognized, go through
  [the list above](#make-a-genre-sound-more-like-itself).

## Genres

The styles column is the number of styles the seed chooses from.

| Id | Name | Styles | Tempo | Written in | What makes it that genre |
| --- | --- | --- | --- | --- | --- |
| `techno` | Techno | 2 | 118–130 | `TechnoStyles` | Techno with a squelching 303 acid line whose filter is constantly "tweaked", offbeat rumble bass pumping     against the kick, dub-chord stabs into a long echo, and the full DJ arc: filtered intro, breakdown,     noise-riser build, a beat of silence, the drop. **Also:** Berlin dub techno: no acid line, just minor chord stabs dissolving into a long tape echo over a round, steady kick. |
| `house` | House | 2 | 116–126 | `HouseStyles` | Chicago and New York house: a round four-to-the-floor kick, off-beat open hats and claps, a syncopated piano or organ riff and a rubbery bass between the kicks. **Also:** Deep house: slower and warmer, minor ninth chords on an electric piano or organ, a deep sub and more space. |
| `trance` | Trance | 1 | 132–140 | `TranceStyles` | Uplifting trance: rolling offbeat bass, a gated sixteenth supersaw arpeggio, a long breakdown with strings     and a soaring lead, a riser into a euphoric drop where everything returns at once, a key change at the end. |
| `psytrance` | Psytrance | 1 | 140–146 | `TranceStyles` | Psytrance: a relentless kick with a galloping bass on the three sixteenths after it, a phrygian acid line     twisting over the top, glassy sequences, long tension builds. |
| `hardstyle` | Hardstyle | 1 | 148–156 | `TechnoStyles` | Hardstyle: a distorted kick that is the bass line, reverse bass on the off-beats, and a euphoric screaming lead over minor chords. |
| `eurodance` | Eurodance | 1 | 132–144 | `HouseStyles` | 90s eurodance: a bright piano or synth riff, a hard off-beat bass, open hats, and a chorus hook simple enough to sing after one hearing. |
| `drum-and-bass` | Drum & Bass | 2 | 170–176 | `BreakbeatStyles` | Liquid drum and bass: a fast, sharp two-step break with ghost snares, a long gliding sub, lush seventh chords and a soulful voice drifting above. **Also:** Neurofunk: the dark, technical side, with a snarling reese riff doing the talking and almost no harmony. |
| `jungle` | Jungle | 1 | 160–168 | `BreakbeatStyles` | Jungle: chopped amen breaks that never repeat a bar, a deep dub reggae bass at half speed, ragga stabs and rave echoes. |
| `dubstep` | Dubstep | 1 | 138–142 | `BreakbeatStyles` | Dubstep: half-time drums at 140, a growling wobble bass whose filter opens and closes in time with the beat     (twice as fast at the end of every phrase), dark pads and a bell motif in the breakdowns. |
| `uk-garage` | UK Garage | 1 | 130–136 | `HouseStyles` | Two-step garage: a skipping kick that leaves out the third beat, hard shuffled hats, cross-sticks, a hollow organ bass that answers the drums, chopped vocals and warm stabs. |
| `synthwave` | Synthwave | 1 | 92–116 | `RetroStyles` | Synthwave: pulsing sixteenth-note synth bass, gated snare, glassy pads, an endless arpeggio and a neon lead line. |
| `electro` | Electro | 1 | 118–130 | `TechnoStyles` | Miami and Detroit electro: the syncopated 808 kick pattern, cowbell, a robotic sequenced bass and icy chip and vocoder-like leads. |
| `chiptune` | Chiptune | 1 | 132–160 | `RetroStyles` | Chiptune: an 8-bit console in full flight. Pulse-wave lead with vibrato, square arpeggios, triangle bass and     a noise-channel drum kit, all through a bitcrusher. |
| `future-bass` | Future Bass | 1 | 140–160 | `TranceStyles` | Future bass: bright supersaw seventh and ninth chords that surge in dotted rhythms around the kick, chopped vocal hooks, sparkling plucks and half-time trap drums. |
| `ambient` | Ambient | 1 | 60–72 | `ChillStyles` | Endless drifting soundscape: slow lush chords, a sub drone, wind, and bell loops of co-prime lengths that     keep realigning into new patterns. Huge reverb, long dark echoes, no drums. |
| `lofi` | Lo-fi Hip-Hop | 1 | 72–88 | `ChillStyles` | Lo-fi hip-hop: jazzy ninth chords on a worn electric piano, a lazy swung beat with a late snare, a round bass, vinyl crackle and tape wobble, and a small tune that leaves plenty of room. |
| `chillout` | Chillout | 1 | 88–100 | `ChillStyles` | Beach-bar chillout: a gentle downtempo beat with shakers and congas, warm pads, a nylon guitar or electric piano figure and an unhurried flute or saxophone. |
| `vaporwave` | Vaporwave | 1 | 60–74 | `ChillStyles` | Vaporwave: a slowed-down, detuned eighties ballad echoing through an empty mall, all seventh chords, gated snare, slap-back and sleepy saxophone. |
| `meditation` | Meditation | 1 | 50–60 | `ChillMoodStyles` | Meditation: singing bowls and a drone breathing beneath a slowly turning pentatonic loop, no beat at all,     a long and very dark reverb. |
| `piano-nocturne` | Piano Nocturne | 2 | 58–84 | `ChillMoodStyles` | A Romantic nocturne for solo piano: wide broken chords in the left hand under a long, ornamented singing line, with rubato between them. **Also:** Modern minimal piano: a soft felt instrument, one small repeating figure and a melody of a few held notes. |
| `trap` | Trap | 1 | 132–146 | `UrbanStyles` | Trap: long sliding 808s, a clap on three, hats that stutter into rolls and triplets, and a cold minor-key bell or piano loop that never leaves. |
| `drill` | Drill | 1 | 140–146 | `UrbanStyles` | Drill: an 808 that glides up and down between notes, a hat pattern counted in threes, a snare that drags to the end of every second bar and sinister strings or piano. |
| `phonk` | Phonk | 2 | 68–164 | `UrbanStyles` | Drift phonk: a distorted 808 cowbell hammering out the tune, a blown-out sub locked to the kick, a relentless clap and a car that is clearly sideways. **Also:** Memphis phonk: the slow, dusty original, half-time and wrapped in tape hiss, with a jazzy minor loop under the cowbell. |
| `boom-bap` | Boom Bap | 1 | 86–96 | `UrbanStyles` | Nineties boom bap: a dusty, swung break with a fat dragging snare, an upright bass loop, a chopped two-bar piano sample and a muted horn hook on the chorus. |
| `reggaeton` | Reggaeton | 1 | 88–98 | `IslandStyles` | Reggaeton: the dembow beat that never changes, a dark plucked loop, a sliding sub and a half-sung hook in a narrow range. |
| `rock` | Rock | 2 | 92–132 | `RockStyles` | Stadium rock: a written power-chord riff doubled by the bass, a straight backbeat with open hats, ringing chords under a singable chorus, and a guitar solo with bends over the bridge. **Also:** Hard rock on the blues: a swaggering minor riff over almost no changes, cowbell in the chorus and a slower, heavier step. |
| `metal` | Metal | 3 | 66–184 | `MetalStyles` | Thrash metal: palm-muted low-string riffs in lockstep with galloping double kicks, two very distorted guitars left and right, dark modes and fast alternate-picked solos. **Also:** Traditional heavy metal: a galloping riff, twin guitars singing in thirds and a heroic minor chorus. Doom metal: the same amplifiers at a third of the speed, with tritone riffs left to ring over a huge, slow beat. |
| `punk` | Punk | 1 | 170–200 | `RockStyles` | Punk: down-stroked eighth-note power chords at full speed, a bass playing nothing but roots, a snare on every off-beat, three-note shouted tunes and songs that stop dead. |
| `grunge` | Grunge | 1 | 104–122 | `RockStyles` | Grunge: quiet, brooding verses on a half-clean guitar, then a wall of fuzz over four blunt power chords and a drummer hitting as hard as possible. |
| `surf-rock` | Surf Rock | 1 | 150–172 | `RockStyles` | Surf rock: a twanging guitar drowned in spring reverb with fast tremolo picking, galloping toms and a minor-key tune fit for a chase scene. |
| `blues` | Blues | 3 | 54–164 | `BluesStyles` | Electric blues shuffle: twelve bars of dominant sevenths, a boogie riff on the low strings, a crying lead guitar or harmonica that sings a line and answers it itself, and a lazy backbeat. **Also:** Slow blues in twelve-eight: long bent notes with silence around them over an organ and a walking bass. Boogie: a walking riff that never stops, on guitar or barrelhouse piano, under a lead guitar that answers itself. |
| `jazz` | Jazz | 2 | 58–176 | `JazzStyles` | Small-combo swing: a walking upright bass, a ride cymbal that sings, rootless comping behind the beat, a catchy head and choruses improvised from a bebop vocabulary. **Also:** A late-night jazz ballad: brushes, long chords and a breathy horn taking its time. |
| `big-band` | Big Band | 1 | 144–184 | `JazzStyles` | Big band swing: brass and saxophone sections trading riffs over a driving walking bass, with four- to-the-bar guitar, stabs, drum breaks and a final shout chorus. |
| `reggae` | Reggae | 2 | 68–80 | `IslandStyles` | Roots reggae: a one-drop beat with nothing on the one, a skanking guitar on every off-beat, a bubbling organ between the skanks, a deep melodic bass and a melodica or horn line over it all. **Also:** Dub: the same band stripped to drum and bass by the engineer, with fragments of guitar and melodica flung into the echo. |
| `funk` | Funk | 1 | 98–112 | `GrooveStyles` | Funk: everything on the one, a slapped bass line and muted sixteenth guitar interlocking around a dry, syncopated break, with horn stabs instead of a melody. |
| `disco` | Disco | 1 | 114–124 | `GrooveStyles` | Disco: a four-on-the-floor kick with sizzling off-beat hats, a bass jumping in octaves, a scratching sixteenth guitar, sweeping violins that answer the tune and a backing choir. |
| `soul` | Soul | 1 | 84–104 | `GrooveStyles` | Sixties and seventies soul: a singing lead with bends and turns, a warm electric bass that walks between chords, gospel keys, a tambourine on the backbeat and voices answering every line. |
| `gospel` | Gospel | 1 | 72–96 | `GrooveStyles` | Gospel: a Hammond organ and a rolling piano in a churchy triplet feel, a choir answering the soloist, hand claps on two and four and a key that climbs for the last chorus. |
| `ska` | Ska | 1 | 140–168 | `IslandStyles` | Ska: a fast upstroke guitar on every off-beat, a bass that runs instead of walking, a tight horn section trading a bright unison tune and a drummer with one foot in a marching band. |
| `classical` | Classical | 3 | 88–174 | `AcousticStyles` | A sonata movement for solo piano in the Viennese manner: a broken-chord accompaniment, a graceful theme in balanced four-bar phrases with turns, a stormier middle and a return. **Also:** A string quartet: the first violin sings, the inner voices pulse in repeated eighths and the cello walks underneath. A Viennese ballroom waltz: a strong first beat, two light ones, sweeping violins and a melody that leans into every bar. |
| `baroque` | Baroque | 1 | 88–112 | `AcousticStyles` | Baroque chamber music: harpsichord figuration that never pauses, a cello continuo walking in eighths, circle-of-fifths harmony, trills, and a violin spinning one motif through sequences. |
| `ragtime` | Ragtime | 1 | 88–108 | `BluesStyles` | Ragtime: a slightly out-of-tune upright piano, an oom-pah left hand as steady as a clock and a right hand that never lands where you expect it. |
| `folk` | Folk | 1 | 88–112 | `FolkStyles` | Singer-songwriter folk: a finger-picked steel guitar with an alternating thumb, a soft bass, a tune plain enough to learn at once, and a voice, harmonica or fiddle carrying it. |
| `celtic` | Celtic | 2 | 170–208 | `FolkStyles` | An Irish session jig: fiddle, tin whistle and mandolin racing through the same ornamented tune over a galloping guitar and a bodhran. **Also:** An Irish reel: the same band in a flat-out four-four. |
| `medieval` | Medieval | 1 | 120–150 | `FolkStyles` | A medieval estampie: a shawm, recorder or fiddle over an open-fifth drone, a lute, a frame drum and a jingling tambourine, in modes with no leading note. |
| `country` | Country | 1 | 100–126 | `CountryStyles` | Honky-tonk country: a boom-chick guitar and a two-beat bass, a plain two-and-four backbeat, a crying pedal steel, fiddle or twangy Telecaster, and a chorus about something lost. |
| `bluegrass` | Bluegrass | 1 | 118–142 | `CountryStyles` | Bluegrass: banjo rolls, a mandolin chopping the off-beats, fiddle and flat-picked guitar taking breaks, upright bass in two and no drummer at all, because nobody needs one. |
| `polka` | Polka | 1 | 116–132 | `FolkStyles` | Polka: an accordion galloping over tuba on the beat and chords off it, clarinets in thirds and a snare that cannot sit still. |
| `bossa-nova` | Bossa Nova | 1 | 122–142 | `LatinStyles` | Bossa nova: a nylon guitar whose thumb keeps two while the fingers syncopate, a cross-stick clave, shakers, rich sevenths and a melody murmured slightly behind the beat. |
| `salsa` | Salsa | 1 | 170–200 | `LatinStyles` | Salsa: a piano montuno in octaves, a tumbao bass that anticipates every downbeat, congas, timbales, cowbell and clave locked together, and trumpets shouting back at the singer. |
| `tango` | Tango | 1 | 116–130 | `LatinStyles` | Argentine tango: a bandoneon snapping between sharp marcato quarters and long sighs, a violin sliding into its notes, piano and double bass in dramatic minor, and no drummer. |
| `flamenco` | Flamenco | 1 | 100–124 | `LatinStyles` | Flamenco: a nylon guitar attacking with rasgueado strums and lightning scale runs over the Andalusian descent, palmas clapping the accents of the compas, a cajon and a wailing voice. |
| `middle-eastern` | Middle Eastern | 1 | 96–120 | `WorldStyles` | Middle Eastern: a darbuka playing the maqsum, an oud answering string unisons in the Hijaz mode, ornaments on every long note, finger cymbals and a held drone instead of chord changes. |
| `indian` | Indian | 1 | 76–96 | `WorldStyles` | Hindustani: a tanpura drone that never changes chord, a sitar bending its way into a raga, tabla joining halfway through and the pace building to a blaze of fast runs. |
| `east-asian` | East Asian | 1 | 72–96 | `WorldStyles` | East Asian: a pentatonic melody bent and shaken by an erhu or bamboo flute over rippling zither runs, open fifths and a few deep drum strokes with silence between them. |
| `balkan` | Balkan | 1 | 132–156 | `FestivalStyles` | Balkan brass: a village wedding band at full tilt, tuba and horns pumping oom-pah, trumpets in thirds, a clarinet wailing in an Eastern mode and a big drum with a cymbal on top. |
| `afrobeat` | Afrobeat | 1 | 104–120 | `FestivalStyles` | Afrobeat: ten players and one chord, with a rolling never-quite-repeating drum pattern, two interlocking guitars, a stubborn bass riff, organ jabs, a horn section in unison and long solos. |
| `steel-band` | Steel Band | 1 | 108–124 | `FestivalStyles` | A Trinidadian steel band: tenor pans rolling a sunny tune in thirds, strumming guitar pans, a bouncing soca bass and an engine room of iron, congas and scratcher. |
| `heroic` | Heroic | 1 | 96–116 | `CinematicStyles` | A film score for the hero: galloping low strings, French horns leaping a fifth into a broad theme, choir, timpani and big drums, and a key change for the last statement. |
| `dark-thriller` | Dark Thriller | 1 | 84–100 | `CinematicStyles` | A thriller cue: a ticking pulse, low strings creeping by semitones, a cold two-note piano or bell figure, distant braams and drums that hit when nobody expects them. |
| `march` | March | 1 | 114–122 | `CinematicStyles` | A military march: a tuba and bass drum left, off-beat horns right, a rattling field snare, trumpets in thirds and a piccolo above them, with a trio in the new key. |
