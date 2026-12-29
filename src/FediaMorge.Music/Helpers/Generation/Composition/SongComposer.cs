// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Composes one song: rolls the key, mode, tempo, progressions, form and instruments from a
///     <see
///         cref="MusicStyle" />
///     , then writes notes one bar at a time on demand. The renderer asks for the next bar
///     shortly before it is due, so nothing is precomputed. Everything follows from the seed: the same seed always
///     gives the same song.
/// </summary>
public sealed partial class SongComposer
{
    private const int SectionPolyphony = 6; // two players, with room for the tails of the previous notes
    private const double SecondsPerMinute = 60.0;
    private readonly AcidLine? _acid;
    private readonly BassGenerator _bass;
    private readonly ChordGenerator _chords;
    private readonly DrumGenerator _drums;
    private readonly MelodyGenerator _melody;
    private readonly Dictionary<SectionSlot, Progression> _progressions = [];

    private readonly List<PlacedSection> _sections = [];
    private int _keyShift;

    /// <summary>Rolls a song in <paramref name="style" /> from <paramref name="seed" />.</summary>
    public SongComposer(MusicStyle style, int seed)
    {
        Style = style;
        Random = new Random(seed);
        BeatsPerMinute = style.TempoMinimum + (float)Random.NextDouble() * (style.TempoMaximum - style.TempoMinimum);
        SamplesPerTick = MusicEngineConstants.SampleRate * SecondsPerMinute /
                         (BeatsPerMinute * MusicEngineConstants.TicksPerBeat);
        TonicPitch = Random.Next(style.TonicLow, style.TonicHigh + 1);

        var first = Pick(style.Progressions)!;
        Mode = first.Mode;
        Scale = MusicTheory.Scale(Mode);
        var sameMode = style.Progressions.Where(template => template.Mode == Mode).ToList();
        _progressions[SectionSlot.A] = new Progression(first, style, Scale, TonicPitch, Random);
        _progressions[SectionSlot.B] = new Progression(PickOther(sameMode, first), style, Scale, TonicPitch, Random);
        _progressions[SectionSlot.C] = new Progression(Pick(sameMode)!, style, Scale, TonicPitch, Random);
        TotalBars = PlaceSections(Pick(style.Forms)!);

        BassPreset = Pick(style.Bass);
        ChordsPreset = Pick(style.Chords);
        PadPreset = Pick(style.Pad);
        LeadPreset = ForHarmony(Pick(style.Lead));
        ArpeggioPreset = Pick(style.Arpeggio);

        if (style.Riffs.Length > 0 && ChordsPreset is not null) Riff = new RiffPlayer(this);
        _drums = new DrumGenerator(this);
        _bass = new BassGenerator(this);
        _chords = new ChordGenerator(this);
        _melody = new MelodyGenerator(this);
        if (style.AcidLead) _acid = new AcidLine(this);
        Ending = new SongEnding(this);
    }

    /// <summary>The genre's definition.</summary>
    public MusicStyle Style { get; }

    /// <summary>The song's random source: every choice comes from here, in a fixed order.</summary>
    public Random Random { get; }

    /// <summary>The tempo.</summary>
    public float BeatsPerMinute { get; }

    /// <summary>Samples per composer tick at this tempo.</summary>
    public double SamplesPerTick { get; }

    /// <summary>MIDI note of the key's tonic.</summary>
    public int TonicPitch { get; }

    /// <summary>The mode of the song.</summary>
    public MusicalMode Mode { get; }

    /// <summary>The intervals of <see cref="Mode" />.</summary>
    public int[] Scale { get; }

    /// <summary>The song's riff, or null when its style has none.</summary>
    public RiffPlayer? Riff { get; }

    /// <summary>Length of the song in bars.</summary>
    public int TotalBars { get; }

    /// <summary>Ticks per bar.</summary>
    public int BarTicks => Style.BarTicks;

    /// <summary>The song's form.</summary>
    public IReadOnlyList<PlacedSection> Sections => _sections;

    /// <summary>The closing cadence written after the last section.</summary>
    public SongEnding Ending { get; }

    /// <summary>The bass instrument, or null.</summary>
    public InstrumentPreset? BassPreset { get; }

    /// <summary>The comping instrument, or null.</summary>
    public InstrumentPreset? ChordsPreset { get; }

    /// <summary>The pad instrument, or null.</summary>
    public InstrumentPreset? PadPreset { get; }

    /// <summary>The lead instrument, or null.</summary>
    public InstrumentPreset? LeadPreset { get; }

    /// <summary>The arpeggio instrument, or null.</summary>
    public InstrumentPreset? ArpeggioPreset { get; }

    /// <summary>A one-voice instrument becomes a section when the style harmonizes its melody.</summary>
    private InstrumentPreset? ForHarmony(InstrumentPreset? lead)
    {
        return lead is { Mono: true } && Style.Melody.HarmonySteps.Length > 0
            ? lead with { Mono = false, Polyphony = SectionPolyphony }
            : lead;
    }

    /// <summary>The first sample of <paramref name="bar" />.</summary>
    public long SampleAtBar(int bar)
    {
        return (long)(bar * (double)BarTicks * SamplesPerTick);
    }

    /// <summary>The section containing <paramref name="bar" />.</summary>
    public PlacedSection SectionAt(int bar)
    {
        foreach (var section in _sections)
        {
            if (bar < section.StartBar + section.Plan.Bars)
                return section;
        }

        return _sections[^1];
    }

    /// <summary>The progression shared by the sections in <paramref name="slot" />.</summary>
    public Progression ProgressionFor(SectionSlot slot)
    {
        return _progressions[slot];
    }

    /// <summary>A random element of <paramref name="options" />, or null when it is empty.</summary>
    public T? Pick<T>(IReadOnlyList<T> options) where T : class
    {
        return options.Count == 0 ? null : options[Random.Next(options.Count)];
    }

    private int PlaceSections(SectionPlan[] form)
    {
        var occurrences = new Dictionary<SectionSlot, int>();
        var bar = 0;
        foreach (var plan in form)
        {
            occurrences.TryGetValue(plan.Slot, out var seen);
            occurrences[plan.Slot] = seen + 1;
            _sections.Add(new PlacedSection(plan, bar, seen, _sections.Count));
            bar += plan.Bars;
        }

        return bar;
    }

    private ProgressionTemplate PickOther(List<ProgressionTemplate> options, ProgressionTemplate avoid)
    {
        var others = options.Where(option => option != avoid).ToList();
        return others.Count > 0 ? others[Random.Next(others.Count)] : avoid;
    }
}
