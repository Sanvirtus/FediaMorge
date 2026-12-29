// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>
///     Arrangement automation, evaluated once per block from the playhead's position in the song: filter sweeps on
///     electronic intros, build-ups and outros, the acid line's slowly "tweaked" cutoff, the dubstep wobble, lo-fi tape
///     wow, and the dub section's echo throws.
/// </summary>
public sealed partial class SongRenderer
{
    private const float OpenFilter = 20000f;
    private const float IntroStartCutoff = 300f;
    private const float IntroSweepRatio = 60f;
    private const float BuildStartCutoff = 500f;
    private const float BuildSweepRatio = 40f;
    private const float BuildBassHighpass = 260f;
    private const float OutroStartCutoff = 18000f;
    private const float OutroSweepRatio = 1f / 50f;
    private const double WowDepth = 0.09;
    private const double WowRate = 0.42;
    private const double FlutterDepth = 0.03;
    private const double FlutterRate = 1.9;
    private const float AcidBaseCutoff = 0.45f;
    private const float AcidSweepRange = 1.4f;
    private const double AcidSweepBars = 12.0;
    private const float AcidMinimumEnergy = 0.6f;
    private const float DubThrowBoost = 3f;
    private const float WobbleBaseCutoff = 0.35f;
    private const float WobbleRange = 7f;
    private const float WobbleMinimumEnergy = 0.5f;
    private const float HeldWobble = 0.55f; // a held note keeps the filter half open

    private void Automate()
    {
        var barPosition = Position / (Song.BarTicks * Song.SamplesPerTick);
        var bar = Math.Clamp((int)barPosition, 0, Song.TotalBars - 1);
        var section = Song.SectionAt(bar);
        var progress = (float)Math.Clamp((barPosition - section.StartBar) / section.Plan.Bars, 0, 1);
        var style = Song.Style;
        SweepFilters(style, section.Plan.Kind, progress, out var musicLowpass, out var bassHighpass);

        var seconds = Position / (double)MusicEngineConstants.SampleRate;
        var wow = style.LoFi
            ? (float)(WowDepth * Math.Sin(2 * Math.PI * WowRate * seconds) +
                      FlutterDepth * Math.Sin(2 * Math.PI * FlutterRate * seconds))
            : 0f;
        var isDubSection = style.DrumDelay > 0f && section.Plan.Kind == SongSectionKind.Breakdown;
        foreach (var track in _activeTracks)
        {
            var isDrums = track.Role is TrackRole.Drums or TrackRole.Texture;
            track.SetFilters(isDrums ? OpenFilter : musicLowpass, track.Role == TrackRole.Bass ? bassHighpass : 0f);
            track.PitchOffset = isDrums ? 0f : wow;
            if (track.Role == TrackRole.Lead && style.AcidLead)
            {
                var sweep = 0.5f + 0.5f * MathF.Sin((float)(barPosition * Math.PI / AcidSweepBars));
                track.CutoffScale = AcidBaseCutoff + AcidSweepRange * sweep
                                                                    * (AcidMinimumEnergy + (1f - AcidMinimumEnergy) *
                                                                        section.Plan.Energy);
            }

            if (track.Role == TrackRole.Bass && _wobble.Length > 0)
                track.CutoffScale = Wobble(section.Plan.Energy);
            if (style.DrumDelay > 0f && track.Role is TrackRole.Chords or TrackRole.Drums)
            {
                var send = track.Role == TrackRole.Drums ? style.DrumDelay : track.Preset.Delay;
                track.DelaySend = (isDubSection ? DubThrowBoost : 1f) * send;
            }
        }
    }

    private static void SweepFilters(MusicStyle style, SongSectionKind kind, float progress, out float musicLowpass,
        out float bassHighpass)
    {
        musicLowpass = OpenFilter;
        bassHighpass = 0f;
        if (!style.FilterSweeps) return;
        switch (kind)
        {
            case SongSectionKind.Intro:
                musicLowpass = IntroStartCutoff * MathF.Pow(IntroSweepRatio, progress);
                break;
            case SongSectionKind.Build:
                musicLowpass = BuildStartCutoff * MathF.Pow(BuildSweepRatio, progress * progress);
                bassHighpass = BuildBassHighpass * progress;
                break;
            case SongSectionKind.Outro:
                musicLowpass = OutroStartCutoff * MathF.Pow(OutroSweepRatio, progress);
                break;
        }
    }

    /// <summary>The bass filter opening and closing in time with the beat: the dubstep "wub".</summary>
    private float Wobble(float energy)
    {
        var beats = Position / (Song.SamplesPerTick * MusicEngineConstants.TicksPerBeat);
        var rate = _wobble[(int)beats % _wobble.Length] - '0';
        var cycle = rate == 0 ? HeldWobble : 0.5f - 0.5f * MathF.Cos((float)(2 * Math.PI * (beats * rate % 1.0)));
        var depth = WobbleMinimumEnergy + (1f - WobbleMinimumEnergy) * energy;
        return WobbleBaseCutoff + WobbleRange * cycle * cycle * depth;
    }
}
