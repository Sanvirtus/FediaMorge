// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>Drum fills: the drummer announcing "something new starts on the next downbeat".</summary>
public static class DrumFills
{
    private const double Sixteenth = 3;
    private const double ThirtySecond = 1.5;
    private const int TripletEighth = 4;
    private const int LastBeat = MusicEngineConstants.TicksPerBeat;
    private const int FinalHitTicks = 6;
    private const float MinimumRollVelocity = 0.35f;
    private const float TomBaseVelocity = 0.7f;
    private const float TomAccent = 0.3f;
    private const double JazzRestChance = 0.25;
    private const float JazzBaseVelocity = 0.45f;
    private const float JazzVelocityRange = 0.35f;
    private const float MinimumTimpaniVelocity = 0.3f;
    private const float EpicSnareVelocity = 0.5f;
    private const int TimpaniLow = 38;
    private const int TimpaniHigh = 49;

    private static readonly DrumPiece[] TomRun =
        [DrumPiece.TomHigh, DrumPiece.TomHigh, DrumPiece.TomMid, DrumPiece.TomMid, DrumPiece.TomLow, DrumPiece.TomLow];

    private static readonly DrumPiece[] JazzPieces = [DrumPiece.TomHigh, DrumPiece.TomLow, DrumPiece.Snare];

    /// <summary>Writes a fill of <paramref name="kind" /> between two ticks of <paramref name="bar" />.</summary>
    public static void Write(SongComposer song, List<ScheduledNote> output, int bar, int fromTick, int toTick,
        DrumFillKind kind, float dynamics)
    {
        switch (kind)
        {
            case DrumFillKind.SnareRoll:
                WriteSnareRoll(song, output, bar, fromTick, toTick, dynamics);
                break;
            case DrumFillKind.TomRun:
                WriteTomRun(song, output, bar, fromTick, toTick, dynamics);
                break;
            case DrumFillKind.Jazz:
                WriteJazz(song, output, bar, fromTick, toTick, dynamics);
                break;
            case DrumFillKind.Epic:
                WriteEpic(song, output, bar, fromTick, toTick, dynamics);
                break;
        }
    }

    /// <summary>Sixteenths accelerating to thirty-seconds in the last beat, swelling up.</summary>
    private static void WriteSnareRoll(SongComposer song, List<ScheduledNote> output, int bar, int fromTick, int toTick,
        float dynamics)
    {
        var span = Math.Max(1, toTick - fromTick);
        for (double tick = fromTick; tick < toTick; tick += tick >= toTick - LastBeat ? ThirtySecond : Sixteenth)
        {
            var progress = (float)((tick - fromTick) / span);
            var velocity = (MinimumRollVelocity + (1f - MinimumRollVelocity) * progress) * dynamics;
            song.Emit(output, TrackRole.Drums, bar, tick, Sixteenth, 0, velocity, DrumPiece.Snare);
        }
    }

    private static void WriteTomRun(SongComposer song, List<ScheduledNote> output, int bar, int fromTick, int toTick,
        float dynamics)
    {
        var span = Math.Max(1, toTick - fromTick);
        var steps = Math.Max(1, (int)(span / Sixteenth));
        var step = 0;
        for (var tick = fromTick; tick < toTick; tick += (int)Sixteenth, step++)
        {
            var tom = TomRun[Math.Min(TomRun.Length - 1, step * TomRun.Length / steps)];
            var velocity = (TomBaseVelocity + TomAccent * (step % 2)) * dynamics;
            song.Emit(output, TrackRole.Drums, bar, tick, Sixteenth, 0, velocity, tom);
        }

        song.Emit(output, TrackRole.Drums, bar, toTick - FinalHitTicks, FinalHitTicks, 0, dynamics, DrumPiece.Kick);
    }

    /// <summary>Loose triplet chatter between snare and toms.</summary>
    private static void WriteJazz(SongComposer song, List<ScheduledNote> output, int bar, int fromTick, int toTick,
        float dynamics)
    {
        for (var tick = fromTick; tick < toTick; tick += TripletEighth)
        {
            if (song.Random.NextDouble() < JazzRestChance) continue;
            var piece = JazzPieces[song.Random.Next(JazzPieces.Length)];
            var velocity = (JazzBaseVelocity + JazzVelocityRange * (float)song.Random.NextDouble()) * dynamics;
            song.Emit(output, TrackRole.Drums, bar, tick, TripletEighth, 0, velocity, piece);
        }
    }

    /// <summary>A timpani roll (tuned to the tonic) swelling into a taiko hit, with a snare roll on top.</summary>
    private static void WriteEpic(SongComposer song, List<ScheduledNote> output, int bar, int fromTick, int toTick,
        float dynamics)
    {
        var span = Math.Max(1, toTick - fromTick);
        var timpani = MusicTheory.FoldIntoRange(song.TonicPitch, TimpaniLow, TimpaniHigh);
        for (double tick = fromTick; tick < toTick; tick += ThirtySecond)
        {
            var progress = (float)((tick - fromTick) / span);
            var velocity = (MinimumTimpaniVelocity + (1f - MinimumTimpaniVelocity) * progress) * dynamics;
            song.Emit(output, TrackRole.Drums, bar, tick, ThirtySecond, timpani, velocity, DrumPiece.Timpani);
        }

        for (var tick = fromTick; tick < toTick; tick += (int)Sixteenth)
            song.Emit(output, TrackRole.Drums, bar, tick, Sixteenth, 0, EpicSnareVelocity * dynamics, DrumPiece.Snare);

        song.Emit(output, TrackRole.Drums, bar, toTick - FinalHitTicks, FinalHitTicks, 0, dynamics, DrumPiece.Taiko);
    }
}
