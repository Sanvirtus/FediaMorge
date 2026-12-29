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

/// <summary>Music for pictures: heroic, dark and parading.</summary>
public static class CinematicStyles
{
    /// <summary>
    ///     A film score for the hero: galloping low strings, French horns leaping a fifth into a broad theme,
    ///     choir, timpani and big drums, and a key change for the last statement.
    /// </summary>
    public static readonly MusicStyle Heroic = new()
    {
        TempoMinimum = 96, TempoMaximum = 116, Humanize = 0.004f, TonicLow = 48, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | IV"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | bVII | IV | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "IV | V | iii | vi"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi | IV | I | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "bVI | bVII | i | i"),
            new ProgressionTemplate(MusicalMode.Lydian, "I | II | I | II"),
            new ProgressionTemplate(MusicalMode.Dorian, "i | IV | i | IV")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.3f, Pad | Arpeggio | Drums),
                Section(Verse, 8, 0.6f, Chords | Pad | Bass | Lead | Drums) with { Fill = true },
                Section(Bridge, 8, 0.75f, Chords | Pad | Bass | Lead | Drums | Arpeggio, B) with { Fill = true },
                Section(Chorus, 16, 1f, Chords | Pad | Bass | Lead | Drums | Arpeggio) with
                {
                    Crash = true, Fill = true
                },
                Section(Breakdown, 8, 0.45f, Pad | Lead | Arpeggio, B),
                Section(Chorus, 8, 1f, Chords | Pad | Bass | Lead | Drums | Arpeggio) with
                {
                    Crash = true, KeyShift = 2
                },
                Section(Outro, 4, 0.25f, Pad) with { KeyShift = 2 }
            ]
        ],
        Chords = [StringsStaccato], CompingPatterns = ["R5O5R5O5R5O5R5O5", "R.RRR.RRR.RRR.RR", "R5O5R5O5"],
        ChordLow = -5, ChordHigh = 14, Bass = [LowStrings],
        BassPatterns = ["R.RR.RR.RR.RR.RR", "R-R-R-R-R-R-R-R-"], Pad = [Strings, Choir],
        Lead = [Brass, Trombone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 - - - 5 - - - | 1' - - 7 5 - 6 -", "5 - 1' - 2' - 3' - | 2' - - 1' 5 - - -",
                "1' - - 5 6 - 5 - | 3 - - 4 5 - - -", "3' - - - 2' - 1' - | 5' - - - 4' 3' 2' -"
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.97f, HarmonySteps = [-5]
        },
        Arpeggio = [Harp], ArpeggioMode = ArpeggioMode.UpDown, ArpeggioStepTicks = 3, Kit = DrumKits.Epic,
        Fill = DrumFillKind.Epic,
        Grooves =
        [
            new Groove(0f, "A:X...............|P:X...........x.x."),
            new Groove(0.55f, "A:X..x..X.X..x..x.|P:X.......X......."),
            new Groove(0.9f,
                "A:X..x..X.X..x..XX|L:X.xxX.xxX.xxX.xx|P:X...X...X...X...|S:x..x..x.x..x..xx / " +
                "A:X..x..X.X.X.X.X.|L:X.xxX.xxX.xxX.xx|P:X...X...X...X.X.|S:x..x..x.x.x.xxxx")
        ],
        DrumReverb = 0.3f, ReverbRoom = 0.92f, ReverbDamp = 0.45f, ReverbReturn = 0.34f, DelayReturn = 0f,
        Ending = EndingKind.Ring
    };

    /// <summary>
    ///     A thriller cue: a ticking pulse, low strings creeping by semitones, a cold two-note piano or bell
    ///     figure, distant braams and drums that hit when nobody expects them.
    /// </summary>
    public static readonly MusicStyle DarkThriller = new()
    {
        TempoMinimum = 84, TempoMaximum = 100, Humanize = 0.002f, TonicLow = 43, TonicHigh = 50,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | i"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | bVI | i | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | v"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | bII | bVII | i")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.25f, Pad | Texture | Arpeggio),
                Section(Verse, 8, 0.55f, Pad | Chords | Bass | Arpeggio | Drums),
                Section(Build, 8, 0.75f, Pad | Chords | Bass | Arpeggio | Drums | Lead, B) with { Riser = true },
                Section(Chorus, 8, 1f, Pad | Chords | Bass | Lead | Drums | Arpeggio, B) with
                {
                    Crash = true, Fill = true
                },
                Section(Breakdown, 8, 0.3f, Pad | Texture | Lead, C),
                Section(Build, 4, 0.75f, Pad | Chords | Arpeggio | Drums, B) with { Riser = true },
                Section(Chorus, 8, 1f, Pad | Chords | Bass | Lead | Drums | Arpeggio, B) with { Crash = true },
                Section(Outro, 4, 0.2f, Pad | Texture)
            ]
        ],
        Chords = [StringsStaccato],
        CompingPatterns = ["R.R.R.R.R.R.R.R.", "RRR.RRR.RRR.R.R.", "R..R..R.R..R..R."], ChordLow = -5,
        ChordHigh = 12, Bass = [LowStrings, ReeseBass], BassPatterns = ["R---------------", "R-------R-------"],
        Pad = [DarkPad, Strings], Lead = [FeltPiano, Bell, Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' - - - - - 7 - | 1' - - - - - - .", "5 - - #4 5 - - - | 6 - - - 5 - - .",
                "1' - b2' - 1' - - - | 5 - - - - - . ."
            ],
            RangeLow = 12, RangeHigh = 26, Legato = 1f
        },
        Arpeggio = [Pizzicato], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 0 1 0 2 0 1 0", "0 1 0 2"], Kit = DrumKits.Epic, Fill = DrumFillKind.Epic,
        Grooves =
        [
            new Groove(0f, "R:x.x.x.x.x.x.x.x."),
            new Groove(0.5f, "A:X.........X.....|R:x.x.x.x.x.x.x.x.|P:X..............."),
            new Groove(0.85f,
                "A:X..x......X.x...|S:........X.......|R:xxxxxxxxxxxxxxxx|L:......x.......xx|P:X.......X.......")
        ],
        DrumReverb = 0.35f, FilterSweeps = true, ReverbRoom = 0.9f, ReverbDamp = 0.5f, ReverbReturn = 0.38f,
        DelayBeats = 0.75f, DelayFeedback = 0.35f, DelayReturn = 0.15f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     A military march: a tuba and bass drum left, off-beat horns right, a rattling field snare, trumpets
    ///     in thirds and a piccolo above them, with a trio in the new key.
    /// </summary>
    public static readonly MusicStyle March = new()
    {
        TempoMinimum = 114, TempoMaximum = 122, Humanize = 0.003f, TonicLow = 46, TonicHigh = 53,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | V7 | V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | ii | V7"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | V7 | i")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Drums | Chords | Bass),
                Section(Verse, 8, 0.75f, Drums | Chords | Bass | Lead) with { Fill = true },
                Section(Verse, 8, 0.8f, Drums | Chords | Bass | Lead | Arpeggio, B) with { Fill = true },
                Section(Bridge, 8, 0.65f, Drums | Chords | Bass | Lead | Pad, C) with { KeyShift = 5, Fill = true },
                Section(Chorus, 8, 1f, Drums | Chords | Bass | Lead | Pad | Arpeggio, C) with
                {
                    KeyShift = 5, Crash = true
                },
                Section(Outro, 4, 0.7f, Drums | Chords | Bass) with { KeyShift = 5, Crash = true }
            ]
        ],
        Chords = [BrassStab], CompingPatterns = ["..X...X...X...X.", "..X.X...X.X...X."], ChordLow = 0,
        ChordHigh = 14, ChordMaximumNotes = 3, Bass = [Tuba],
        BassPatterns = ["R...L...R...L...", "R...5...R...3.5."], Pad = [Brass], Lead = [Trumpet, Clarinet],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 5 1' - 1' - | 2' . 2' 2' 3' - 1' .", "1' . 1' . 7 . 6 . | 5 - - 6 5 - 3 .",
                "3' - 2' 1' 5 - 6 7 | 1' . 1' . 1' - . .", "5 - 6 5 3 . 5 . | 4 - 5 4 2 - . ."
            ],
            RangeLow = 12, RangeHigh = 30, Legato = 0.7f, HarmonySteps = [-2]
        },
        Arpeggio = [TinWhistle], ArpeggioMode = ArpeggioMode.UpDown, Kit = DrumKits.Epic,
        Fill = DrumFillKind.SnareRoll, FillPatterns = ["S:X.xxX.xxXXXXXXXX|K:X...X...X...X..."],
        Grooves =
        [
            new Groove(0f, "S:X..xX.x.X..xX.xx|K:X.......X......."),
            new Groove(0.7f,
                "S:X.xxX.x.X.xxXxxx|K:X.......X.......|O:X...x...X...x... / S:X.xxX.xxXxxxX.X.|" +
                "K:X.......X...X...|O:X...x...X...x...")
        ],
        DrumReverb = 0.2f, ReverbRoom = 0.75f, ReverbReturn = 0.25f, DelayReturn = 0f,
        Ending = EndingKind.Stinger, MasterTrimDecibels = 1f
    };
}
