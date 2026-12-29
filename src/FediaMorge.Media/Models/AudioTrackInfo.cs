// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Models;

/// <summary>An audio track as exposed by Media Foundation.</summary>
/// <param name="Id">Stable id used in <see cref="TrackSelection" /> (the Media Foundation stream index).</param>
/// <param name="Codec">Codec name, e.g. "AAC".</param>
/// <param name="Channels">Channel count.</param>
/// <param name="SampleRate">Sample rate in Hz.</param>
/// <param name="Language">Language tag, if the container provides one.</param>
/// <param name="Name">Track title, if the container provides one.</param>
public sealed record AudioTrackInfo(int Id, string Codec, int Channels, int SampleRate, string? Language, string? Name)
{
    /// <summary>Short human readable label, e.g. "#1 · en · AAC 2ch 48 kHz".</summary>
    public string Describe()
    {
        var parts = new List<string> { $"#{Id}" };
        if (!string.IsNullOrWhiteSpace(Language)) parts.Add(Language);
        parts.Add($"{Codec} {Channels}ch {SampleRate / 1000.0:0.#} kHz");
        if (!string.IsNullOrWhiteSpace(Name)) parts.Add(Name);
        return string.Join(" · ", parts);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Describe();
    }
}
