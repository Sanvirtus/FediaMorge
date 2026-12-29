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

/// <summary>Twelve bars and what grew out of them: blues, boogie and ragtime.</summary>
public static class BluesStyles
{
    /// <summary>
    ///     Electric blues shuffle: twelve bars of dominant sevenths, a boogie riff on the low strings, a crying
    ///     lead guitar or harmonica that sings a line and answers it itself, and a lazy backbeat.
    /// </summary>
    public static readonly MusicStyle Blues = new()
    {
        TempoMinimum = 76, TempoMaximum = 112, Swing = 0f, Humanize = 0.008f, TonicLow = 40, TonicHigh = 47,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Mixolydian,
                "I7 | IV7 | I7 | I7 | IV7 | IV7 | I7 | I7 | V7 | IV7 | I7 | V7"),
            new ProgressionTemplate(MusicalMode.Mixolydian,
                "I7 | I7 | I7 | I7 | IV7 | IV7 | I7 | I7 | V7 | IV7 | I7 IV7 | I7 V7"),
            new ProgressionTemplate(MusicalMode.Mixolydian,
                "I9 | IV9 | I9 | I7 | IV9 | IV9 | I9 | VI7 | ii7 | V7 | I7 VI7 | ii7 V7"),
            new ProgressionTemplate(MusicalMode.Dorian,
                "i7 | iv7 | i7 | i7 | iv7 | iv7 | i7 | i7 | bVI7 | V7 | i7 | V7")
        ],
        Forms =
        [
            [
                Section(Intro, 12, 0.45f, Drums | Bass | Chords),
                Section(Verse, 12, 0.6f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Solo, 12, 0.75f, Drums | Bass | Chords | Lead, B) with { Solo = true, Fill = true },
                Section(Solo, 12, 0.85f, Drums | Bass | Chords | Lead, B) with { Solo = true, Fill = true },
                Section(Verse, 12, 0.7f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Outro, 4, 0.4f, Drums | Bass | Chords)
            ]
        ],
        Chords = [CrunchGuitar], CompingPatterns = ["X..X.X...X.X"], ChordLow = 0, ChordHigh = 17,
        Riffs =
        [
            "1* . 1 6 . 6 b7 . b7 6 . 6", "1* - . 5 . 5 6 . 6 5 . 5", "1 . 1 3 . 3 5 . 6 b7 . 6"
        ],
        RiffInChorus = true, Bass = [UprightBass, ElectricBass],
        BassPatterns = ["R3567653", "R-5-6-5-", "R.5.6.5."], Pad = [JazzOrgan], Lead = [BluesGuitar, Harmonica],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 - b3 1 - 5 - - ~b3 - 1 - | 1 - - . . . . . . . . .",
                ". . 5 - 5 6 - 5 b3 - 1 - | b3 - 1 - - . . . . . . .",
                "1' - 5 b7 - 5 4 - b3 - 1 - | . . 1 b3 - 1 - - . . . .",
                "5 - - ~b7 - 5 - - 4 - b3 - | 1 - - - - . . . . . . ."
            ],
            Licks =
            [
                ". . 5 1' - ~b3' - 1' - 7 - 5 | 1' - - - - - . . . . . .",
                ". b3 ~b3 5 - b3 1 - - . . . | . . . 1 - b3 1 - - . . .",
                "5 - 7 5 - ~4 - b3 - 1 - - | b3 - 1 7, - 1 - - . . . .",
                "1' - 1' ~b3' - 1' 7 - 5 7 - 1' | - - - . . . . . . . . .",
                ". . 1' 7 - 5 b5 4 b3 1 - - | . . b3 ~4 - b3 1 - - . . ."
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.92f, Slides = 0.35f, FitsChords = false, CallAndResponse = 1f
        },
        Kit = DrumKits.Studio, Fill = DrumFillKind.None,
        FillPatterns =
        [
            "K:X.....X.....|S:...X..xxxXXX", "K:X.....X.....|S:...X..X.xX..|L:..........XX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X.....X.....|S:...X.....X..|H:X.xX.xX.xX.x"),
            new Groove(0.55f, "K:X.....X.x...|S:...X.....X.?|Y:X.xX.xX.xX.x|H:...x.....x.."),
            new Groove(0.8f, "K:X....xX.....|S:..oX....oX..|Y:X.xX.xX.xX.x")
        ],
        ReverbRoom = 0.6f, ReverbReturn = 0.25f, DelayBeats = 0.25f, DelayFeedback = 0.15f, DelayReturn = 0.2f,
        Ending = EndingKind.Stinger, MasterTrimDecibels = 2f
    };

    /// <summary>
    ///     Slow blues in twelve-eight: long bent notes with silence around them over an organ and a walking
    ///     bass.
    /// </summary>
    public static readonly MusicStyle SlowBlues = Blues with
    {
        TempoMinimum = 54, TempoMaximum = 66, Chords = [JazzOrgan, CrunchGuitar],
        CompingPatterns = ["X--..X......", "X--...X-....", "...X--...X--"], Riffs = [], Bass = [UprightBass],
        BassPatterns = ["R..3..5..6..", "R....55...O.", "R.....5....7"], Pad = [], Lead = [BluesGuitar]
    };

    /// <summary>
    ///     Boogie: a walking riff that never stops, on guitar or barrelhouse piano, under a lead guitar that
    ///     answers itself.
    /// </summary>
    public static readonly MusicStyle Boogie = Blues with
    {
        TempoMinimum = 132, TempoMaximum = 164, TonicLow = 45, TonicHigh = 50,
        Chords = [CrunchGuitar, HonkyTonkPiano],
        Riffs =
        [
            "1 . 1 3 . 3 5 . 5 6 . 6 | b7 . b7 6 . 6 5 . 5 3 . 3",
            "1 . 3 5 . 6 1' . 6 5 . 3 | 1 . 3 5 . 6 1' . 6 5 . 3"
        ],
        Bass = [UprightBass], Pad = [], Lead = [BluesGuitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' . 1' 1' . 1' 1' . 6 1' . . | b3' . 1' 6 . 5 1' . . . . .",
                "5 6 1' 5 6 1' 5 6 1' 5 6 1' | b3' - 1' 6 - 5 1' - - . . .",
                "3 - 5 6 - 1' . . . 6 - 5 | 3 - 5 6 - 1' . . . . . ."
            ],
            Licks =
            [
                "b3' - 3' b3' - 3' b3' - 3' 5' - 5' | 1' - 6 5 - 3 1 - - . . .",
                "5' - 5' 5' - 5' 3' - 1' 6 - 5 | b3 - 3 5 - 6 1' - - . . ."
            ],
            RangeLow = 16, RangeHigh = 34, Legato = 0.7f, FitsChords = false
        },
        Kit = DrumKits.Studio
    };

    /// <summary>
    ///     Ragtime: a slightly out-of-tune upright piano, an oom-pah left hand as steady as a clock and a right
    ///     hand that never lands where you expect it.
    /// </summary>
    public static readonly MusicStyle Ragtime = new()
    {
        TempoMinimum = 88, TempoMaximum = 108, Humanize = 0.004f, TonicLow = 48, TonicHigh = 53,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | VI7 | II7 | V7 | I | IV | I V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | I7 | IV | iv | I | II7 | V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V7 | V7 | I | I7 | IV | II7 | V7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Chords | Lead),
                Section(Verse, 8, 0.7f, Chords | Lead),
                Section(Verse, 8, 0.75f, Chords | Lead),
                Section(Chorus, 8, 0.85f, Chords | Lead, B),
                Section(Verse, 8, 0.75f, Chords | Lead),
                Section(Bridge, 8, 0.8f, Chords | Lead, C) with { KeyShift = 5 },
                Section(Chorus, 8, 0.9f, Chords | Lead, B) with { KeyShift = 5 }
            ]
        ],
        Chords = [HonkyTonkPiano], CompingPatterns = ["B...X...5...X...", "B...X...B...X..."], ChordLow = -5,
        ChordHigh = 12, Lead = [HonkyTonkPiano],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 3' - 5 3' - 5 3' - - 1' - 2' - . . | 3' - 2' 1' - 6 - 5 - - . . . . . .",
                ". 1' 3' 5' - 3' - 1' 6 1' - 6 5 - . . | . 6 1' 3' - 1' - 6 5 - - - . . . .",
                "3' #2' 3' 5' - 3' - 1' 2' #1' 2' 3' - 2' - . | 1' 7 1' 3' - 1' - 6 5 - 5 #5 6 - . .",
                "5' - 3' 5' - 3' 1' - 6 - 1' 6 - 5 - . | 4 - 6 1' - 6 5 - 3 - 5 - 1' - . ."
            ],
            RangeLow = 16, RangeHigh = 36, Legato = 0.75f
        },
        ReverbRoom = 0.4f, ReverbReturn = 0.12f, Ending = EndingKind.Stinger
    };
}
