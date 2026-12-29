// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;

namespace FediaMorge.Desktop.Helpers.Particles;

/// <summary>A value that moves through key frames in an endless loop, starting somewhere inside it.</summary>
/// <param name="seconds">The length of one round.</param>
/// <param name="startShare">Where in the round it starts, 0 to 1.</param>
internal sealed class AnimationTrack(double seconds, double startShare)
{
    private readonly List<(double Share, Vector Value, bool IsEased)> _frames = [];

    /// <summary>Adds the value at <paramref name="share" /> of the round (0 to 1), in rising order.</summary>
    /// <param name="share">The place in the round.</param>
    /// <param name="value">The value there.</param>
    /// <param name="isEased">True to slow down at both ends of the way to it.</param>
    public AnimationTrack Add(double share, Vector value, bool isEased = false)
    {
        _frames.Add((share, value, isEased));
        return this;
    }

    /// <summary>Adds a single number.</summary>
    public AnimationTrack Add(double share, double value, bool isEased = false)
    {
        return Add(share, new Vector(value, value), isEased);
    }

    /// <summary>The value after <paramref name="time" /> seconds.</summary>
    public Vector At(double time)
    {
        var share = (time / seconds + startShare) % 1;
        for (var index = 1; index < _frames.Count; index++)
        {
            var (end, value, isEased) = _frames[index];
            if (share > end) continue;
            var (start, previous, _) = _frames[index - 1];
            var progress = (share - start) / (end - start);
            if (isEased) progress = progress * progress * (3 - 2 * progress);
            return previous + (value - previous) * progress;
        }

        return _frames[^1].Value;
    }
}
