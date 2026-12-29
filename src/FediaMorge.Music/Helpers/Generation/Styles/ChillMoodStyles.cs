// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;
using static FediaMorge.Music.Enums.ArrangementLayers;
using static FediaMorge.Music.Enums.SectionSlot;
using static FediaMorge.Music.Enums.SongSectionKind;
using static FediaMorge.Music.Helpers.Generation.Instruments.InstrumentLibrary;
using static FediaMorge.Music.Helpers.Generation.Styles.StyleSections;

namespace FediaMorge.Music.Helpers.Generation.Styles;

/// <summary>Barely there: meditation and solo piano.</summary>
public static class ChillMoodStyles
{
    /// <summary>
    ///     Meditation: singing bowls and a drone breathing beneath a slowly turning pentatonic loop, no beat at
    ///     all,     a long and very dark reverb.
    /// </summary>
    public static readonly MusicStyle Meditation = new()
    {
        TempoMinimum = 50, TempoMaximum = 60, Humanize = 0.015f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.MajorPentatonic, "I | % | % | %"),
            new ProgressionTemplate(MusicalMode.MinorPentatonic, "i | % | % | %"),
            new ProgressionTemplate(MusicalMode.Lydian, "Iadd9 | % | II | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | % | IV | %")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.2f, Bass | Texture),
                Section(Drift, 16, 0.45f, Bass | Pad | Arpeggio | Texture),
                Section(Drift, 16, 0.6f, Bass | Pad | Arpeggio | Lead | Texture, B),
                Section(Drift, 16, 0.45f, Bass | Pad | Arpeggio | Texture),
                Section(Outro, 8, 0.2f, Bass | Texture)
            ]
        ],
        Bass = [SubDrone], BassMode = BassLineMode.Drone, Pad = [WarmPad, Choir],
        Lead = [BreathyFlute, Harmonium],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 - - - - - 5 - | 4 - - - - - . .", "5 - - 6 5 - - - | 3 - - - - - . .",
                "1' - - - 6 - - - | 5 - - - - - . ."
            ],
            RangeLow = 12, RangeHigh = 25, Legato = 1f, Ornaments = 0.2f, Slides = 0.4f, CallAndResponse = 0.6f
        },
        Arpeggio = [SingingBowl, Bell], ArpeggioMode = ArpeggioMode.BellLoops, ReverbRoom = 0.95f,
        ReverbDamp = 0.5f, ReverbReturn = 0.65f, DelayBeats = 2f, DelayFeedback = 0.5f, DelayTone = 2000,
        DelayReturn = 0.35f, MasterTrimDecibels = 3f
    };

    /// <summary>
    ///     A Romantic nocturne for solo piano: wide broken chords in the left hand under a long, ornamented
    ///     singing line, with rubato between them.
    /// </summary>
    public static readonly MusicStyle PianoNocturne = new()
    {
        TempoMinimum = 58, TempoMaximum = 74, Humanize = 0.012f, TonicLow = 45, TonicHigh = 54,
        ExtensionChance = 0.4f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | bVII | bIII | bVI | iiø7 | V7 | i"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | ii | V | I | IV | ii | V7"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | bVI | iv | V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | iii7 | vi7 | IVmaj7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.3f, Chords),
                Section(Verse, 8, 0.5f, Chords | Lead),
                Section(Verse, 8, 0.6f, Chords | Lead, B),
                Section(Bridge, 8, 0.75f, Chords | Lead, C),
                Section(Verse, 8, 0.55f, Chords | Lead),
                Section(Outro, 4, 0.25f, Chords)
            ]
        ],
        Chords = [GrandPiano], CompingPatterns = ["B.5.1.2.3.2.1.5.", "B.1.2.3.2.1.B.2.", "B.5.2.3.2.5.1.2."],
        ChordLow = -14, ChordHigh = 12, ChordMaximumNotes = 3, Lead = [GrandPiano],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 3' - - 2' 1' - | 7 - 6 5 - - . .", "1' - - 7 1' 2' 5 - | 6 - - 5 3 - - -",
                "3' - - - 2' - 1' 7 | 1' - - 5 6 - 5 -", ". 5 6 7 1' - 3' - | 2' - - 1' 7 - - -"
            ],
            RangeLow = 14, RangeHigh = 33, Legato = 1f, Ornaments = 0.35f
        },
        ReverbRoom = 0.8f, ReverbDamp = 0.55f, ReverbReturn = 0.35f, DelayReturn = 0f, MasterTrimDecibels = 2f
    };

    /// <summary>
    ///     Modern minimal piano: a soft felt instrument, one small repeating figure and a melody of a few held
    ///     notes.
    /// </summary>
    public static readonly MusicStyle MinimalPiano = PianoNocturne with
    {
        TempoMinimum = 66, TempoMaximum = 84, Humanize = 0.008f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | bIII | bVII"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi | IV | I | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | iii | vi | IV")
        ],
        Chords = [FeltPiano], CompingPatterns = ["1232123212321232", "B123B123B132B132", "1323132313231323"],
        ChordLow = -8, ChordHigh = 14, Lead = [FeltPiano],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - - 3' - - - | 2' - - - - - . .", "1' - - - 7 - 5 - | 5 - - - - - . .",
                "3' - 2' - 1' - - - | 5 - - - - - . ."
            ],
            RangeLow = 14, RangeHigh = 31, Legato = 1f
        }
    };
}
