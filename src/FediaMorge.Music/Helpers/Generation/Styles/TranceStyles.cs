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

/// <summary>Long builds and big rooms: trance, psytrance and future bass.</summary>
public static class TranceStyles
{
    /// <summary>
    ///     Uplifting trance: rolling offbeat bass, a gated sixteenth supersaw arpeggio, a long breakdown with
    ///     strings     and a soaring lead, a riser into a euphoric drop where everything returns at once, a key
    ///     change at the end.
    /// </summary>
    public static readonly MusicStyle Trance = new()
    {
        TempoMinimum = 132, TempoMaximum = 140, Humanize = 0f, TonicLow = 47, TonicHigh = 54,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "bVI | bVII | i | i"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi | IV | I | V")
        ],
        Forms =
        [
            [
                Section(Intro, 16, 0.45f, Drums | Bass),
                Section(Verse, 16, 0.75f, Drums | Bass | Arpeggio) with { Fill = true },
                Section(Breakdown, 16, 0.35f, Pad | Lead | Chords, B),
                Section(Build, 8, 0.65f, Drums | Arpeggio | Pad | Lead, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Arpeggio | Lead | Pad | Chords, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Drop, 8, 1f, Drums | Bass | Arpeggio | Lead | Pad | Chords, B)
                    with
                    {
                        Crash = true, KeyShift = 2
                    },
                Section(Outro, 8, 0.45f, Drums | Bass) with { KeyShift = 2 }
            ]
        ],
        Chords = [Supersaw], CompingPatterns = ["X.XX.XX.X.XX.XX.", "X--X--X-X--X--X-", "X.X.X.XX.X.X.X.X"],
        ChordLow = 0, ChordHigh = 19, Bass = [RollingBass, SawBass],
        BassPatterns = [".RRR.RRR.RRR.RRR", "..R...R...R...R.", ".R.R.R.R.R.R.R.R"], Pad = [Strings, WarmPad],
        Lead = [SynthLead, HardLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5' - - 5' - - 5' - 6' - - 5' - - 3' - | 2' - - 2' - - 3' - 1' - - 7 - - 5 -",
                "1' - 5 - 1' - 2' - 3' - - 2' - - 1' - | 7 - 5 - 7 - 1' - 2' - - - - - - -",
                "3' - - - - - 2' - 1' - - - 7 - 1' - | 5 - - - - - 6 - 7 - - - - - - -",
                "5 - 1' - 3' - 5' - - - 4' - 3' - 2' - | 3' - 2' - 1' - 7 - - - 1' - 2' - - -"
            ],
            RangeLow = 12, RangeHigh = 33, Legato = 0.95f
        },
        Arpeggio = [PluckSynth, Supersaw], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 1 2 3 4 3 2 1", "0 2 4 2 1 3 5 3", "0 4 2 4 1 4 2 4"], Kit = DrumKits.Techno,
        Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|O:..x...x...x...x."),
            new Groove(0.6f, "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.|H:x.x.x.x.x.x.x.x."),
            new Groove(0.9f,
                "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.|H:xxxxxxxxxxxxxxxx|Y:x.x.x.x.x.x.x.x.")
        ],
        Sidechain = 0.5f, FilterSweeps = true, ReverbRoom = 0.9f, ReverbReturn = 0.3f, DelayBeats = 0.75f,
        DelayFeedback = 0.45f, DelayReturn = 0.3f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Psytrance: a relentless kick with a galloping bass on the three sixteenths after it, a phrygian acid
    ///     line     twisting over the top, glassy sequences, long tension builds.
    /// </summary>
    public static readonly MusicStyle Psytrance = new()
    {
        TempoMinimum = 140, TempoMaximum = 146, Humanize = 0f, TonicLow = 45, TonicHigh = 51,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | % | %"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | %"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I | % | bII | %"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | % | bVI | V")
        ],
        Forms =
        [
            [
                Section(Intro, 16, 0.5f, Drums | Bass),
                Section(Verse, 16, 0.8f, Drums | Bass | Lead) with { Fill = true },
                Section(Breakdown, 8, 0.35f, Pad | Arpeggio | Texture, B),
                Section(Build, 8, 0.7f, Drums | Arpeggio | Lead, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Lead | Arpeggio) with { Crash = true, Fill = true },
                Section(Outro, 8, 0.5f, Drums | Bass)
            ]
        ],
        Bass = [RollingBass], BassPatterns = [".RRR.RRR.RRR.RRR", ".RR..RR..RR..RRR"], Pad = [DarkPad],
        Lead = [AcidBass], AcidLead = true, Arpeggio = [PluckSynth, Bell], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 3 1 3 2 3 1 3", "0 1 2 1", "0 0 3 0 0 4 0 3"], Kit = DrumKits.Techno,
        Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|O:..x...x...x...x."),
            new Groove(0.7f, "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.|H:xxxxxxxxxxxxxxxx")
        ],
        Sidechain = 0.6f, FilterSweeps = true, ReverbRoom = 0.8f, ReverbReturn = 0.2f, DelayBeats = 0.75f,
        DelayFeedback = 0.5f, DelayReturn = 0.3f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Future bass: bright supersaw seventh and ninth chords that surge in dotted rhythms around the kick,
    ///     chopped vocal hooks, sparkling plucks and half-time trap drums.
    /// </summary>
    public static readonly MusicStyle FutureBass = new()
    {
        TempoMinimum = 140, TempoMaximum = 160, Humanize = 0f, TonicLow = 50, TonicHigh = 57,
        ExtensionChance = 0.9f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "IVmaj7 | V | iii7 | vi9"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi9 | IVmaj7 | Iadd9 | V"),
            new ProgressionTemplate(MusicalMode.Aeolian, "bVImaj7 | bVII | i9 | i9"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii9 | IVmaj7 | vi9 | V")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.35f, Pad | Lead | Chords),
                Section(Verse, 8, 0.6f, Drums | Pad | Lead | Bass) with { Fill = true },
                Section(Build, 8, 0.7f, Drums | Chords | Arpeggio | Lead, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Lead | Arpeggio, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Breakdown, 8, 0.4f, Pad | Lead | Chords),
                Section(Build, 4, 0.7f, Drums | Chords | Arpeggio, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Crash = true },
                Section(Outro, 4, 0.35f, Pad | Chords)
            ]
        ],
        Chords = [Supersaw],
        CompingPatterns =
        [
            "X--X--X---X--X-- / X--X--X-X-X-X-X-", "X-X--X-X--X-X--- / X-X--X-X-XXX----", "X--X--X--X--X-X-"
        ],
        ChordLow = 2, ChordHigh = 22, ChordMaximumNotes = 5, Bass = [SubBass],
        BassPatterns = ["R--R--R---R--R--", "R-----R---R-O---"], Pad = [GlassPad], Lead = [Voice, SynthLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 . 6 5 . 3 . . 5 . 6 . 5 . | 1' . 1' . 2' 1' . 5 . . 6 - - - . .",
                "3' . . 2' . . 1' . 5 . . 6 . . 1' . | 3' . . 2' . . 5' . 3' - - - . . . .",
                ". 5 . 5 6 . 1' . . 2' . 1' 6 . 5 . | . 5 . 5 6 . 3' . . 2' . 1' - - . .",
                "1' 5 . 1' 5 . 1' . 2' . 3' . . . . . | 1' 5 . 1' 5 . 6 . 5 . . . . . . ."
            ],
            RangeLow = 14, RangeHigh = 31, Legato = 0.7f, Slides = 0.25f
        },
        Arpeggio = [PluckSynth], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 2 4 2", "0 1 2 4 2 1"], Kit = DrumKits.Trap, Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X.........X.....|F:........X.......|H:x.x.x.x.x.x.x.x."),
            new Groove(0.85f,
                "K:X.....X...X.....|C:........X.......|S:........X......o|H:x.x.x.x.x.x.xxxx|" +
                "O:..............x. / K:X.....X...X..X..|C:........X.......|S:........X...o..o|" +
                "H:x.xxx.x.x.x.x.x.")
        ],
        Sidechain = 0.55f, FilterSweeps = true, ReverbRoom = 0.85f, ReverbReturn = 0.28f, DelayBeats = 0.75f,
        DelayFeedback = 0.4f, DelayReturn = 0.25f, Ending = EndingKind.Echo
    };
}
