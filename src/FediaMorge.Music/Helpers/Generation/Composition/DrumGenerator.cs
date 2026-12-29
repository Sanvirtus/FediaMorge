// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Writes the drum track: the groove for the section's energy, plus the arrangement moves: fills into the next
///     section, a crash on big downbeats, a riser and snare roll through a build-up, a reverse cymbal sucking into the
///     drop and a beat of silence right before it.
/// </summary>
public sealed class DrumGenerator
{
    private const int Beat = MusicEngineConstants.TicksPerBeat;
    private const int BeatsPerCrash = 4;
    private const float EnergyTolerance = 0.001f;
    private const float HighEnergyFill = 0.65f;
    private const int PhraseBars = 4;
    private const float TurnaroundEnergy = 0.5f;
    private const double TurnaroundChance = 0.45;
    private const float MinimumDynamics = 0.7f;
    private const float VelocityJitterBase = 0.94f;
    private const float VelocityJitterRange = 0.12f;
    private const float CrashVelocity = 0.9f;
    private const float RiserVelocity = 0.85f;
    private const float ReverseCymbalVelocity = 0.8f;
    private const float BigDownbeatEnergyJump = 0.15f;
    private const int TextureRenewBars = 8;
    private const int TextureOverlapBars = 2;
    private const float TextureBaseVelocity = 0.5f;
    private const float TextureEnergyVelocity = 0.4f;
    private const int TimpaniLow = 38;
    private const int TimpaniHigh = 49;

    private readonly DrumPattern[] _fills;
    private readonly List<(float MinimumEnergy, DrumPattern[] Bars)> _grooves = [];
    private readonly SongComposer _song;

    /// <summary>Picks one groove per energy level for the whole song: a song keeps its groove identity.</summary>
    public DrumGenerator(SongComposer song)
    {
        _song = song;
        _fills = [.. song.Style.FillPatterns.Select(fill => new DrumPattern(fill))];
        foreach (var level in song.Style.Grooves.GroupBy(groove => groove.MinimumEnergy).OrderBy(level => level.Key))
        {
            var options = level.ToList();
            _grooves.Add((level.Key, ParseBars(options[song.Random.Next(options.Count)])));
        }
    }

    /// <summary>Writes the drums of one bar.</summary>
    public void Generate(BarContext context, List<ScheduledNote> output)
    {
        if (_song.Style.Kit is null || _grooves.Count == 0) return;
        var plan = context.Section.Plan;
        var barTicks = context.BarTicks;
        var groove = GrooveFor(context);

        // Where the regular groove stops this bar to make room for a fill.
        var grooveEnd = barTicks;
        var fill = DrumFillKind.None;
        if (context.IsLastBar && plan.Riser)
        {
            grooveEnd = barTicks / 2;
            fill = DrumFillKind.SnareRoll;
        }
        else if (context.IsLastBar && plan.Fill && _fills.Length == 0 && _song.Style.Fill != DrumFillKind.None)
        {
            grooveEnd = context.Energy > HighEnergyFill ? barTicks / 2 : barTicks - Beat;
            fill = _song.Style.Fill;
        }

        var dynamics = MinimumDynamics + (1f - MinimumDynamics) * context.Energy;
        if (_fills.Length > 0 && fill == DrumFillKind.None) grooveEnd = PlayWrittenFill(context, output, dynamics);
        PlaySteps(context, output, groove, 0, grooveEnd, dynamics);
        if (fill != DrumFillKind.None)
        {
            var fillEnd = plan.Riser ? barTicks - Beat : barTicks;
            DrumFills.Write(_song, output, context.Bar, grooveEnd, fillEnd, fill, dynamics);
        }

        AddArrangementHits(context, output, groove);
    }

    /// <summary>Long evolving wind and noise bed for the texture track, renewed every 8 bars with overlap.</summary>
    public void GenerateTexture(BarContext context, List<ScheduledNote> output)
    {
        if (context.BarInSection % TextureRenewBars != 0) return;
        var bars = Math.Min(TextureRenewBars, context.Section.Plan.Bars - context.BarInSection) + TextureOverlapBars;
        var velocity = TextureBaseVelocity + TextureEnergyVelocity * context.Energy;
        _song.Emit(output, TrackRole.Texture, context.Bar, 0, bars * context.BarTicks, 0, velocity, DrumPiece.Wind);
    }

