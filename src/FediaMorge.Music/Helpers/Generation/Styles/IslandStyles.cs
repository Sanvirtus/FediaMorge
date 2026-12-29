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

/// <summary>The off-beat family: reggae, dub, ska and reggaeton.</summary>
public static class IslandStyles
{
    /// <summary>
    ///     Roots reggae: a one-drop beat with nothing on the one, a skanking guitar on every off-beat, a
    ///     bubbling organ between the skanks, a deep melodic bass and a melodica or horn line over it all.
    /// </summary>
    public static readonly MusicStyle Reggae = new()
    {
        TempoMinimum = 68, TempoMaximum = 80, Swing = 0.3f, Humanize = 0.006f, TonicLow = 47, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | I | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | IV | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V | IV"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | i | v"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | IV7 | i7 | IV7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Drums | Bass | Chords),
                Section(Verse, 8, 0.6f, Drums | Bass | Chords | Pad) with { Fill = true },
                Section(Chorus, 8, 0.8f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.6f, Drums | Bass | Chords | Pad | Lead),
                Section(Breakdown, 8, 0.45f, Drums | Bass | Chords) with { Fill = true },
                Section(Chorus, 8, 0.85f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true, Fill = true },
                Section(Outro, 4, 0.45f, Drums | Bass | Chords)
            ]
        ],
        Chords = [SkankGuitar], CompingPatterns = ["..X...X...X...X.", "..X...Xx..X...Xx"], Strum = 0.004f,
        ChordLow = 2, ChordHigh = 19, ChordMaximumNotes = 3, Bass = [SubBass, ElectricBass], BassLow = 26,
        BassPatterns =
        [
            "R..R.5..O...5.3. / ....R.5.R...3.2.", "..R.R...5.5.3.R. / ..R.R...R.......",
            "R---..5.O---..5. / R---..3.R......."
        ],
        Pad = [BubbleOrgan], Lead = [Melodica, Trombone, Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - . 5 6 - 5 . | 3 - 1 - - . . .", ". 1' - 6 5 - . . | . 3 - 5 1 - - .",
                "3 . 3 5 - 3 . 1 | 2 . 2 3 - - . .", "1' - - 7 6 - 5 - | . . 3 5 - - . ."
            ],
            RangeLow = 12, RangeHigh = 26, Legato = 0.9f, Slides = 0.2f, CallAndResponse = 0.4f
        },
        Kit = DrumKits.Reggae, Fill = DrumFillKind.TomRun,
        FillPatterns =
        [
            "R:X..X..X.........|U:.........X.X....|L:............X.XX", "S:XXX.X.X...X.X...|K:..............X."
        ],
        Grooves =
        [
            new Groove(0f,
                "K:........X.......|R:........X.......|H:X.x.X.x.X.x.X.x. / K:........X.......|" +
                "R:........X...x...|H:X.xxX.x.X.x.X.xx"),
            new Groove(0.75f,
                "K:X...X...X...X...|R:........X.......|S:........X.......|H:X.xxX.x.X.x.X.x.|" +
                "O:......x.........")
        ],
        DrumDelay = 0.12f, ReverbRoom = 0.65f, ReverbReturn = 0.25f, DelayBeats = 0.75f, DelayFeedback = 0.5f,
        DelayTone = 2000, DelayReturn = 0.3f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Dub: the same band stripped to drum and bass by the engineer, with fragments of guitar and melodica
    ///     flung into the echo.
    /// </summary>
    public static readonly MusicStyle Dub = Reggae with
    {
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Drums | Bass),
                Section(Verse, 8, 0.6f, Drums | Bass | Chords) with { Fill = true },
                Section(Breakdown, 8, 0.5f, Drums | Bass | Lead) with { Fill = true },
                Section(Verse, 8, 0.8f, Drums | Bass | Chords | Pad) with { Crash = true, Fill = true },
                Section(Breakdown, 4, 0.45f, Bass | Chords),
                Section(Chorus, 8, 0.8f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Outro, 8, 0.5f, Drums | Bass)
            ]
        ],
        CompingPatterns = ["..X............. / ................", "..X...X......... / ..........X....."],
        Bass = [SubBass], Lead = [Melodica], DrumReverb = 0.35f, DrumDelay = 0.22f, ReverbRoom = 0.88f,
        ReverbReturn = 0.32f, DelayFeedback = 0.68f, DelayReturn = 0.5f
    };

    /// <summary>
    ///     Ska: a fast upstroke guitar on every off-beat, a bass that runs instead of walking, a tight horn
    ///     section trading a bright unison tune and a drummer with one foot in a marching band.
    /// </summary>
    public static readonly MusicStyle Ska = new()
    {
        TempoMinimum = 140, TempoMaximum = 168, Swing = 0.15f, Humanize = 0.004f, TonicLow = 46, TonicHigh = 54,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | IV | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V | IV"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | V | i"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | I | IV | V")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Drums | Bass | Chords),
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Pad | Lead) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Pad | Lead) with { Fill = true },
                Section(Solo, 8, 0.85f, Drums | Bass | Chords | Pad | Lead, C) with { Solo = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true },
                Section(Outro, 4, 0.6f, Drums | Bass | Chords)
            ]
        ],
        Chords = [SkankGuitar], CompingPatterns = ["..X...X...X...X."], Strum = 0.004f, ChordLow = 2,
        ChordHigh = 19, ChordMaximumNotes = 3, Bass = [RoundUprightBass, ElectricBass],
        BassMode = BassLineMode.Walking, Pad = [BubbleOrgan], Lead = [Trumpet, Trombone, Saxophone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 . 1' - . 7 | 6 . 6 . 5 - . .", "1 . 3 . 5 . 6 5 | . 5 . 6 5 - . .",
                "1' . 1' 1' . 6 . 5 | 6 . 6 6 . 5 . 3", ". 3 . 3 5 - . 3 | . 2 . 2 1 - . ."
            ],
            Licks = ["1' 7 6 5 6 5 3 1 | 2 3 5 6 5 - . .", "5 . 6 . 1' . 2' . | 3' 2' 1' 6 5 - - ."],
            RangeLow = 12, RangeHigh = 29, Legato = 0.6f, CallAndResponse = 0.2f, HarmonySteps = [-2]
        },
        Kit = DrumKits.Studio, Fill = DrumFillKind.SnareRoll,
        FillPatterns = ["S:X.xxX.xxX.x.XXXX", "S:XX.XX.XX.XX.XXX.|K:X..X..X..X..X..."],
        Grooves =
        [
            new Groove(0f, "R:....X.......X...|K:....X.......X...|H:..X...X...X...X."),
            new Groove(0.75f, "K:X......x..X.....|S:....X.......X...|O:..X...X...X...X.")
        ],
        ReverbRoom = 0.5f, ReverbReturn = 0.18f, DelayBeats = 0.75f, DelayFeedback = 0.3f, DelayReturn = 0.15f,
        Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Reggaeton: the dembow beat that never changes, a dark plucked loop, a sliding sub and a half-sung
    ///     hook in a narrow range.
    /// </summary>
    public static readonly MusicStyle Reggaeton = new()
    {
        TempoMinimum = 88, TempoMaximum = 98, Humanize = 0.001f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | bVI | V"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | V | i | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "bVI | bVII | i | i")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.4f, Chords | Pad),
                Section(Verse, 8, 0.7f, Drums | Bass | Chords) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Arpeggio) with { Fill = true },
                Section(Breakdown, 4, 0.4f, Chords | Lead),
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Arpeggio, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad | Arpeggio, B),
                Section(Outro, 4, 0.5f, Drums | Chords)
            ]
        ],
        Chords = [NylonGuitar, PluckSynth],
        CompingPatterns = ["1..3..2.1..3..2.", "X..X..X.X..X..X.", "1.23..1.1.23..2."], ChordLow = 0,
        ChordHigh = 19, Bass = [Bass808, SubBass],
        BassPatterns = ["R-----R-R-----5-", "R--R--R-R--R--O-", "R-------R-----3-"], Pad = [DarkPad, WarmPad],
        Lead = [SynthLead, Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . . 5 . . 5 . 6 . 5 . 3 . . . | 5 . . 5 . . 3 . 4 . 3 . 1 . . .",
                "1' . 1' . 7 . 5 . . 5 . 6 5 . . . | 1' . 1' . 7 . 5 . . 3 . 4 3 . . .",
                "3 3 . 3 . . 4 . 5 - - . 3 . . . | 2 2 . 2 . . 3 . 1 - - . . . . .",
                "5 . 3 . 5 . 3 . 5 . 6 . 5 . . . | 4 . 2 . 4 . 2 . 4 . 5 . 3 . . ."
            ],
            RangeLow = 12, RangeHigh = 25, Legato = 0.7f, Slides = 0.15f
        },
        Arpeggio = [Bell, PluckSynth], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 2 1 3", "2 1 0 1"], Kit = DrumKits.Dembow,
        FillPatterns =
        [
            "K:X...X...........|S:...X..X.XXXXXXXX", "S:...X..X....X.XXX|L:............X.X."
        ],
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|S:...X..X....X..X."),
            new Groove(0.6f,
                "K:X...X...X...X...|S:...X..X....X..X.|H:x.x.x.x.x.x.x.x.|R:......x.......x. / " +
                "K:X...X...X...X...|S:...X..X....X..X.|H:x.x.x.x.x.x.xxx.|R:......x.......xx")
        ],
        Sidechain = 0.25f, ReverbRoom = 0.65f, ReverbReturn = 0.18f, DelayBeats = 0.75f, DelayFeedback = 0.3f,
        DelayReturn = 0.16f, Ending = EndingKind.Echo
    };
}
