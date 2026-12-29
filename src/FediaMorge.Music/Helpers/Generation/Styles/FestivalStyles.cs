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

/// <summary>Music for a street full of people: Afrobeat, Balkan brass and steel bands.</summary>
public static class FestivalStyles
{
    /// <summary>
    ///     Afrobeat: ten players and one chord, with a rolling never-quite-repeating drum pattern, two
    ///     interlocking guitars, a stubborn bass riff, organ jabs, a horn section in unison and long solos.
    /// </summary>
    public static readonly MusicStyle Afrobeat = new()
    {
        TempoMinimum = 104, TempoMaximum = 120, Swing = 0.1f, SwingPairTicks = 6, Humanize = 0.004f,
        TonicLow = 45, TonicHigh = 53, ExtensionChance = 0.5f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | % | IV7 | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | % | % | %"),
            new ProgressionTemplate(MusicalMode.MinorPentatonic, "i | % | bVII | %"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I7 | % | bVII | %")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.55f, Drums | Bass),
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Arpeggio),
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Arpeggio | Lead, B) with { Crash = true, Fill = true },
                Section(Solo, 8, 0.85f, Drums | Bass | Chords | Lead | Pad, C) with { Solo = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Arpeggio | Lead, B) with { Crash = true },
                Section(Outro, 8, 0.55f, Drums | Bass)
            ]
        ],
        Chords = [FunkGuitar, JazzOrgan], CompingPatterns = ["..x.X..x..x.X.x.", "x..x..X.x..x..X."],
        ChordLow = 2, ChordHigh = 19, ChordMaximumNotes = 3, Bass = [ElectricBass],
        BassPatterns = ["R..R..5.7..5.... / R..R..5.4..3....", "R.R...3.4...5... / R.R...3.4...3..."], Pad = [],
        Lead = [BrassStab, Saxophone, Trumpet],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 . . 7 . 5 . . 4 . 5 . . . | . . . . . . . . 5 . 7 . 5 4 . .",
                "1' . . 1' . . 7 . 5 . . 7 . . . . | 1' . . 1' . . 7 . 4 . . 5 . . . .",
                "1 . 3 . 4 . 5 . . 4 . 3 . 1 . . | . . . . 5 . 4 . 3 . 1 . . . . ."
            ],
            Licks =
            [
                "1 . 3 4 . 5 . 7 . 5 . 4 5 . . . | . . 7 . 5 . 4 . 3 . 1 . . . . .",
                "1' - . 7 5 . 7 . 1' - - . . . . . | . . 1' 7 5 4 5 . 3 . 1 - . . . ."
            ],
            RangeLow = 12, RangeHigh = 28, Legato = 0.6f, CallAndResponse = 0.5f, HarmonySteps = [-2]
        },
        Arpeggio = [CleanGuitar], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 2 1 2 0 3 1 2", "2 0 1 2 0 1"], Kit = DrumKits.Studio, Fill = DrumFillKind.None,
        FillPatterns =
        [
            "K:X.....X.........|S:....x..xx.xxX.XX|U:..........X.....", "K:X..X..X..X..X...|S:..x..x..x..x..XX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X.....X..x......|S:....x..x..x.X..o|H:X.xxX.xxX.xxX.xx|Z:XxxxXxxxXxxxXxxx"),
            new Groove(0.7f,
                "K:X.....X..x....x.|S:....x..x..x.X..o|H:X.xxX.xxX.xxX.xx|O:......X.........|" +
                "Z:XxxxXxxxXxxxXxxx|G:..x.xx....x.xx..|W:X.X.XX.X.X.XX.X. / K:X..x..X..x......|" +
                "S:....x..x..xoX..o|H:X.xxX.xxX.xxX.xx|O:..............X.|Z:XxxxXxxxXxxxXxxx|" +
                "G:..x.xx....x.xx..|W:X.X.XX.X.X.XX.X.")
        ],
        ReverbRoom = 0.5f, ReverbReturn = 0.18f, DelayBeats = 0.75f, DelayFeedback = 0.25f, DelayReturn = 0.1f,
        Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Balkan brass: a village wedding band at full tilt, tuba and horns pumping oom-pah, trumpets in
    ///     thirds, a clarinet wailing in an Eastern mode and a big drum with a cymbal on top.
    /// </summary>
    public static readonly MusicStyle Balkan = new()
    {
        TempoMinimum = 132, TempoMaximum = 156, Humanize = 0.006f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I | % | bII | I"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | V | i"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I | iv | bII | I"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | i | V | i")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.65f, Drums | Bass | Chords),
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Solo, 8, 0.85f, Drums | Bass | Chords | Lead) with { Solo = true, Fill = true },
                Section(Verse, 8, 0.8f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B)
                    with
                    {
                        Crash = true, Fill = true, KeyShift = 2
                    },
                Section(Outro, 2, 0.9f, Drums | Bass | Chords) with { KeyShift = 2 }
            ]
        ],
        Chords = [BrassStab, Accordion], CompingPatterns = ["..X...X...X...X.", "..X.x.X...X.x.X."],
        ChordLow = 2, ChordHigh = 19, Bass = [Tuba], BassPatterns = ["R...5...R...5...", "R..R..5.R..R..5."],
        Lead = [Trumpet, Clarinet, Trombone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 . 1 2 3 2 1 . 2 . 2 3 4 3 2 . | 3 4 5 4 3 2 3 2 1 . 1 . 1 . . .",
                "5 . 5 . 6 5 4 3 4 . 4 . 5 4 3 2 | 3 . 3 . 4 3 2 1 2 . 1 . 1 . . .",
                "1' . 1' 7 6 7 6 5 6 . 6 5 4 5 4 3 | 4 5 4 3 2 3 2 1 1 . 5 . 1' . . ."
            ],
            Licks =
            [
                "1 2 3 4 5 4 3 4 5 6 5 4 3 4 3 2 | 3 2 1 2 3 4 3 2 1 - 1 - 1 - . .",
                "1' - - - ~2' 1' 7 6 7 1' 7 6 5 - - - | 6 7 6 5 4 5 4 3 2 3 2 1 1 - . ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.7f, Ornaments = 0.4f, Slides = 0.2f, HarmonySteps = [-2]
        },
        Kit = DrumKits.Folk, FillPatterns = ["S:XxxxXxxxXxXxXXXX|K:X...X...X...X..."],
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|S:..X...X...X...X."),
            new Groove(0.7f, "K:X..x..X.X..x..X.|S:..xxX.x...xxX.xx|T:..X...X...X...X.")
        ],
        ReverbRoom = 0.55f, ReverbReturn = 0.16f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     A Trinidadian steel band: tenor pans rolling a sunny tune in thirds, strumming guitar pans, a
    ///     bouncing soca bass and an engine room of iron, congas and scratcher.
    /// </summary>
    public static readonly MusicStyle SteelBand = new()
    {
        TempoMinimum = 108, TempoMaximum = 124, Humanize = 0.005f, TonicLow = 47, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | ii | V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | I | IV | V"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I | bVII | IV | I")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Drums | Chords),
                Section(Verse, 8, 0.65f, Drums | Bass | Chords | Lead),
                Section(Chorus, 8, 0.85f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Fill = true },
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Lead),
                Section(Chorus, 8, 0.95f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Fill = true },
                Section(Outro, 4, 0.5f, Drums | Chords)
            ]
        ],
        Chords = [SteelPan], CompingPatterns = ["..X..X....X..X..", "..X...X...X...X.", "..X.X.X...X.X.X."],
        ChordLow = 0, ChordHigh = 17, ChordMaximumNotes = 3, Bass = [ElectricBass],
        BassPatterns = ["R..R..5.R..5..O.", "R.....5.R...5..."], Lead = [SteelPan],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . . 5 . . 6 . 5 . . 3 . . 5 . | 4 . . 4 . . 5 . 4 . . 2 . . . .",
                "1' . 1' 7 . 6 . 5 . . 6 . 5 . 3 . | 2 . 2 3 . 4 . 5 . . 3 . 1 . . .",
                "3' 1' 5 3' 1' 5 3' 1' 4' 2' 6 4' 2' 6 4' 2' | 3' 1' 5 3' 1' 5 2' 7 1' - - . . . . ."
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.9f, Ornaments = 0.15f, HarmonySteps = [-2]
        },
        Arpeggio = [SteelPan], ArpeggioMode = ArpeggioMode.UpDown, Kit = DrumKits.Latin,
        Fill = DrumFillKind.TomRun,
        FillPatterns = ["U:X.XX.XX.........|M:........X.XX....|L:............X.XX|W:X.xxX.xxX.xxX.xx"],
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|W:X.xxX.xxX.xxX.xx"),
            new Groove(0.6f,
                "K:X...X...X...X...|S:...X..X....X..X.|W:X.xxX.xxX.xxX.xx|G:..x.xx....x.xx..|" +
                "Z:XxxxXxxxXxxxXxxx")
        ],
        ReverbRoom = 0.5f, ReverbReturn = 0.2f, DelayReturn = 0f, Ending = EndingKind.Stinger,
        MasterTrimDecibels = 1f
    };
}
