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

/// <summary>Slow and soft: ambient, lo-fi, chillout and vaporwave.</summary>
public static class ChillStyles
{
    /// <summary>
    ///     Endless drifting soundscape: slow lush chords, a sub drone, wind, and bell loops of co-prime lengths
    ///     that     keep realigning into new patterns. Huge reverb, long dark echoes, no drums.
    /// </summary>
    public static readonly MusicStyle Ambient = new()
    {
        TempoMinimum = 60, TempoMaximum = 72, Humanize = 0.012f, TonicLow = 48, TonicHigh = 57,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Lydian, "Imaj7 | % | II | %"),
            new ProgressionTemplate(MusicalMode.Lydian, "Iadd9 | II | iii | II"),
            new ProgressionTemplate(MusicalMode.Ionian, "Iadd9 | % | IVmaj7 | %"),
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | iii7 | IVmaj7 | iii7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | % | bVImaj7 | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | IV | i9 | IV")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.25f, Pad | Bass | Texture),
                Section(Drift, 16, 0.5f, Pad | Bass | Arpeggio | Texture | Chords),
                Section(Drift, 16, 0.75f, Pad | Bass | Arpeggio | Chords | Texture, B),
                Section(Drift, 16, 0.55f, Pad | Arpeggio | Texture),
                Section(Outro, 8, 0.2f, Pad | Texture)
            ],
            [
                Section(Intro, 8, 0.3f, Pad | Arpeggio | Texture),
                Section(Drift, 16, 0.6f, Pad | Bass | Arpeggio | Texture, B),
                Section(Drift, 24, 0.7f, Pad | Bass | Arpeggio | Chords | Texture),
                Section(Outro, 8, 0.25f, Pad | Arpeggio | Texture, B)
            ]
        ],
        Chords = [FeltPiano], CompingPatterns = ["1-------3-------", "2-----1-----3---", "1---2---3-------"],
        ChordLow = 0, ChordHigh = 19, Bass = [SubDrone], BassMode = BassLineMode.Drone,
        Pad = [WarmPad, GlassPad, DarkPad], Arpeggio = [FeltPiano, Bell, Vibes, Kalimba],
        ArpeggioMode = ArpeggioMode.BellLoops, ReverbRoom = 0.93f, ReverbDamp = 0.3f, ReverbReturn = 0.6f,
        DelayBeats = 1.5f, DelayFeedback = 0.5f, DelayTone = 2500, DelayReturn = 0.4f, MasterTrimDecibels = 2f
    };

    /// <summary>
    ///     Lo-fi hip-hop: jazzy ninth chords on a worn electric piano, a lazy swung beat with a late snare, a
    ///     round bass, vinyl crackle and tape wobble, and a small tune that leaves plenty of room.
    /// </summary>
    public static readonly MusicStyle LoFi = new()
    {
        TempoMinimum = 72, TempoMaximum = 88, Swing = 0.5f, SwingPairTicks = 6, Humanize = 0.01f,
        SnareDelay = 0.02f, TonicLow = 48, TonicHigh = 56, ExtensionChance = 1f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "IVmaj7 | iii7 | ii7 | Imaj7"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii9 | V9 | Imaj9 | vi9"),
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | vi7 | ii7 | V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "IVmaj7 | V | iii7 | vi7"),
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | IV9 | i9 | IV9"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | iv9 | bVImaj7 | V7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i7 | iv7 | bVIImaj7 | bIIImaj7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.3f, Chords | Pad),
                Section(Verse, 8, 0.65f, Drums | Bass | Chords | Lead),
                Section(Chorus, 8, 0.75f, Drums | Bass | Chords | Lead | Pad, B) with { Fill = true },
                Section(Verse, 8, 0.65f, Drums | Bass | Chords),
                Section(Chorus, 8, 0.8f, Drums | Bass | Chords | Lead | Pad, B) with { Fill = true },
                Section(Outro, 4, 0.3f, Chords | Pad)
            ]
        ],
        Chords = [ElectricPiano, FeltPiano, GrandPiano],
        CompingPatterns =
        [
            "X-----..x---.... / X-----..x-..x-..", "X--.x---....x-..", "1.2.3.4.X---.... / 1.2.3.4.X-..x-.."
        ],
        ChordLow = -2, ChordHigh = 16, Bass = [SubBass, UprightBass],
        BassPatterns = ["R-....R.5--..... / R-....R.O--.5...", "R--..5..R-......", "R-....5-..R-3-5-"], Pad = [],
        Lead = [CleanGuitar, Vibes, Kalimba, FeltPiano],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - . . 6 - 5 . 3 - . . . . . . | . . 5 . 6 - 1' . 6 - - - . . . .",
                ". . 3 . 5 . 6 . 9 - - . 1' - . . | . . . . 6 . 5 . 3 - - - . . . .",
                "1' - 7 . 5 - . . . . 3 . 5 - . . | 6 - 5 . 3 - - - . . . . . . . ."
            ],
            RangeLow = 12, RangeHigh = 28, Legato = 0.9f, Slides = 0.12f, CallAndResponse = 0.5f
        },
        Kit = DrumKits.LoFi, Fill = DrumFillKind.None, FillPatterns = ["K:X......x..X.....|S:....X.......X.oo"],
        Grooves =
        [
            new Groove(0f, "H:x.x.x.x.x.x.x.x.|K:X.........x....."),
            new Groove(0.45f,
                "K:X......x..X.....|S:....X.......X...|H:x.x.x.xox.x.x.x. / K:X.x....x..X.....|" +
                "S:....X.......X..o|H:x.x.x.x.x.x.x.xo")
        ],
        LoFi = true, LoFiCutoff = 4500, Sidechain = 0.15f, ReverbRoom = 0.5f, ReverbReturn = 0.22f,
        DelayBeats = 0.75f, DelayFeedback = 0.35f, DelayTone = 2500, DelayReturn = 0.3f,
        Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Beach-bar chillout: a gentle downtempo beat with shakers and congas, warm pads, a nylon guitar or
    ///     electric piano figure and an unhurried flute or saxophone.
    /// </summary>
    public static readonly MusicStyle Chillout = new()
    {
        TempoMinimum = 88, TempoMaximum = 100, Swing = 0.2f, SwingPairTicks = 6, Humanize = 0.006f,
        TonicLow = 47, TonicHigh = 55, ExtensionChance = 0.85f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | IVmaj7 | Imaj7 | IVmaj7"),
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | IV9 | i9 | bVIImaj7"),
            new ProgressionTemplate(MusicalMode.Lydian, "Imaj7 | II | iii7 | II"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | bVImaj7 | bIIImaj7 | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.3f, Pad | Chords | Texture),
                Section(Verse, 8, 0.55f, Drums | Bass | Chords | Pad),
                Section(Chorus, 8, 0.75f, Drums | Bass | Chords | Pad | Lead, B) with { Fill = true },
                Section(Breakdown, 8, 0.35f, Pad | Lead | Arpeggio | Texture, C),
                Section(Chorus, 8, 0.8f, Drums | Bass | Chords | Pad | Lead | Arpeggio, B) with { Crash = true },
                Section(Outro, 8, 0.3f, Pad | Chords | Texture)
            ]
        ],
        Chords = [ElectricPiano, NylonGuitar],
        CompingPatterns = ["1.2.3.4.3.2.1.2.", "1..2..3.4..3..2.", "X--...X-....X--."], Strum = 0.008f,
        ChordLow = 0, ChordHigh = 17, Bass = [SubBass], BassPatterns = ["R-----R-..5-O---", "R---..R-R---..5-"],
        Pad = [WarmPad, GlassPad], Lead = [BreathyFlute, Saxophone, Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - - 6 - 1' - | 7 - - 5 - - . .", "3' - - 2' 1' - - - | 6 - 1' - 5 - - -",
                ". 5 6 1' 2' - - - | . 1' 6 5 6 - - -"
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.96f, Ornaments = 0.1f, Slides = 0.25f, CallAndResponse = 0.3f
        },
        Arpeggio = [Kalimba, Marimba], ArpeggioMode = ArpeggioMode.UpDown, ArpeggioStepTicks = 6,
        Kit = DrumKits.LoFi, Fill = DrumFillKind.None,
        Grooves =
        [
            new Groove(0f, "K:X.........X.....|Z:x.xxx.xxx.xxx.xx"),
            new Groove(0.5f,
                "K:X.........X.....|S:....X.......X...|Z:x.xxx.xxx.xxx.xx|G:......x..x....x. / " +
                "K:X..x......X.....|S:....X.......X...|Z:x.xxx.xxx.xxx.xx|N:......x.......x.|" +
                "G:.........x.x....")
        ],
        Sidechain = 0.1f, ReverbRoom = 0.82f, ReverbReturn = 0.35f, DelayBeats = 0.75f, DelayFeedback = 0.45f,
        DelayTone = 2800, DelayReturn = 0.35f, Ending = EndingKind.Echo, MasterTrimDecibels = 1f
    };

    /// <summary>
    ///     Vaporwave: a slowed-down, detuned eighties ballad echoing through an empty mall, all seventh chords,
    ///     gated snare, slap-back and sleepy saxophone.
    /// </summary>
    public static readonly MusicStyle Vaporwave = new()
    {
        TempoMinimum = 60, TempoMaximum = 74, Swing = 0.15f, SwingPairTicks = 6, Humanize = 0.004f,
        TonicLow = 46, TonicHigh = 53, ExtensionChance = 1f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "IVmaj7 | iii7 | vi7 | Imaj7"),
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | vi9 | ii9 | V9"),
            new ProgressionTemplate(MusicalMode.Ionian, "IVmaj7 | V | iii7 | vi7"),
            new ProgressionTemplate(MusicalMode.Lydian, "Imaj7 | II | Imaj7 | II")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.3f, Chords | Pad | Texture),
                Section(Verse, 8, 0.6f, Drums | Bass | Chords | Pad | Lead),
                Section(Chorus, 8, 0.75f, Drums | Bass | Chords | Pad | Lead, B) with { Fill = true },
                Section(Breakdown, 8, 0.35f, Chords | Pad | Texture, C),
                Section(Chorus, 8, 0.8f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true },
                Section(Outro, 4, 0.3f, Pad | Texture)
            ]
        ],
        Chords = [ElectricPiano], CompingPatterns = ["X-------X-------", "X-----x---X-----", "X---------------"],
        ChordLow = 0, ChordHigh = 17, Bass = [ElectricBass],
        BassPatterns = ["R-----R-..R-5-O-", "R--R----O--7--5-"], Pad = [WarmPad, GlassPad],
        Lead = [Saxophone, SynthLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - - 7 - 1' - | 3' - - 2' 1' - - -", "3' - 2' 1' 7 - - - | 6 - 5 - 3 - - -",
                ". 5 - 6 1' - - - | . 7 - 5 6 - - -"
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.98f, Slides = 0.45f
        },
        Kit = DrumKits.Retro, Fill = DrumFillKind.None,
        Grooves =
        [
            new Groove(0f, "K:X.......X.......|S:....X.......X...|H:x.x.x.x.x.x.x.x."),
            new Groove(0.7f, "K:X.......X.X.....|S:....X.......X...|H:x.x.x.x.x.x.x.x.|T:....x.......x...")
        ],
        DrumReverb = 0.3f, LoFi = true, LoFiCutoff = 4500, ReverbRoom = 0.9f, ReverbReturn = 0.4f,
        DelayBeats = 1f, DelayFeedback = 0.45f, DelayTone = 2200, DelayReturn = 0.3f, Ending = EndingKind.Echo,
        MasterTrimDecibels = 1f
    };
}
