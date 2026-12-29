// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Writes the lead. Each section slot gets a theme from the <see cref="ThemeWriter" /> that plays every time a
///     section with that slot comes round (the chorus you recognize on its second pass, an octave up in the climax),
///     while <see cref="SectionPlan.Solo" /> sections hand over to the <see cref="Improviser" />.
/// </summary>
public sealed class MelodyGenerator
{
    private const float PeakEnergy = 0.95f;
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int LiftHeadroom = 5;
    private const float MinimumDynamics = 0.8f;
    private const double GraceNoteLeadSeconds = 0.06;
    private const float HarmonyVelocity = 0.8f;
    private readonly Improviser? _improviser;
    private readonly SongComposer _song;
    private readonly Dictionary<SectionSlot, Theme> _themes = [];
    private readonly ThemeWriter? _writer;

    /// <summary>Creates the melody writer for <paramref name="song" />.</summary>
    public MelodyGenerator(SongComposer song)
    {
        _song = song;
        if (song.LeadPreset is null || song.Style.Melody.Hooks.Length == 0) return;
        _writer = new ThemeWriter(song);
        _improviser = new Improviser(song);
    }

    /// <summary>Writes the lead of one bar.</summary>
    public void Generate(BarContext context, List<ScheduledNote> output)
    {
        if (_writer is null || _improviser is null) return;
        var plan = context.Section.Plan;
        if (plan.Solo)
        {
            foreach (var note in _improviser.PlayBar(context)) Play(context, output, note, 1f, 0);
            return;
        }

        if (!_themes.TryGetValue(plan.Slot, out var theme))
        {
            theme = _writer.Compose(context.Progression, plan.Slot);
            _themes[plan.Slot] = theme;
        }

        var barStart = context.BarInSection % theme.Bars * context.BarTicks;

        // A returning theme in a peak section is lifted an octave if it still fits.
        var isPeak = context.Section.Occurrence >= 1 && plan.Energy >= PeakEnergy;
        var ceiling = _song.TonicPitch + _song.Style.Melody.RangeHigh + LiftHeadroom;
        var lift = isPeak && theme.Notes.Max(note => note.Pitch) + Octave <= ceiling ? Octave : 0;
        var dynamics = MinimumDynamics + (1f - MinimumDynamics) * context.Energy;
        foreach (var note in theme.Notes)
        {
            if (note.Tick < barStart || note.Tick >= barStart + context.BarTicks) continue;
            Play(context, output, note with { Tick = note.Tick - barStart }, dynamics, lift);
        }
    }

    private void Play(BarContext context, List<ScheduledNote> output, PhraseNote note, float dynamics, int lift)
    {
        var lead = note.Grace ? -GraceNoteLeadSeconds : 0;
        _song.Emit(output, TrackRole.Lead, context.Bar, note.Tick, note.Length, note.Pitch + lift,
            note.Velocity * dynamics, slide: note.Slide, extraSeconds: lead);
        if (note.Grace || _song.LeadPreset!.Mono) return;

        // A section (horns, a choir) harmonizes the line in parallel steps of the chord's scale.
        var scale = context.ChordAt(note.Tick).Scale;
        foreach (var steps in _song.Style.Melody.HarmonySteps)
        {
            var voice = MusicTheory.Step(note.Pitch, steps, _song.TonicPitch, scale);
            _song.Emit(output, TrackRole.Lead, context.Bar, note.Tick, note.Length, voice + lift,
                note.Velocity * dynamics * HarmonyVelocity);
        }
    }
}
