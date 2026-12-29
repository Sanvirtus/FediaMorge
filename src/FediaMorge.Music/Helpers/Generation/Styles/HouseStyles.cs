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

/// <summary>Four on the floor with soul: house, UK garage and 90s eurodance.</summary>
public static class HouseStyles
{
    /// <summary>
    ///     Chicago and New York house: a round four-to-the-floor kick, off-beat open hats and claps, a
    ///     syncopated piano or organ riff and a rubbery bass between the kicks.
    /// </summary>
    public static readonly MusicStyle House = new()
    {
        TempoMinimum = 118, TempoMaximum = 126, Swing = 0.2f, SwingPairTicks = 6, Humanize = 0.002f,
        TonicLow = 46, TonicHigh = 53, ExtensionChance = 0.8f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | % | IV7 | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | bVImaj7 | bVII | i9"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii7 | V7 | Imaj7 | vi7"),
            new ProgressionTemplate(MusicalMode.Ionian, "IVmaj7 | iii7 | ii7 | Imaj7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i7 | iv7 | bVII7 | bIIImaj7")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.4f, Drums | Bass),
                Section(Verse, 16, 0.7f, Drums | Bass | Chords) with { Fill = true },
                Section(Chorus, 16, 0.9f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Breakdown, 8, 0.35f, Chords | Pad | Lead, B),
                Section(Build, 4, 0.6f, Drums | Chords, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Outro, 8, 0.4f, Drums | Bass)
            ]
        ],
        Chords = [DancePiano],
        CompingPatterns =
        [
            "X..X..X...X..X.. / X..X..X..X...X..", "X..X..X.X..X..X. / .X.X..X.X..X....",
            "..X..X..X..X..X. / ..X..X..X.X..X.."
        ],
        ChordLow = 0, ChordHigh = 17, ChordMaximumNotes = 4, Bass = [SawBass, OrganBass],
        BassPatterns =
        [
            "R..R..O...R..5.. / R..R..O...7..5..", "..R...R...R...R. / ..R...R..R.5..7.",
            "R.....R.OR....5. / R.....R.O...7.O."
        ],
        Pad = [DiscoStrings, WarmPad], Lead = [Voice, Saxophone, Vibes],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - . 5 . 6 . 5 - . 3 - . . . . | 5 - . 5 . 6 . 1' - - . . . . . .",
                "1' . . 7 . . 5 - . . 6 . 5 - . . | 3 . . 5 . . 6 - - - . . . . . .",
                "3 . 5 . . 6 . 5 . . 3 . 2 - . . | 3 . 5 . . 1' . 6 . . 5 - - - . .",
                ". . 5 6 . 1' . . 6 . 5 - . . . . | . . 5 6 . 1' . . 2' . 1' - - - . ."
            ],
            RangeLow = 12, RangeHigh = 27, Legato = 0.8f, CallAndResponse = 0.5f
        },
        Kit = DrumKits.House, Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|O:..x...x...x...x.|Z:o.o.o.o.o.o.o.o."),
            new Groove(0.6f,
                "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.|H:x..xx..xx..xx..x / / / " +
                "K:X...X...X...X..x|C:....X.......X..x|O:..X...X...X...X.|H:x..xx..xx..xx..x"),
            new Groove(0.9f,
                "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.|H:x.oxx.oxx.oxx.ox|" +
                "T:....x.......x...|G:...x..x....x.x..")
        ],
        Sidechain = 0.4f, FilterSweeps = true, ReverbRoom = 0.7f, ReverbReturn = 0.22f, DelayBeats = 0.75f,
        DelayFeedback = 0.35f, DelayReturn = 0.25f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Deep house: slower and warmer, minor ninth chords on an electric piano or organ, a deep sub and more
    ///     space.
    /// </summary>
    public static readonly MusicStyle DeepHouse = House with
    {
        TempoMinimum = 116, TempoMaximum = 122, ExtensionChance = 1f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | % | IV9 | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | bVImaj7 | iv9 | bVII"),
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | bVIImaj7 | i9 | IV9")
        ],
        Chords = [ElectricPiano, GospelOrgan],
        CompingPatterns =
        [
            "..X....X......X. / ..X....X..X.....", "...X..X....X..X.", "X..X......X..... / X..X......X..X.."
        ],
        Bass = [SubBass, OrganBass], Lead = [Vibes, Voice, Saxophone], ReverbReturn = 0.28f
    };

    /// <summary>
    ///     Two-step garage: a skipping kick that leaves out the third beat, hard shuffled hats, cross-sticks, a
    ///     hollow organ bass that answers the drums, chopped vocals and warm stabs.
    /// </summary>
    public static readonly MusicStyle UkGarage = new()
    {
        TempoMinimum = 130, TempoMaximum = 136, Swing = 0.6f, SwingPairTicks = 6, Humanize = 0.001f,
        TonicLow = 46, TonicHigh = 53, ExtensionChance = 0.85f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | iv9 | bVIImaj7 | bIIImaj7"),
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | IV9 | i7 | IV9"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii9 | V9 | Imaj9 | vi9"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i7 | bVImaj7 | iv7 | V7")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.4f, Drums | Chords),
                Section(Verse, 16, 0.7f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 16, 0.9f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Breakdown, 8, 0.4f, Chords | Pad | Lead, B),
                Section(Chorus, 16, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true },
                Section(Outro, 8, 0.4f, Drums | Chords)
            ]
        ],
        Chords = [ElectricPiano, GospelOrgan],
        CompingPatterns = ["..X..X....X..X.. / ..X..X....X.....", "...X..X....X....", "..X...X..X......"],
        Bass = [OrganBass, SubBass],
        BassPatterns =
        [
            "R..R......R..7R. / R..R......5..O..", "..R..R.O..R..R.. / ..R..R.7..5..R..",
            "R.....RO..R-..5. / R.....RO..7-..5."
        ],
        Pad = [WarmPad], Lead = [Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . . 5 . 7 . . 5 . 4 . . . . . | 3 . . 4 . 5 . . . . . . . . . .",
                "1' . 7 . . 5 . . 7 - - . . . . . | 1' . 7 . . 5 . . 4 - - . . . . .",
                ". . 5 . 5 . 7 . . 1' . . 7 . . . | . . 5 . 5 . 4 . . 3 . . 1 . . .",
                "3 . . 1 . . 3 4 . . 5 . . . . . | 3 . . 1 . . 7, 1 . . . . . . . ."
            ],
            RangeLow = 12, RangeHigh = 26, Legato = 0.55f, Slides = 0.2f, CallAndResponse = 0.5f
        },
        Kit = DrumKits.Garage, Fill = DrumFillKind.None,
        FillPatterns = ["K:X.......X..X....|S:....X..x..x.xx.x|H:x.x.x.x........."],
        Grooves =
        [
            new Groove(0f, "K:X.........X.....|R:....X.......X...|H:..x...x...x...x."),
            new Groove(0.6f,
                "K:X.........X.....|C:....X.......X...|S:....x..o....x..o|H:.xx.xx.x.xx.xx.x|" +
                "O:..x...x...x...x.|R:.......x.x...... / K:X..X......X..x..|C:....X.......X...|" +
                "S:....x..o....x.o.|H:.xx.xx.x.xx.xx.x|O:..x...x...x...x.|R:.......x.x.....x")
        ],
        Sidechain = 0.15f, FilterSweeps = true, ReverbRoom = 0.65f, ReverbReturn = 0.2f, DelayBeats = 0.75f,
        DelayFeedback = 0.35f, DelayReturn = 0.25f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     90s eurodance: a bright piano or synth riff, a hard off-beat bass, open hats, and a chorus hook
    ///     simple enough to sing after one hearing.
    /// </summary>
    public static readonly MusicStyle Eurodance = new()
    {
        TempoMinimum = 132, TempoMaximum = 144, Humanize = 0f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "bVI | bVII | i | i"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi | IV | I | V")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.5f, Drums | Bass | Chords),
                Section(Verse, 8, 0.7f, Drums | Bass | Chords) with { Fill = true },
                Section(Build, 8, 0.6f, Drums | Chords | Pad | Lead, B) with { Riser = true },
                Section(Chorus, 16, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Arpeggio) with { Fill = true },
                Section(Breakdown, 8, 0.35f, Chords | Pad, B),
                Section(Chorus, 16, 1f, Drums | Bass | Chords | Lead | Pad | Arpeggio, B) with { Crash = true },
                Section(Outro, 8, 0.5f, Drums | Bass)
            ]
        ],
        Chords = [DancePiano, Supersaw],
        CompingPatterns = ["X..X..X.X..X..X. / X..X..X.X.X.X.X.", "X.XX.XX.X.XX.XX.", "X..X..X...X.X..."],
        ChordLow = 0, ChordHigh = 17, Bass = [DonkBass, SawBass],
        BassPatterns = ["..R...R...R...R.", "..RR..RR..RR..RR", "..R.R.R...R.R.O."], Pad = [Strings],
        Lead = [SynthLead, HardLead, Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 . 1' . 1' . 2' . 1' . 7 . 5 . | 3' - - 2' - - 1' - 2' - - . . . . .",
                "1' . 1' 1' . 1' 7 . 1' . 3' . 2' . 1' . | 7 . 7 7 . 7 5 . 6 - - . . . . .",
                "3' - 3' 2' - 1' - . 5 - 1' - 2' - - . | 3' - 3' 2' - 1' - . 7 - - - - . . .",
                "5 . . 6 . . 5 . 3 . 5 . 6 . 5 . | 1' . . 7 . . 6 . 5 - - - . . . ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.75f
        },
        Arpeggio = [PluckSynth], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 2 1 3 0 2 1 3", "0 1 2 1"], Kit = DrumKits.House, Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|O:..X...X...X...X."),
            new Groove(0.6f, "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.|H:xxxxxxxxxxxxxxxx")
        ],
        Sidechain = 0.4f, FilterSweeps = true, ReverbRoom = 0.75f, ReverbReturn = 0.2f, DelayBeats = 0.75f,
        DelayFeedback = 0.3f, DelayReturn = 0.2f, Ending = EndingKind.Echo
    };
}
