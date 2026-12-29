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

/// <summary>Yesterday tomorrow: synthwave and chiptune.</summary>
public static class RetroStyles
{
    /// <summary>
    ///     Synthwave: pulsing sixteenth-note synth bass, gated snare, glassy pads, an endless arpeggio and a
    ///     neon lead line.
    /// </summary>
    public static readonly MusicStyle Synthwave = new()
    {
        TempoMinimum = 92, TempoMaximum = 116, Humanize = 0f, TonicLow = 48, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "bVI | bVII | i | i"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bIII | bVII | iv"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi | IV | I | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | IV")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.3f, Pad | Arpeggio),
                Section(Verse, 8, 0.6f, Drums | Bass | Pad | Arpeggio) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Pad | Arpeggio | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.65f, Drums | Bass | Pad | Arpeggio | Lead) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Pad | Arpeggio | Lead, B) with { Crash = true },
                Section(Breakdown, 8, 0.4f, Pad | Lead | Arpeggio, C) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Pad | Arpeggio | Lead, B) with { Crash = true, KeyShift = 2 },
                Section(Outro, 8, 0.3f, Pad | Arpeggio) with { KeyShift = 2 }
            ]
        ],
        ChordLow = 0, ChordHigh = 16, Bass = [SawBass],
        BassPatterns = ["RRRRRRRRRRRRRRRR", "R.RRR.RRR.RRR.RR", "..RR..RR..RR..RR"], Pad = [WarmPad, GlassPad],
        Lead = [SynthLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' - - - 7 - 5 - | 3' - - - 2' - - -", "5 - 1' - 2' - 3' - | 2' - 1' - 7 - - -",
                "3' - - 2' 1' - 7 - | 5 - - - - - . .", "5' - - - 3' - 2' - | 1' - 2' - 7 - - -"
            ],
            RangeLow = 12, RangeHigh = 33, Legato = 0.96f, Slides = 0.2f
        },
        Arpeggio = [PluckSynth], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 1 2 3 4 3 2 1", "0 2 1 3 2 4 3 5", "0 1 2 3"], Kit = DrumKits.Retro,
        Fill = DrumFillKind.TomRun,
        Grooves =
        [
            new Groove(0f, "K:X.......X.......|S:....X.......X...|H:x.x.x.x.x.x.x.x."),
            new Groove(0.85f, "K:X.......X.X.....|S:....X.......X...|H:x.x.x.x.x.x.x.x.|O:..............x.")
        ],
        DrumReverb = 0.35f, Sidechain = 0.3f, FilterSweeps = true, ReverbRoom = 0.88f, ReverbReturn = 0.35f,
        DelayBeats = 0.75f, DelayFeedback = 0.4f, DelayTone = 4000, DelayReturn = 0.3f, Ending = EndingKind.Echo,
        MasterTrimDecibels = 1f
    };

    /// <summary>
    ///     Chiptune: an 8-bit console in full flight. Pulse-wave lead with vibrato, square arpeggios, triangle
    ///     bass and     a noise-channel drum kit, all through a bitcrusher.
    /// </summary>
    public static readonly MusicStyle Chiptune = new()
    {
        TempoMinimum = 132, TempoMaximum = 160, Humanize = 0f, TonicLow = 48, TonicHigh = 57,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | IV"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V | I"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bVII | i"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi | IV | V | I"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I | bVII | IV | I")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Arpeggio | Bass),
                Section(Verse, 8, 0.75f, Drums | Bass | Lead | Arpeggio) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Lead | Arpeggio | Chords, B) with
                {
                    Crash = true, Fill = true
                },
                Section(Verse, 8, 0.75f, Drums | Bass | Lead | Arpeggio) with { Fill = true },
                Section(Bridge, 8, 0.6f, Drums | Bass | Lead, C) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Lead | Arpeggio | Chords, B) with { Crash = true, KeyShift = 1 },
                Section(Outro, 4, 0.5f, Arpeggio | Bass) with { KeyShift = 1 }
            ]
        ],
        Chords = [ChipSquare], CompingPatterns = ["X...X...X...X...", "..X...X...X...X."], ChordMaximumNotes = 3,
        Bass = [ChipBass], BassPatterns = ["R.O.R.O.R.O.R.O.", "R.R.O.R.5.5.O.5.", "R..R..O.R..R..5."],
        Lead = [ChipLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' . 5 . 3 . 5 . 1' . 3' . 2' . 1' . | 7 . 5 . 2 . 5 . 7 . 2' . 1' - - .",
                "5 5 . 5 . 3 5 . 1' - . . 5 - . . | 6 6 . 6 . 5 6 . 7 - . . 1' - . .",
                "3' 2' 1' 2' 3' . 3' . 2' 1' 7 1' 2' . 2' . | 1' 7 6 7 1' . 5 . 6 . 7 . 1' - - .",
                "1 3 5 1' 5 3 1 3 4 6 1' 4' 1' 6 4 6 | 5 7 2' 5' 2' 7 5 7 1' . 1' . 1' - . ."
            ],
            RangeLow = 12, RangeHigh = 34, Legato = 0.8f
        },
        Arpeggio = [ChipSquare], ArpeggioMode = ArpeggioMode.Up, ArpeggioStepTicks = 2, Kit = DrumKits.Chip,
        Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X.......X.......|S:....X.......X...|H:x.x.x.x.x.x.x.x."),
            new Groove(0.85f, "K:X.....X.X.......|S:....X.......X..x|H:xxxxxxxxxxxxxxxx")
        ],
        DrumReverb = 0.02f, CrushBits = 7, ReverbRoom = 0.3f, ReverbReturn = 0.08f, DelayBeats = 0.75f,
        DelayFeedback = 0.3f, DelayReturn = 0.15f, Ending = EndingKind.Stinger
    };
}
