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

/// <summary>Machine music: techno, electro and hard dance.</summary>
public static class TechnoStyles
{
    /// <summary>
    ///     Techno with a squelching 303 acid line whose filter is constantly "tweaked", offbeat rumble bass
    ///     pumping     against the kick, dub-chord stabs into a long echo, and the full DJ arc: filtered intro,
    ///     breakdown,     noise-riser build, a beat of silence, the drop.
    /// </summary>
    public static readonly MusicStyle Techno = new()
    {
        TempoMinimum = 122, TempoMaximum = 130, Humanize = 0f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | % | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | %"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i | % | IV | %")
        ],
        Forms =
        [
            [
                Section(Intro, 16, 0.4f, Drums | Bass),
                Section(Verse, 16, 0.7f, Drums | Bass | Lead) with { Fill = true },
                Section(Breakdown, 8, 0.3f, Pad | Lead | Arpeggio, B),
                Section(Build, 8, 0.6f, Drums | Lead | Pad, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Lead | Chords) with { Crash = true, Fill = true },
                Section(Outro, 8, 0.4f, Drums | Bass)
            ]
        ],
        Chords = [DubStab],
        CompingPatterns =
        [
            "...x......x..... / / / ...x......x..x..", "......X......... / ......X.....x...", "...X.......x...."
        ],
        ChordLow = 0, ChordHigh = 17, ChordMaximumNotes = 3, Bass = [SubBass],
        BassPatterns = ["..R...R...R...R.", "..R.R.R...R.R.R.", "..RR..RR..RR..RR"], Pad = [DarkPad],
        Lead = [AcidBass], AcidLead = true, Arpeggio = [PluckSynth], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 2 1 3", "0 1 2 3 2 1", "0 3 1 2"], Kit = DrumKits.Techno,
        Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|H:..x...x...x...x."),
            new Groove(0.6f, "K:X...X...X...X...|C:....X.......X...|H:x.x.x.x.x.x.x.x.|O:..X...X...X...X."),
            new Groove(0.9f,
                "K:X...X...X...X...|C:....X.......X...|H:ooxoooxoooxoooxo|O:..X...X...X...X.|" +
                "R:...x..x....x.x..|Y:x.x.x.x.x.x.x.x. / / / K:X...X...X...X.X.|C:....X.......X..x|" +
                "H:ooxoooxoooxoooxo|O:..X...X...X...X.|R:...x..x.x..x.x.x|Y:x.x.x.x.x.x.x.x.")
        ],
        Sidechain = 0.55f, FilterSweeps = true, ReverbRoom = 0.75f, ReverbReturn = 0.18f, DelayBeats = 0.75f,
        DelayFeedback = 0.45f, DelayTone = 3000, DelayReturn = 0.3f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Berlin dub techno: no acid line, just minor chord stabs dissolving into a long tape echo over a
    ///     round, steady kick.
    /// </summary>
    public static readonly MusicStyle DubTechno = Techno with
    {
        TempoMinimum = 118, TempoMaximum = 124,
        Forms =
        [
            [
                Section(Intro, 16, 0.35f, Drums | Pad | Texture),
                Section(Verse, 16, 0.6f, Drums | Bass | Chords | Pad) with { Fill = true },
                Section(Breakdown, 8, 0.3f, Chords | Pad | Texture, B),
                Section(Drop, 16, 0.9f, Drums | Bass | Chords | Pad | Texture, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Verse, 16, 0.7f, Drums | Bass | Chords) with { Fill = true },
                Section(Outro, 8, 0.4f, Drums | Chords | Texture)
            ]
        ],
        Chords = [DubStab],
        CompingPatterns =
        [
            "..X.....x....... / ..X...........x.", "...X..x......... / ...X..x...x.....", "......X..x......"
        ],
        BassPatterns = ["R.....R...R..... / R.....R.....5...", "..R...R.....R..."], Lead = [], AcidLead = false,
        Arpeggio = [], ArpeggioMode = ArpeggioMode.None, ReverbRoom = 0.9f, ReverbReturn = 0.3f,
        DelayBeats = 0.75f, DelayFeedback = 0.68f, DelayTone = 1800, DelayReturn = 0.6f
    };

    /// <summary>
    ///     Miami and Detroit electro: the syncopated 808 kick pattern, cowbell, a robotic sequenced bass and
    ///     icy chip and vocoder-like leads.
    /// </summary>
    public static readonly MusicStyle Electro = new()
    {
        TempoMinimum = 118, TempoMaximum = 130, Swing = 0f, SwingPairTicks = 6, Humanize = 0f, TonicLow = 45,
        TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | % | IV7 | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVII | bVI"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | bII | i | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.45f, Drums | Bass),
                Section(Verse, 16, 0.7f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Breakdown, 8, 0.4f, Drums | Arpeggio | Pad, B),
                Section(Chorus, 16, 0.95f, Drums | Bass | Chords | Lead | Arpeggio, B) with
                {
                    Crash = true, Fill = true
                },
                Section(Outro, 8, 0.45f, Drums | Bass)
            ]
        ],
        Chords = [Clavinet, DubStab], CompingPatterns = ["..X...X...X...X.", "....X..x.X......"],
        ChordMaximumNotes = 3, Bass = [RollingBass, SawBass],
        BassPatterns =
        [
            "R..R..R...R.R... / R..R..R...R.O.7.", "R.R...O.R..R.5.. / R.R...O.R..R.7.O", "R..RR..R..R.R.O."
        ],
        Pad = [GlassPad], Lead = [SynthLead, ChipLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 . 1 7, 1 . 3 . 4 . 3 . 1 . . . | 1 . 1 7, 1 . 5 . 4 . 3 . 7, . . .",
                "5 . . 5 . . 4 . 5 . 7 . 5 . . . | 5 . . 5 . . 4 . 3 . 1 . . . . .",
                "1' . 7 . 5 . 4 . 3 . 4 . 5 . . . | 1' . 7 . 5 . 4 . 3 . 1 . . . . .",
                "1 . . . 1 . . 3 . . 1 . 4 . . . | 3 . . . 3 . . 1 . . 7, . 1 . . ."
            ],
            RangeLow = 12, RangeHigh = 26, Legato = 0.6f
        },
        Arpeggio = [PluckSynth], ArpeggioMode = ArpeggioMode.Up, Kit = DrumKits.Techno,
        Fill = DrumFillKind.TomRun,
        FillPatterns =
        [
            "K:X.....X.........|C:....X...x.x.xxxx|W:x.xxx.x.........",
            "K:X..X..X.........|U:........xx......|M:..........xx....|L:............xxxx"
        ],
        Grooves =
        [
            new Groove(0f, "K:X.....X.........|C:....X.......X...|H:x.x.x.x.x.x.x.x."),
            new Groove(0.7f,
                "K:X.....X...X.....|C:....X.......X...|H:xxxxxxxxxxxxxxxx|W:..x..x..x..x.x..|" +
                "O:..............x. / K:X..X..X...X..X..|C:....X.......X...|H:xxxxxxxxxxxxxxxx|" +
                "W:..x..x..x..x.x..|O:......x.........")
        ],
        Sidechain = 0.2f, FilterSweeps = true, ReverbRoom = 0.6f, ReverbReturn = 0.18f, DelayBeats = 0.5f,
        DelayFeedback = 0.35f, DelayReturn = 0.25f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Hardstyle: a distorted kick that is the bass line, reverse bass on the off-beats, and a euphoric
    ///     screaming lead over minor chords.
    /// </summary>
    public static readonly MusicStyle Hardstyle = new()
    {
        TempoMinimum = 148, TempoMaximum = 156, Humanize = 0f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "bVI | bVII | i | bIII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVI"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bIII | bVII | iv")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.5f, Drums),
                Section(Verse, 16, 0.8f, Drums | Bass) with { Fill = true },
                Section(Breakdown, 16, 0.35f, Pad | Lead | Chords, B),
                Section(Build, 8, 0.7f, Drums | Pad | Lead | Arpeggio, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Lead | Chords, B) with { Crash = true, Fill = true },
                Section(Drop, 16, 1f, Drums | Bass | Lead | Chords | Arpeggio, B) with { Crash = true },
                Section(Outro, 8, 0.5f, Drums)
            ]
        ],
        Chords = [Supersaw], CompingPatterns = ["X--X--X-X--X--X-", "X-------X--X--X-", "X--X--X---X-X---"],
        ChordLow = 0, ChordHigh = 19, Bass = [RollingBass, DistortedSub],
        BassPatterns = ["..R...R...R...R.", ".RR..RR..RR..RR.", "..R...R...R..RR."], Pad = [Strings, WarmPad],
        Lead = [HardLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' - - 1' - - 1' - b7 - - 5 - - 5 - | 6 - - 6 - - 6 - 5 - - 4 - - 5 -",
                "5 - 5 - 1' - 2' - 3' - - 2' - - 1' - | 5 - 5 - 1' - 2' - 7 - - - - - - -",
                "3' - - 2' - - 1' - 2' - - 1' - - 7 - | 1' - - 5 - - 3 - 5 - - - - - - -",
                "5 - 3' - - 2' - 3' - 2' - 1' - - 7 - | 5 - 3' - - 2' - 4' - 3' - 2' - - - -"
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.9f
        },
        Arpeggio = [Supersaw], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 2 1 3 2 4 3 5", "0 1 2 3"], Kit = DrumKits.Hard, Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X..."),
            new Groove(0.6f,
                "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X. / / / K:X...X...X...X.XX|" +
                "C:....X.......X...|O:..X...X...X.....")
        ],
        Sidechain = 0.75f, FilterSweeps = true, ReverbRoom = 0.88f, ReverbReturn = 0.25f, DelayBeats = 0.75f,
        DelayFeedback = 0.35f, DelayReturn = 0.22f, Ending = EndingKind.Echo
    };
}
