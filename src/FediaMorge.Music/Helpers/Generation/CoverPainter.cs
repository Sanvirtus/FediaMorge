// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>
///     Paints abstract cover art for a generated song: a gradient in the genre's colour with a glowing orb, rings,
///     waveform ribbons or equalizer bars chosen by the seed, and a little film grain.
/// </summary>
public static class CoverPainter
{
    private const int CoverSalt = 0xC0FE;
    private const int MotifCount = 3;
    private const int RibbonMotif = 0;
    private const int RingMotif = 1;
    private const int RibbonCount = 4;
    private const float RibbonSpacing = 0.04f;
    private const float RibbonWidth = 0.006f;
    private const float RibbonBrightness = 0.9f;
    private const float RibbonDimming = 0.15f;
    private const float RingSpacing = 0.07f;
    private const float RingSharpness = 18f;
    private const float RingBrightness = 0.5f;
    private const float BarGap = 0.2f;
    private const float BarFloor = 0.92f;
    private const float BarBrightness = 0.55f;
    private const float BarGradient = 0.35f;
    private const float BarMotifGlow = 0.6f;
    private const float OrbGlowFalloff = 6f;
    private const float OrbGlowBrightness = 0.6f;
    private const float OrbCoreBrightness = 0.55f;
    private const float SkyAccent = 0.55f;
    private const float SkyComplement = 0.15f;
    private const float ShadowLevel = 0.12f;
    private const float DiagonalTilt = 0.2f;
    private const float GrainAmount = 0.035f;
    private const int RedShift = 16;
    private const int GreenShift = 8;
    private const int BytesPerPixel = 3;

    /// <summary>A <paramref name="size" />-pixel square PNG in <paramref name="accentColor" /> (0xRRGGBB).</summary>
    public static byte[] Paint(uint accentColor, int seed, int size)
    {
        var random = new Random(seed ^ CoverSalt);
        var scene = new CoverScene(random, Unpack(accentColor));
        var motif = random.Next(MotifCount);
        var rgb = new byte[size * size * BytesPerPixel];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                var across = column / (float)size;
                var down = row / (float)size;
                var color = Background(scene, across, down) + Motif(scene, motif, across, down);
                var grain = (float)(random.NextDouble() - 0.5) * GrainAmount;
                var offset = (row * size + column) * BytesPerPixel;
                rgb[offset] = ToByte(color.Red + grain);
                rgb[offset + 1] = ToByte(color.Green + grain);
                rgb[offset + 2] = ToByte(color.Blue + grain);
            }
        }

        return PngEncoder.Encode(rgb, size, size);
    }

    private static CoverColor Unpack(uint color)
    {
        return new CoverColor(
            ((color >> RedShift) & byte.MaxValue) / (float)byte.MaxValue,
            ((color >> GreenShift) & byte.MaxValue) / (float)byte.MaxValue,
            (color & byte.MaxValue) / (float)byte.MaxValue);
    }

    private static CoverColor Background(CoverScene scene, float across, float down)
    {
        var mix = Math.Clamp(down * (1f - DiagonalTilt) + across * DiagonalTilt, 0f, 1f);
        var top = scene.Accent * SkyAccent + scene.Complement * SkyComplement;
        var bottom = scene.Accent * ShadowLevel;
        return top * (1f - mix) + bottom * mix;
    }

    private static CoverColor Motif(CoverScene scene, int motif, float across, float down)
    {
        var horizontal = across - scene.OrbX;
        var vertical = down - scene.OrbY;
        var distance = MathF.Sqrt(horizontal * horizontal + vertical * vertical);
        var glow = MathF.Exp(-distance * OrbGlowFalloff) * OrbGlowBrightness;
        var core = distance < scene.OrbRadius ? OrbCoreBrightness : 0f;
        var light = scene.Highlight * (glow + core);
        return motif switch
        {
            RibbonMotif => light + scene.Highlight * Ribbons(scene, across, down),
            RingMotif => light + scene.Highlight * Rings(scene, distance),
            _ => light * BarMotifGlow + scene.Highlight * Bars(scene, across, down)
        };
    }

    private static float Ribbons(CoverScene scene, float across, float down)
    {
        var intensity = 0f;
        for (var ribbon = 0; ribbon < RibbonCount; ribbon++)
        {
            var center = scene.RibbonBase + ribbon * RibbonSpacing;
            var wave = center + scene.RibbonAmplitude *
                MathF.Sin(across * scene.RibbonFrequency + ribbon * scene.RibbonPhase);
            var gap = MathF.Abs(down - wave);
            intensity += MathF.Max(0f, 1f - gap / RibbonWidth) * (RibbonBrightness - ribbon * RibbonDimming);
        }

        return intensity;
    }

    private static float Rings(CoverScene scene, float distance)
    {
        var ring = MathF.Pow(MathF.Abs(MathF.Cos(distance / RingSpacing * MathF.PI)), RingSharpness);
        return ring * MathF.Max(0f, 1f - distance * scene.RingFade) * RingBrightness;
    }

    private static float Bars(CoverScene scene, float across, float down)
    {
        var count = scene.BarHeights.Length;
        var bar = Math.Min(count - 1, (int)(across * count));
        var within = across * count - bar;
        if (within < BarGap || within > 1f - BarGap) return 0f;
        var top = 1f - scene.BarHeights[bar];
        return down > top && down < BarFloor ? BarBrightness + BarGradient * (down - top) : 0f;
    }

    private static byte ToByte(float value)
    {
        return (byte)(Math.Clamp(value, 0f, 1f) * byte.MaxValue);
    }
}
