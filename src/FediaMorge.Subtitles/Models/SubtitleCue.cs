// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Models;

/// <summary>
///     One subtitle cue. <see cref="Text" /> may contain line breaks and simple formatting tags (&lt;i&gt;, &lt;b&gt;
///     ).
/// </summary>
/// <param name="Start">When the cue appears.</param>
/// <param name="End">When the cue disappears.</param>
/// <param name="Text">Cue text.</param>
public sealed record SubtitleCue(TimeSpan Start, TimeSpan End, string Text)
{
    /// <summary>True while the cue is on screen at <paramref name="position" />.</summary>
    public bool IsActiveAt(TimeSpan position)
    {
        return position >= Start && position < End;
    }
}
