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

/// <summary>Metal in three tempers: thrash, traditional and doom.</summary>
public static class MetalStyles
{
    /// <summary>
    ///     Thrash metal: palm-muted low-string riffs in lockstep with galloping double kicks, two very
    ///     distorted guitars left and right, dark modes and fast alternate-picked solos.
    /// </summary>
    public static readonly MusicStyle Metal = new()
    {
        TempoMinimum = 150, TempoMaximum = 184, Humanize = 0.002f, TonicLow = 40, TonicHigh = 43,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Phrygian, "i | bII | i | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bVII | i"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | bVI | iv | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Chords | Pad),
                Section(Verse, 8, 0.8f, Drums | Bass | Chords) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.85f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Solo, 8, 0.95f, Drums | Bass | Chords | Lead, C) with { Solo = true, Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true },
                Section(Outro, 4, 0.7f, Drums | Bass | Chords) with { Crash = true }
            ]
        ],
        Chords = [MetalGuitar], PowerChords = true, CompingPatterns = ["X--X--X-X--X--X-", "X-xxX-xxX-xxX-xx"],
        ChordLow = -7, ChordHigh = 10,
        Riffs =
        [
            "1 1 1 1* - 1 1 b2* - 1 1 1 1* - b7,* - | 1 1 1 1* - 1 1 b2* - b3* - b2* - 1* - -",
            "1 . 1 1 1 . 1 1 b3* - 1 1 b2* - 1 1 | 1 . 1 1 1 . 1 1 b5* - 4* - b3* - b2* -",
            "1* - 1 1 1 1 b6,* - 1 1 1 1 b7,* - 1 1 | 1* - 1 1 1 1 b3* - 1 1 b2* - 1* - . .",
            "1 1 b2 1 1 b3 1 1 b5 1 1 4 b3 1 b2 1 | 1 1 b2 1 1 b3 1 1 b6,* - - - b7,* - - -"
        ],
        RiffInChorus = false, Bass = [PickedBass], BassPatterns = ["RRRRRRRRRRRRRRRR", "R.RRR.RRR.RRR.RR"],
        Pad = [], Lead = [LeadGuitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' - - - 7 - - - | 6 - - - 5 - - -", "5 - 6 - 5 - 3 - | 4 - 3 - 2 - - -",
                "1' - 2' 3' - 2' 1' - | 7 - 5 - 6 - - -", "3' - - 2' 1' - 7 - | 1' - - - 5 - - -"
            ],
            Licks =
            [
                "1' 5 3 5 1' 5 3 5 7 5 3 5 7 5 3 5 | 6 3 1 3 6 3 1 3 5 2 7, 2 5 - - -",
                "1' 2' 3' 2' 1' 7 6 5 4 5 6 5 4 3 2 1 | 2 3 4 3 2 1 7, 1 5 - - - - - . .",
                "5' - - - ~4' 3' 2' 1' 7 - 1' - 2' - - - | 3' 2' 1' 7 1' 7 6 5 6 - 5 - - - . .",
                "1' 7 1' 5 1' 7 1' 5 6 5 6 3 6 5 6 3 | 5 4 5 2 5 4 5 2 1 - - - . . . ."
            ],
            RangeLow = 12, RangeHigh = 34, Legato = 0.9f, Slides = 0.15f
        },
        Kit = DrumKits.Metal, Fill = DrumFillKind.TomRun,
        FillPatterns =
        [
            "K:XxxxXxxxXxxxXxxx|S:XXXX............|U:....XXXX........|M:........XXXX....|" +
            "L:............XXXX",
            "K:X.xxX.xxX.xxX.xx|S:X..X..X.X..X....|L:............XXXX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X.xxX.xxX.xxX.xx|S:....X.......X...|H:X.x.X.x.X.x.X.x."),
            new Groove(0.8f, "K:X.xxX.xxX.xxX.xx|S:....X.......X...|Y:X.x.X.x.X.x.X.x."),
            new Groove(0.9f,
                "K:XxxxXxxxXxxxXxxx|S:....X.......X...|O:X...X...X...X... / K:XxxxXxxxXxxxXxxx|" +
                "S:....X.......X.XX|O:X...X...X...X...")
        ],
        DrumReverb = 0.15f, ReverbRoom = 0.55f, ReverbReturn = 0.16f, DelayReturn = 0.1f,
        Ending = EndingKind.Stinger, MasterTrimDecibels = -1f
    };

    /// <summary>
    ///     Traditional heavy metal: a galloping riff, twin guitars singing in thirds and a heroic minor chorus.
    /// </summary>
    public static readonly MusicStyle HeavyMetal = Metal with
    {
        TempoMinimum = 132, TempoMaximum = 156,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bVII | i"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bIII | bVII | bVI")
        ],
        Chords = [DistortedGuitar],
        Riffs =
        [
            "1* - 1 1 1* - 1 1 1* - 1 1 b7,* - b7, b7, | 1* - 1 1 1* - 1 1 b3* - - - b7,* - - -",
            "1* . 1 1 1* . 1 1 5* - 4* - b3* - 4* - | 1* . 1 1 1* . 1 1 b7,* - - - 1* - - -"
        ],
        Pad = [],
        Grooves =
        [
            new Groove(0f, "K:X.xxX.xxX.xxX.xx|S:....X.......X...|H:X.x.X.x.X.x.X.x."),
            new Groove(0.85f, "K:X.xxX.xxX.xxX.xx|S:....X.......X...|O:X...X...X...X...|Y:..x...x...x...x.")
        ]
    };

    /// <summary>
    ///     Doom metal: the same amplifiers at a third of the speed, with tritone riffs left to ring over a
    ///     huge, slow beat.
    /// </summary>
    public static readonly MusicStyle DoomMetal = Metal with
    {
        TempoMinimum = 66, TempoMaximum = 80, Swing = 0.2f, TonicLow = 38, TonicHigh = 42,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Chords),
                Section(Verse, 8, 0.75f, Drums | Bass | Chords) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Chords | Lead | Pad, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Solo, 8, 0.9f, Drums | Bass | Chords | Lead) with { Solo = true, Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true },
                Section(Outro, 2, 0.7f, Drums | Bass | Chords) with { Crash = true }
            ]
        ],
        Chords = [DistortedGuitar],
        Riffs =
        [
            "1* - - - - - b3* - b5* - - - 4* - b3* - | 1* - - - - - b7,* - 1* - - - - - . .",
            "1* - - - 1'* - - - b5* - - - ~b5 4 b3 1 | 1* - - - b2* - - - 1* - - - - - . ."
        ],
        RiffInChorus = true,
        Grooves =
        [
            new Groove(0f, "K:X.....x.X.......|S:....X.......X...|H:X...x...X...x..."),
            new Groove(0.8f,
                "K:X..x..x.X.x.....|S:....X.......X...|O:X...X...X...X... / K:X..x..x.X.x...x.|" +
                "S:....X.......X..x|O:X...X...X...X...")
        ],
        Ending = EndingKind.Ring
    };
}
