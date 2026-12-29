// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Presentation.Models;

/// <summary>A value with a display label, for combo boxes (speeds, tracks, languages, themes).</summary>
/// <typeparam name="T">The underlying value type.</typeparam>
/// <param name="Value">The value.</param>
/// <param name="Label">What the user sees.</param>
public sealed record ChoiceOption<T>(T Value, string Label)
{
    /// <inheritdoc />
    public override string ToString()
    {
        return Label;
    }
}
