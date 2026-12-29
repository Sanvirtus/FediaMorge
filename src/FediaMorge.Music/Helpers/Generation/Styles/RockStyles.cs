// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Instruments;
using FediaMorge.Music.Models.Generation;
using static FediaMorge.Music.Enums.ArrangementLayers;
using static FediaMorge.Music.Enums.SectionSlot;
using static FediaMorge.Music.Enums.SongSectionKind;
using static FediaMorge.Music.Helpers.Generation.Instruments.InstrumentLibrary;
using static FediaMorge.Music.Helpers.Generation.Styles.StyleSections;

namespace FediaMorge.Music.Helpers.Generation.Styles;

/// <summary>Guitar bands: rock, grunge, punk and surf.</summary>
public static class RockStyles
{
    /// <summary>
    ///     Stadium rock: a written power-chord riff doubled by the bass, a straight backbeat with open hats,
    ///     ringing chords under a singable chorus, and a guitar solo with bends over the bridge.
    /// </summary>
    public static readonly MusicStyle Rock = new()
    {
        TempoMinimum = 108, TempoMaximum = 132, Humanize = 0.004f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Mixolydian, "I | bVII | IV | I"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bIII | bVII | IV"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | IV"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I | I | bVII | IV")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Drums | Chords),
                Section(Verse, 8, 0.65f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Solo, 8, 0.9f, Drums | Bass | Chords | Lead, C) with { Solo = true, Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true },
                Section(Outro, 4, 0.6f, Drums | Bass | Chords) with { Crash = true }
            ]
        ],
        Chords = [DistortedGuitar], PowerChords = true,
        CompingPatterns = ["X-------X-X-X-X-", "X---X-X---X-X-X-", "X-X-X-X-X-X-X-X-"], ChordLow = -5,
        ChordHigh = 12,
        Riffs =
        [
            "1* - . 1* - . b7,* - 1* - . . b3* - 4* - | 1* - . 1* - . b7,* - 1* - . . b7,* - 6,* -",
            "1* . 1 1 b3* . 1 1 4* - b3* - 1* - . . | 1* . 1 1 b3* . 1 1 b7,* - - - 1* - . .",
            "1* - - . 1 1 5,* - - . b7,* - - - . . | 1* - - . 1 1 5,* - b7,* - b7,* - 1* - . .",
            "1 1 b3 1 4 1 b5 4 b3 1 b7, 1 . . 1* - | 1 1 b3 1 4 1 b5 4 b3* - 4* - 1* - . ."
        ],
        Bass = [PickedBass], BassPatterns = ["R.R.R.R.R.R.R.R.", "R.R.R.R.R.R.5.O."], Pad = [JazzOrgan],
        Lead = [LeadGuitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 5 6 - 5 3 - | 2 - 3 - 1 - - .", "1' - - 7 6 - 5 - | 6 - 5 3 5 - - .",
                ". 3 5 6 5 - 3 5 | 6 - 5 - 3 - - .", "3' - 2' 1' - 5 - 6 | 1' - 2' - 1' - - ."
            ],
            Licks =
            [
                "1' - ~3' - 1' 7 5 - . . 3 4 #4 4 3 1 | ~3 - 1 - . . . . . . . . . . . .",
                "5 7 1' 5 7 1' 5 7 1' 5 7 1' ~3' - 1' - | 7 5 4 3 4 - 1 - - - . . . . . .",
                "~4' - - - 3' 1' 7 1' - - . . 5 7 1' 3' | ~4' - 3' 1' 7 - 5 - - - - - . . . .",
                "1' . 1' 7 5 . 5 4 3 . 3 1 7, - 1 - | . . 5 - ~5 - 7 5 1' - - - . . . ."
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.94f, Slides = 0.25f
        },
        Kit = DrumKits.Rock, Fill = DrumFillKind.TomRun,
        FillPatterns =
        [
            "K:X.......X.......|S:....X...xxxx....|U:............xx..|L:..............xx",
            "K:X.....X.X.......|S:....X..xX.xxX...|M:............xx..|L:..............XX",
            "K:X.......X.X.X.X.|S:....X...XX......|U:..........XX....|L:............XXXX"
        ],
        Grooves =
        [
            new Groove(0f,
                "K:X.......X.X.....|S:....X.......X...|H:X.x.X.x.X.x.X.x. / K:X......xX.X.....|" +
                "S:....X.......X...|H:X.x.X.x.X.x.X.x."),
            new Groove(0.85f,
                "K:X.....x.X.X.....|S:....X.......X...|O:X.x.X.x.X.x.X.x. / K:X..x....X.X...x.|" +
                "S:....X.......X..o|O:X.x.X.x.X.x.X.x.")
        ],
        DrumReverb = 0.18f, ReverbRoom = 0.6f, ReverbReturn = 0.2f, DelayBeats = 0.75f, DelayFeedback = 0.25f,
        DelayReturn = 0.15f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Hard rock on the blues: a swaggering minor riff over almost no changes, cowbell in the chorus and a
    ///     slower, heavier step.
    /// </summary>
    public static readonly MusicStyle BluesRock = Rock with
    {
        TempoMinimum = 92, TempoMaximum = 112, Swing = 0.15f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Mixolydian, "I | % | bVII | IV"),
            new ProgressionTemplate(MusicalMode.Dorian, "i | % | IV | i"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVII | IV")
        ],
        Riffs =
        [
            "1* . . 1 b3 . 4 . b5 4 b3 . 1 . b7, . | 1* . . 1 b3 . 4 . b7,* - - - 1* - . .",
            "1* - . . 1' . b7 . 5 . 4 b5 4 b3 1 . | 1* - . . 1' . b7 . 4* - b3* - 1* - . .",
            "1* . b3* - 1* . 4* - b3* - 1* - . b7, b7, . | 1* . b3* - 1* . 4* - b3* - b7,* - 1* - . ."
        ],
        RiffInChorus = false,
        Grooves =
        [
            new Groove(0f, "K:X......xX.X.....|S:....X.......X...|H:X.x.X.x.X.x.X.x."),
            new Groove(0.85f, "K:X......xX.X.....|S:....X.......X...|O:X.x.X.x.X.x.X.x.|W:X...X...X...X...")
        ]
    };

    /// <summary>
    ///     Grunge: quiet, brooding verses on a half-clean guitar, then a wall of fuzz over four blunt power
    ///     chords and a drummer hitting as hard as possible.
    /// </summary>
    public static readonly MusicStyle Grunge = new()
    {
        TempoMinimum = 104, TempoMaximum = 122, Humanize = 0.007f, TonicLow = 40, TonicHigh = 47,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i5 | iv5 | bIII5 | bVI5"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i5 bIII5 | iv5 | i5 bIII5 | bVI5"),
            new ProgressionTemplate(MusicalMode.MinorPentatonic, "i5 | bVII5 | iv5 | bVI5"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i5 | bII5 | i5 | bIII5")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Chords),
                Section(Verse, 8, 0.55f, Drums | Bass | Lead) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.55f, Drums | Bass | Lead) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Solo, 8, 0.9f, Drums | Bass | Chords | Lead, C) with { Solo = true, Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true },
                Section(Outro, 4, 0.9f, Drums | Bass | Chords) with { Crash = true }
            ]
        ],
        Chords = [DistortedGuitar, CrunchGuitar], PowerChords = true,
        CompingPatterns = ["X--xX-xX--xX-xX-", "X-X-.xX-X-X-.xX-", "X---x-X---x-X-X-"], ChordLow = -5,
        ChordHigh = 19, Bass = [PickedBass], BassPatterns = ["R.R.R.R.R.R.R.R.", "R--RR-R-R--RR-O-"],
        Lead = [LeadGuitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 - - 3 - - 1 - | 4 - 3 - 1 - - .", "5 - 4 3 - 1 . . | 3 - 4 - 3 - 1 .",
                "1 - 1 - 3 - 4 - | 5 - - 4 3 - - .", "5 - #4 - 4 - 3 - | 1 - 7, - 1 - - ."
            ],
            Licks =
            [
                "1' - 7 - 5 - #4 5 | 4 - 3 - 1 - - -", "5 - ~5 - 4 - 3 - | ~4 - 3 1 3 - 1 -",
                "1' ~7 1' ~7 5 - 4 - | 3 - 1 - . . . ."
            ],
            RangeLow = 7, RangeHigh = 24, Legato = 0.96f, Slides = 0.3f
        },
        Kit = DrumKits.Rock,
        FillPatterns =
        [
            "K:X.......X.......|S:....X...X.X.XXXX", "K:X.......X.X.....|S:....X...XX.XX...|L:.............XXX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X......x..X.....|S:....X.......X...|H:X.x.X.x.X.x.X.x."),
            new Groove(0.8f,
                "K:X.X...X..XX...x.|S:....X.......X...|O:X...X...X...X... / K:X.X...X..XX.....|" +
                "S:....X..x....X.X.|O:X...X...X...X...")
        ],
        DrumReverb = 0.12f, ReverbRoom = 0.7f, ReverbReturn = 0.18f, Ending = EndingKind.Ring
    };

    /// <summary>
    ///     Punk: down-stroked eighth-note power chords at full speed, a bass playing nothing but roots, a snare
    ///     on every off-beat, three-note shouted tunes and songs that stop dead.
    /// </summary>
    public static readonly MusicStyle Punk = new()
    {
        TempoMinimum = 170, TempoMaximum = 200, Humanize = 0.004f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V | IV"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | IV"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | I | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bVII | i"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | I | IV | V")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.7f, Drums | Chords),
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.8f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Bridge, 4, 0.6f, Drums | Bass, C) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true }
            ]
        ],
        Chords = [CrunchGuitar, DistortedGuitar], PowerChords = true,
        CompingPatterns = ["XxXxXxXx", "XXXXXXXX", "X-XXX-XX"], ChordLow = -5, ChordHigh = 12,
        Bass = [PickedBass], BassPatterns = ["RRRRRRRR", "RRRRRR5O"], Lead = [LeadGuitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 5 5 5 6 - 5 - | 3 3 3 2 1 - . .", "3 3 3 3 2 - 1 - | 2 2 2 3 2 - . .",
                "1' - 1' 7 6 - 5 . | 6 6 5 3 5 - . .", "5 . 5 . 5 6 5 3 | 5 . 5 . 3 - 1 -"
            ],
            Licks =
            [
                "1' 1' 1' 1' 3' 3' 3' 3' | 2' 2' 2' 2' 5 5 5 5", "5 6 5 6 5 6 1' - | 5 6 5 6 5 3 1 -"
            ],
            RangeLow = 12, RangeHigh = 26, Legato = 0.85f
        },
        Kit = DrumKits.Rock, Fill = DrumFillKind.SnareRoll,
        FillPatterns =
        [
            "S:XXXXXXXXXXXXXXXX|K:X...X...X...X...", "K:X...X...X...X...|S:X.X.X.X.XXXX....|L:............XXXX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|S:..X...X...X...X.|H:x.x.x.x.x.x.x.x."),
            new Groove(0.8f, "K:X...X..xX...X...|S:..X...X...X...X.|O:X...X...X...X...")
        ],
        ReverbRoom = 0.4f, ReverbReturn = 0.12f, DelayReturn = 0f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Surf rock: a twanging guitar drowned in spring reverb with fast tremolo picking, galloping toms and
    ///     a minor-key tune fit for a chase scene.
    /// </summary>
    public static readonly MusicStyle Surf = new()
    {
        TempoMinimum = 150, TempoMaximum = 172, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | i | iv | i | V | iv | i | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | V"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I | I | bII | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | IV | V")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Drums | Bass | Lead),
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Breakdown, 4, 0.6f, Drums) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true },
                Section(Outro, 4, 0.7f, Drums | Bass | Chords) with { Crash = true }
            ]
        ],
        Chords = [TwangGuitar, CleanGuitar],
        CompingPatterns = ["..X...X...X...X.", "X..X..X.X..X..X.", "..X.X.X...X.X.X."], Strum = 0.01f,
        ChordLow = 0, ChordHigh = 17, Bass = [PickedBass],
        BassPatterns = ["R.R.R.R.5.5.5.5.", "R.R.3.3.5.5.O.O.", "R..RR...5..55..."], Lead = [TwangGuitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 . 1 1 1 . 3 . 4 . 3 . 1 . . . | 1 . 1 1 1 . 3 . 1 . 7, . 1 . . .",
                "5 5 5 5 5 5 5 5 6 6 6 6 5 5 5 5 | 4 4 4 4 4 4 4 4 5 5 5 5 3 3 3 3",
                "1' - - - 7 - 6 - 5 - - - . . . . | 6 - - - 5 - 4 - 5 - - - - - . .",
                "1 - 3 - 5 - 1' - - - 7 - 6 - 5 - | 4 - 5 - 6 - 5 - - - - - . . . ."
            ],
            Licks =
            [
                "5 5 5 5 5 5 5 5 6 6 6 6 5 5 5 5 | 4 4 4 4 4 4 4 4 5 5 5 5 3 3 3 3",
                "1' - - - 7 - 6 - 5 - - - . . . . | 6 - - - 5 - 4 - 5 - - - - - . ."
            ],
            RangeLow = 5, RangeHigh = 24, Legato = 0.9f, Slides = 0.35f
        },
        Kit = DrumKits.Studio,
        FillPatterns = ["S:XXXX............|U:....XXXX........|M:........XXXX....|L:............XXXX"],
        Grooves =
        [
            new Groove(0f, "K:X.......X.X.....|S:....X.......X...|Y:X.x.X.x.X.x.X.x."),
            new Groove(0.7f,
                "K:X...X...X...X...|S:....X.X.....X...|Y:X.x.X.x.X.x.X.x. / K:X...X...X...X...|" +
                "S:....X.X.....X.X.|Y:X.x.X.x.X.x.X.x."),
            new Groove(0.95f, "K:X...X...X...X...|L:X.xxX.xxX.xxX.xx|S:....X.......X...")
        ],
        DrumReverb = 0.2f, ReverbRoom = 0.85f, ReverbReturn = 0.32f, Ending = EndingKind.Stinger
    };
}
