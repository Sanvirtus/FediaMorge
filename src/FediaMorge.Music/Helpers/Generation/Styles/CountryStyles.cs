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

/// <summary>Country and bluegrass.</summary>
public static class CountryStyles
{
    /// <summary>
    ///     Honky-tonk country: a boom-chick guitar and a two-beat bass, a plain two-and-four backbeat, a crying
    ///     pedal steel, fiddle or twangy Telecaster, and a chorus about something lost.
    /// </summary>
    public static readonly MusicStyle Country = new()
    {
        TempoMinimum = 100, TempoMaximum = 126, Swing = 0.25f, Humanize = 0.006f, TonicLow = 47, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | I | IV | I | I | V | V | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | I7 | IV | IV | V | V7 | I | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | IV | I")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Drums | Bass | Chords | Arpeggio),
                Section(Verse, 8, 0.6f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 0.8f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.65f, Drums | Bass | Chords | Lead | Arpeggio) with { Fill = true },
                Section(Solo, 8, 0.8f, Drums | Bass | Chords | Lead, C) with { Solo = true, Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Crash = true },
                Section(Outro, 4, 0.5f, Drums | Bass | Chords)
            ]
        ],
        Chords = [SteelGuitar], CompingPatterns = ["B.X.5.X.", "X.xXx.xX", "B.Xx5.Xx"], Strum = 0.012f,
        ChordLow = 0, ChordHigh = 17, ChordMaximumNotes = 4, Bass = [RoundUprightBass],
        BassPatterns = ["R...5... / R...5.67", "R.5.R.5."], Pad = [], Lead = [TwangGuitar, Fiddle, PedalSteel],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 5 6 - 5 3 - | 1 - 2 3 - - - .", "1' - 6 5 - 3 5 - | 6 - 5 - - - . .",
                ". 3 5 6 1' - 6 5 | 3 - 2 1 - - . .", "3 - ~3 5 - 5 6 - | 5 - 3 2 - - . ."
            ],
            Licks =
            [
                "1 2 b3 3 5 6 1' - | 6 5 3 2 1 - . .", "5 6 1' 6 5 3 5 6 | 5 b3 3 1 1 - . .",
                "1' - ~3' 1' 6 1' 5 6 | 3 5 2 3 1 - . ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.92f, Ornaments = 0.1f, Slides = 0.5f
        },
        Arpeggio = [], ArpeggioMode = ArpeggioMode.None, ArpeggioPatterns = ["0 1 3 0 2 3 0 1", "0 2 1 3"],
        Kit = DrumKits.Studio, Fill = DrumFillKind.None,
        FillPatterns =
        [
            "K:X.......X.......|S:....X...X.xXX.XX", "K:X.......X.......|S:....X.......xXXX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X.......X.......|H:x.x.x.x.x.x.x.x."),
            new Groove(0.5f,
                "K:X.......X.......|S:....X.......X...|H:x.x.x.x.x.x.x.x. / K:X.......X.x.....|" +
                "S:....X..o....X...|H:x.x.x.x.x.x.x.x."),
            new Groove(0.85f, "K:X.......X.....x.|S:....X.......X..o|H:X.x.X.x.X.x.X.x.|T:....X.......X...")
        ],
        ReverbRoom = 0.5f, ReverbReturn = 0.18f, DelayBeats = 0.25f, DelayFeedback = 0.2f, DelayReturn = 0.1f,
        Ending = EndingKind.Stinger, MasterTrimDecibels = 1f
    };

    /// <summary>
    ///     Bluegrass: banjo rolls, a mandolin chopping the off-beats, fiddle and flat-picked guitar taking
    ///     breaks, upright bass in two and no drummer at all, because nobody needs one.
    /// </summary>
    public static readonly MusicStyle Bluegrass = new()
    {
        TempoMinimum = 118, TempoMaximum = 142, Humanize = 0.003f, TonicLow = 43, TonicHigh = 50,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | I | IV | I | I | I | V | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | I | V | I | IV | V | I"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I | bVII | I | V | I | bVII | V | I")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Chords | Bass | Arpeggio),
                Section(Verse, 8, 0.7f, Chords | Bass | Arpeggio | Lead),
                Section(Solo, 8, 0.85f, Chords | Bass | Arpeggio | Lead) with { Solo = true },
                Section(Verse, 8, 0.75f, Chords | Bass | Arpeggio | Lead, B),
                Section(Solo, 8, 0.9f, Chords | Bass | Arpeggio | Lead, C) with { Solo = true },
                Section(Verse, 8, 0.85f, Chords | Bass | Arpeggio | Lead),
                Section(Solo, 8, 1f, Chords | Bass | Arpeggio | Lead, B) with { Solo = true },
                Section(Outro, 2, 0.7f, Chords | Bass | Arpeggio)
            ]
        ],
        Chords = [Mandolin], CompingPatterns = ["....X.......X...", "....X.......X.x."], Strum = 0.004f,
        ChordLow = 5, ChordHigh = 24, Bass = [UprightBass],
        BassPatterns = ["R.......5.......", "R.......5...3.5."], Lead = [Fiddle, SteelGuitar, Banjo],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 5 6 1' - 6 5 | 3 - 5 3 2 - 1 -", "1 - 1 2 3 - 5 - | 6 - 5 3 5 - - .",
                "1' 1' 6 5 6 - 5 3 | 5 5 3 2 1 - - ."
            ],
            Licks =
            [
                "1 2 3 5 6 5 3 5 1' 6 5 3 5 3 2 1 | 2 3 5 3 2 1 6, 1 1 - - - . . . .",
                "5 6 1' 5 6 1' 5 6 1' 6 5 3 2 3 5 - | 6 5 3 5 2 3 1 2 1 - 5, - 1 - . .",
                "3 5 1' 3 5 1' 3 5 6 5 3 1 2 3 1 - | 1 3 5 1' 3' 1' 5 3 5 6 5 3 1 - . ."
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.85f, Ornaments = 0.15f, Slides = 0.25f
        },
        Arpeggio = [Banjo], ArpeggioMode = ArpeggioMode.Pattern, ArpeggioStepTicks = 3,
        ArpeggioPatterns = ["1 2 0 3 1 2 0 3", "2 1 3 2 1 3 2 3", "0 1 2 3 1 2 3 2"], ReverbRoom = 0.4f,
        ReverbReturn = 0.1f, Ending = EndingKind.Stinger
    };
}
