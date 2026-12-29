// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>VP8L spatial prediction arithmetic on packed ARGB pixels (RFC 9649, section 4.1).</summary>
internal static class WebpPredictor
{
    /// <summary>Predictor mode: copy the left pixel.</summary>
    public const int LeftMode = 1;

    /// <summary>Predictor mode: copy the pixel above.</summary>
    public const int AboveMode = 2;

    /// <summary>Predictor mode: average of left and above.</summary>
    public const int AverageLeftAboveMode = 7;

    /// <summary>Predictor mode: whichever of left/above is closer to the gradient estimate.</summary>
    public const int SelectMode = 11;

    /// <summary>Predictor mode: clamped gradient left + above − above-left.</summary>
    public const int GradientMode = 12;

    /// <summary>Prediction used for the very first pixel: opaque black.</summary>
    public const uint OpaqueBlack = 0xFF000000;

    /// <summary>The predictor modes this encoder evaluates (a subset of the 14 defined by the format).</summary>
    public static readonly int[] CandidateModes = [LeftMode, AboveMode, AverageLeftAboveMode, SelectMode, GradientMode];

    /// <summary>Prediction exactly as the decoder computes it, including the image-border rules.</summary>
    public static uint Predict(uint[] pixels, int width, int column, int row, int mode)
    {
        var index = row * width + column;
        if (column == 0 && row == 0) return OpaqueBlack;
        if (row == 0) return pixels[index - 1]; // top row: always the left neighbour
        if (column == 0) return pixels[index - width]; // left column: always the pixel above

        var left = pixels[index - 1];
        var above = pixels[index - width];
        var aboveLeft = pixels[index - width - 1];
        return mode switch
        {
            LeftMode => left,
            AboveMode => above,
            AverageLeftAboveMode => Average(left, above),
            SelectMode => Select(left, above, aboveLeft),
            GradientMode => ClampedGradient(left, above, aboveLeft),
            _ => throw new InvalidOperationException($"Predictor mode {mode} is not used by this encoder.")
        };
    }

    /// <summary>Per-channel subtraction modulo 256 (each channel wraps independently).</summary>
    public static uint Subtract(uint minuend, uint subtrahend)
    {
        return PixelLayout.PackArgb(
            PixelLayout.Alpha(minuend) - PixelLayout.Alpha(subtrahend),
            PixelLayout.Red(minuend) - PixelLayout.Red(subtrahend),
            PixelLayout.Green(minuend) - PixelLayout.Green(subtrahend),
            PixelLayout.Blue(minuend) - PixelLayout.Blue(subtrahend));
    }

    /// <summary>Sum of absolute signed channel residuals; used to choose the best predictor per block.</summary>
    public static int ResidualCost(uint residual)
    {
        return SignedMagnitude(PixelLayout.Alpha(residual)) + SignedMagnitude(PixelLayout.Red(residual)) +
               SignedMagnitude(PixelLayout.Green(residual)) + SignedMagnitude(PixelLayout.Blue(residual));
    }

    /// <summary>A residual byte of 250 really means −6; its cost is the distance from zero.</summary>
    private static int SignedMagnitude(uint channelResidual)
    {
        const uint HalfRange = 127;
        return (int)(channelResidual > HalfRange ? PixelLayout.ChannelValueCount - channelResidual : channelResidual);
    }

    /// <summary>Per-channel floor average: (a ^ b) / 2 on each byte plus the shared bits, without carries between channels.</summary>
    private static uint Average(uint first, uint second)
    {
        const uint ClearLowestBitOfEachByte = 0xFEFEFEFE;
        return (((first ^ second) & ClearLowestBitOfEachByte) >> 1) + (first & second);
    }

    private static uint Select(uint left, uint above, uint aboveLeft)
    {
        int distanceToLeft = 0, distanceToAbove = 0;
        for (var shift = 0; shift < 32; shift += PixelLayout.BitsPerChannel)
        {
            var estimate = Channel(left, shift) + Channel(above, shift) - Channel(aboveLeft, shift);
            distanceToLeft += Math.Abs(estimate - Channel(left, shift));
            distanceToAbove += Math.Abs(estimate - Channel(above, shift));
        }

        return distanceToLeft < distanceToAbove ? left : above;
    }

    private static uint ClampedGradient(uint left, uint above, uint aboveLeft)
    {
        uint result = 0;
        for (var shift = 0; shift < 32; shift += PixelLayout.BitsPerChannel)
        {
            var gradient = Channel(left, shift) + Channel(above, shift) - Channel(aboveLeft, shift);
            result |= (uint)Math.Clamp(gradient, 0, PixelLayout.ChannelMaximum) << shift;
        }

        return result;
    }

    private static int Channel(uint argb, int shift)
    {
        return (int)((argb >> shift) & PixelLayout.ChannelMask);
    }
}
