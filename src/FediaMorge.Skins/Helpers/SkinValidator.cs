// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace FediaMorge.Skins.Helpers;

/// <summary>
///     Checks a skin and brings every number into a safe range, so a hand-written skin.json can never make the window
///     unusable (giant corners, 10 000 particles, invisible text).
/// </summary>
public static partial class SkinValidator
{
    private const int MaximumEffects = 3;
    private const int MaximumParticles = 200;
    private const int MaximumGlows = 6;
    private const double MaximumCornerRadius = 40;
    private const double MaximumParticleSize = 600; // glows used as aurora curtains or fog banks are big
    private const double MaximumSpeed = 5;
    private const double MinimumGridSpacing = 8;

    /// <summary>Returns the normalized skin, or throws <see cref="InvalidDataException" /> with the reason.</summary>
    public static SkinDefinition Normalize(SkinDefinition skin)
    {
        if (!IdPattern().IsMatch(skin.Id ?? string.Empty))
        {
            throw new InvalidDataException(
                $"The skin id \"{skin.Id}\" must use lower-case letters, digits and \"-\" (for example \"my-skin\").");
        }

        if (string.IsNullOrWhiteSpace(skin.Name))
            throw new InvalidDataException($"The skin \"{skin.Id}\" has no name.");
        CheckColors(skin);

        return skin with
        {
            Name = skin.Name.Trim(),
            Shape = skin.Shape with
            {
                CornerRadius = Math.Clamp(skin.Shape.CornerRadius, 0, MaximumCornerRadius),
                ControlCornerRadius = Math.Clamp(skin.Shape.ControlCornerRadius, 0, MaximumCornerRadius)
            },
            Background = skin.Background with
            {
                Glows = skin.Background.Glows.Take(MaximumGlows).Select(NormalizeGlow).ToList(),
                GridSpacing = Math.Max(skin.Background.GridSpacing, MinimumGridSpacing),
                ImageOpacity = Math.Clamp(skin.Background.ImageOpacity, 0, 1)
            },
            Effects = skin.Effects.Take(MaximumEffects).Select(NormalizeEffect).ToList()
        };
    }

    private static SkinGlow NormalizeGlow(SkinGlow glow)
    {
        return glow with { Radius = Math.Clamp(glow.Radius, 0.05, 2) };
    }

    private static SkinEffect NormalizeEffect(SkinEffect effect)
    {
        var minimumSize = Math.Clamp(effect.MinSize, 1, MaximumParticleSize);
        return effect with
        {
            Count = Math.Clamp(effect.Count, 0, MaximumParticles),
            MinSize = minimumSize,
            MaxSize = Math.Clamp(effect.MaxSize, minimumSize, MaximumParticleSize),
            Speed = Math.Clamp(effect.Speed, 0.1, MaximumSpeed),
            Opacity = Math.Clamp(effect.Opacity, 0, 1),
            Colors = effect.Colors.Where(SkinColorParser.IsValid).ToList()
        };
    }

    /// <summary>Every color that is given must be valid; a typo should be reported, not silently ignored.</summary>
    private static void CheckColors(SkinDefinition skin)
    {
        var colors = skin.Colors;
        var named = new (string Name, string? Value)[]
        {
            ("accent", colors.Accent), ("accentText", colors.AccentText), ("onAccent", colors.OnAccent),
            ("surface", colors.Surface), ("surfaceBorder", colors.SurfaceBorder), ("layer", colors.Layer),
            ("textSecondary", colors.TextSecondary), ("background.gridColor", skin.Background.GridColor)
        };
        var invalid = named.Where(color => color.Value is not null && !SkinColorParser.IsValid(color.Value))
            .Concat(skin.Background.GradientStops.Where(stop => !SkinColorParser.IsValid(stop))
                .Select(stop => ("background.gradientStops", (string?)stop)))
            .Concat(skin.Background.Glows.Where(glow => !SkinColorParser.IsValid(glow.Color))
                .Select(glow => ("background.glows", (string?)glow.Color)))
            .FirstOrDefault();
        if (invalid.Item1 is not null)
        {
            throw new InvalidDataException(
                $"\"{invalid.Item2}\" in {invalid.Item1} is not a color; use \"#RRGGBB\" or \"#AARRGGBB\".");
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{0,47}$")]
    private static partial Regex IdPattern();
}