    /// <summary>Parses a groove of one or more bars.</summary>
    public static DrumPattern[] ParseBars(Groove groove)
    {
        return Array.ConvertAll(PatternBars.Split(groove.Pattern), bar => new DrumPattern(bar));
    }

    private DrumPattern GrooveFor(BarContext context)
    {
        var bars = _grooves[0].Bars;
        foreach (var (minimumEnergy, pattern) in _grooves)
        {
            if (context.Energy >= minimumEnergy - EnergyTolerance)
                bars = pattern;
        }

        return bars[context.BarInSection % bars.Length];
    }

    /// <summary>
    ///     Plays one of the genre's written fills at the end of a section, or just its last beat now and then at the
    ///     end of a four-bar phrase, and returns where the groove has to stop for it.
    /// </summary>
    private int PlayWrittenFill(BarContext context, List<ScheduledNote> output, float dynamics)
    {
        var barTicks = context.BarTicks;
        var isPhraseEnd = context.BarInSection % PhraseBars == PhraseBars - 1;
        var isSectionFill = context.IsLastBar && context.Section.Plan.Fill;
        if (!isSectionFill && (!isPhraseEnd || context.IsLastBar || context.Energy < TurnaroundEnergy ||
                               _song.Random.NextDouble() >= TurnaroundChance)) return barTicks;
        var start = isSectionFill && context.Energy > HighEnergyFill ? barTicks / 2 : barTicks - Beat;
        PlaySteps(context, output, _fills[_song.Random.Next(_fills.Length)], start, barTicks, dynamics);
        return start;
    }

    private void PlaySteps(BarContext context, List<ScheduledNote> output, DrumPattern groove, int from, int to,
        float dynamics)
    {
        foreach (var (piece, steps) in groove.Rows)
        {
            var stepTicks = context.BarTicks / (double)steps.Length;
            for (var step = 0; step < steps.Length; step++)
            {
                var tick = step * stepTicks;
                if (tick < from) continue;
                if (tick >= to) break;
                var velocity = DrumPattern.Velocity(steps[step], _song.Random);
                if (velocity <= 0f) continue;
                velocity *= dynamics * (VelocityJitterBase + VelocityJitterRange * (float)_song.Random.NextDouble());
                _song.Emit(output, TrackRole.Drums, context.Bar, tick, stepTicks, PitchFor(piece), velocity, piece);
            }
        }
    }

    private void AddArrangementHits(BarContext context, List<ScheduledNote> output, DrumPattern groove)
    {
        var plan = context.Section.Plan;
        var barTicks = context.BarTicks;
        if (context.BarInSection == 0 && plan.Crash)
        {
            _song.Emit(output, TrackRole.Drums, context.Bar, 0, Beat * BeatsPerCrash, 0, CrashVelocity,
                DrumPiece.Crash);
            if (!groove.Has(DrumPiece.Kick))
                _song.Emit(output, TrackRole.Drums, context.Bar, 0, Beat, 0, CrashVelocity, DrumPiece.Kick);
        }

        if (context.BarInSection == 0 && plan.Riser)
        {
            _song.Emit(output, TrackRole.Drums, context.Bar, 0, plan.Bars * barTicks, 0, RiserVelocity,
                DrumPiece.Riser);
        }

        // A reverse cymbal swelling exactly into a big next downbeat.
        if (context.IsLastBar && context.Next is { Plan.Crash: true } next &&
            next.Plan.Energy > context.Energy + BigDownbeatEnergyJump)
        {
            var swell = plan.Riser ? Beat * 2 : Beat;
            _song.Emit(output, TrackRole.Drums, context.Bar, barTicks - swell, swell, 0, ReverseCymbalVelocity,
                DrumPiece.ReverseCymbal);
        }
    }

    /// <summary>Timpani follow the key: the tonic on most hits.</summary>
    private float PitchFor(DrumPiece piece)
    {
        return piece == DrumPiece.Timpani ? MusicTheory.FoldIntoRange(_song.TonicPitch, TimpaniLow, TimpaniHigh) : 0f;
    }
}
