// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Plays a fitted note the way a musician would: louder on the beat and on accents, a little uneven, with the
///     genre's grace notes and scoops.
/// </summary>
public sealed class PhrasePerformer(SongComposer song)
{
    private const int Beat = MusicEngineConstants.TicksPerBeat;
    private const float BaseVelocity = 0.68f;
    private const float DownbeatAccent = 0.08f;
    private const float WrittenAccent = 0.2f;
    private const float OffBeatLoss = 0.06f;
    private const float VelocityJitter = 0.08f;
    private const int MinimumHeldTicks = 2;
    private const int ScoopTicks = 2;
    private const float ScoopVelocity = 0.85f;
    private const int MinimumOrnamentedLength = 9;
    private const float GraceVelocity = 0.7f;
    private const float SwellDepth = 0.3f;
    private const float SwellBalance = 0.4f; // the share of a phrase over which the swell is a gain, not a loss

    /// <summary>Adds <paramref name="note" /> at <paramref name="pitch" />, with its ornaments.</summary>
    public void Add(List<PhraseNote> notes, HookNote note, int start, int pitch, ChordSpan span)
    {
        var settings = song.Style.Melody;
        var random = song.Random;
        var tick = start + note.Tick;
        var velocity = Velocity(note, random);
        var length = Math.Max(MinimumHeldTicks, (int)(note.Length * settings.Legato));
        var isScooped = note.Length >= Beat && !note.Slide && random.NextDouble() < settings.Slides;
        var isGraced = note.Length >= MinimumOrnamentedLength && !isScooped && tick > 0 &&
                       random.NextDouble() < settings.Ornaments;
        if (isScooped)
        {
            notes.Add(new PhraseNote(tick, ScoopTicks, pitch - 1, velocity * ScoopVelocity));
            notes.Add(new PhraseNote(tick + ScoopTicks, Math.Max(1, length - ScoopTicks), pitch, velocity, true));
            return;
        }

        if (isGraced)
        {
            var grace = MusicTheory.Step(pitch, 1, song.TonicPitch, span.Scale);
            notes.Add(new PhraseNote(tick, 1, grace, velocity * GraceVelocity, Grace: true));
        }

        notes.Add(new PhraseNote(tick, length, pitch, velocity, note.Slide));
    }

    /// <summary>
    ///     Gives a finished phrase its breath: it swells toward its highest note and relaxes after it, as a singer does
    ///     without thinking.
    /// </summary>
    public static void Shape(List<PhraseNote> notes, int start, int length)
    {
        var first = notes.FindIndex(note => note.Tick >= start);
        if (first < 0) return;
        var peak = notes[first];
        for (var index = first; index < notes.Count; index++)
            if (notes[index].Pitch > peak.Pitch)
                peak = notes[index];
        for (var index = first; index < notes.Count; index++)
        {
            var distance = Math.Abs(notes[index].Tick - peak.Tick) / (float)length;
            var gain = 1f + SwellDepth * (SwellBalance - distance);
            notes[index] = notes[index] with { Velocity = Math.Clamp(notes[index].Velocity * gain, 0f, 1f) };
        }
    }

    private static float Velocity(HookNote note, Random random)
    {
        var velocity = BaseVelocity + VelocityJitter * ((float)random.NextDouble() - 0.5f);
        if (note.Accent) velocity += WrittenAccent;
        if (note.Tick % Beat != 0) velocity -= OffBeatLoss;
        else if (note.Tick % (Beat * 2) == 0) velocity += DownbeatAccent;
        return velocity;
    }
}
