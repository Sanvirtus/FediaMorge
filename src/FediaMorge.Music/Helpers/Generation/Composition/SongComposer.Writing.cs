// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>Writing bars: dispatch to the generators and the shared note scheduler.</summary>
public sealed partial class SongComposer
{
    private const int MinimumNoteSamples = 64;
    private const float MinimumVelocity = 0.05f;
    private const double SwingTolerance = 0.01;
    private const double SwingDivisor = 6.0; // full swing moves the off-beat by a third of the pair: a triplet

    /// <summary>
    ///     Appends every note of <paramref name="bar" /> to <paramref name="output" />. Bar <see cref="TotalBars" />
    ///     starts the closing cadence (<see cref="SongEnding" />), which rings on after the form ends.
    /// </summary>
    public void GenerateBar(int bar, List<ScheduledNote> output)
    {
        if (bar > TotalBars) return;
        if (bar == TotalBars)
        {
            _keyShift = _sections[^1].Plan.KeyShift;
            Ending.Generate(bar, output);
            return;
        }

        var section = SectionAt(bar);
        var context = new BarContext
        {
            Bar = bar,
            BarInSection = bar - section.StartBar,
            Section = section,
            Next = section.Index + 1 < _sections.Count ? _sections[section.Index + 1] : null,
            Progression = _progressions[section.Plan.Slot],
            BarTicks = BarTicks
        };
        _keyShift = section.Plan.KeyShift;

        var layers = section.Plan.Layers;
        if (layers.HasFlag(ArrangementLayers.Drums)) _drums.Generate(context, output);
        if (layers.HasFlag(ArrangementLayers.Bass)) _bass.Generate(context, output);
        if (layers.HasFlag(ArrangementLayers.Chords)) _chords.GenerateChords(context, output);
        if (layers.HasFlag(ArrangementLayers.Pad)) _chords.GeneratePad(context, output);
        if (layers.HasFlag(ArrangementLayers.Arpeggio)) _chords.GenerateArpeggio(context, output);
        if (layers.HasFlag(ArrangementLayers.Lead))
        {
            // An acid style's "lead" is its 303 sequence, not a written melody.
            if (_acid is not null) _acid.Generate(context, output);
            else _melody.Generate(context, output);
        }

        if (layers.HasFlag(ArrangementLayers.Texture)) _drums.GenerateTexture(context, output);
    }

    /// <summary>
    ///     Schedules a note at a tick within a bar: applies swing (delays every off-beat of the swing pair), human
    ///     timing jitter and the section's key shift, and converts to absolute samples.
    /// </summary>
    public void Emit(List<ScheduledNote> output, TrackRole track, int bar, double tick, double lengthTicks, float pitch,
        float velocity, DrumPiece drum = DrumPiece.None, bool slide = false, double extraSeconds = 0)
    {
        var swingPair = Style.SwingPairTicks;
        var position = MusicTheory.Modulo((int)Math.Round(tick * 2), swingPair * 2) / 2.0;
        var isOffBeat = Math.Abs(position - swingPair / 2.0) < SwingTolerance;
        var swung = isOffBeat ? tick + Style.Swing * swingPair / SwingDivisor : tick;
        var isBackbeat = drum is DrumPiece.Snare or DrumPiece.Clap or DrumPiece.Rim;
        var seconds = extraSeconds + (isBackbeat ? Style.SnareDelay : 0);
        if (Style.Humanize > 0f) seconds += (Random.NextDouble() + Random.NextDouble() - 1.0) * Style.Humanize;

        var start =
            (long)((bar * (double)BarTicks + swung) * SamplesPerTick + seconds * MusicEngineConstants.SampleRate);
        var length = (int)Math.Max(MinimumNoteSamples, lengthTicks * SamplesPerTick);
        var isPitched = drum is DrumPiece.None or DrumPiece.Timpani;
        output.Add(new ScheduledNote(Math.Max(0, start), length, isPitched ? pitch + _keyShift : pitch,
            Math.Clamp(velocity, MinimumVelocity, 1f), track, drum, slide));
    }
}
