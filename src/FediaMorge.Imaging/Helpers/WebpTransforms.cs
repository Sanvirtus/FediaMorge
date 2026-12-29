// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>The VP8L subtract-green and predictor transforms (encoder side).</summary>
internal static class WebpTransforms
{
    /// <summary>Block size exponent for the predictor transform (2^4 = 16×16 pixel blocks).</summary>
    public const int PredictorBlockBits = 4;

    /// <summary>Number of blocks needed to cover <paramref name="size" /> pixels (rounding up).</summary>
    public static int BlockCount(int size, int blockBits)
    {
        return (size + (1 << blockBits) - 1) >> blockBits;
    }

    /// <summary>red −= green and blue −= green (mod 256), in place; decorrelates the color channels.</summary>
    public static void SubtractGreen(uint[] argbPixels)
    {
        for (var index = 0; index < argbPixels.Length; index++)
        {
            var pixel = argbPixels[index];
            var green = PixelLayout.Green(pixel);
            argbPixels[index] = PixelLayout.PackArgb(PixelLayout.Alpha(pixel), PixelLayout.Red(pixel) - green, green,
                PixelLayout.Blue(pixel) - green);
        }
    }

    /// <summary>
    ///     Chooses a predictor per block and returns the predictor sub-image (mode stored in the green channel)
    ///     plus the residual image.
    /// </summary>
    public static (uint[] Modes, uint[] Residuals) ApplyPredictor(uint[] argbPixels, int width, int height)
    {
        var blocksWide = BlockCount(width, PredictorBlockBits);
        var blocksHigh = BlockCount(height, PredictorBlockBits);
        var modes = new uint[blocksWide * blocksHigh];
        var residuals = new uint[argbPixels.Length];

        Parallel.For(0, blocksHigh, blockRow =>
        {
            for (var blockColumn = 0; blockColumn < blocksWide; blockColumn++)
            {
                var block = BlockBounds(blockColumn, blockRow, width, height);
                var mode = ChooseMode(argbPixels, width, block);
                modes[blockRow * blocksWide + blockColumn] =
                    PixelLayout.PackArgb(PixelLayout.OpaqueAlpha, 0, (uint)mode, 0);
                WriteResiduals(argbPixels, width, block, mode, residuals);
            }
        });

        return (modes, residuals);
    }

    private static PixelBlock BlockBounds(int blockColumn, int blockRow, int width, int height)
    {
        var blockSize = 1 << PredictorBlockBits;
        return new PixelBlock(
            blockColumn * blockSize,
            blockRow * blockSize,
            Math.Min(width, (blockColumn + 1) * blockSize),
            Math.Min(height, (blockRow + 1) * blockSize));
    }

    /// <summary>Picks the candidate mode with the smallest total residual inside the block.</summary>
    private static int ChooseMode(uint[] argbPixels, int width, PixelBlock block)
    {
        var bestMode = WebpPredictor.CandidateModes[0];
        var bestCost = long.MaxValue;
        foreach (var mode in WebpPredictor.CandidateModes)
        {
            var cost = BlockCost(argbPixels, width, block, mode, bestCost);
            if (cost < bestCost)
            {
                bestCost = cost;
                bestMode = mode;
            }
        }

        return bestMode;
    }

    /// <summary>Total residual cost of a mode; stops early once it cannot beat <paramref name="costToBeat" />.</summary>
    private static long BlockCost(uint[] argbPixels, int width, PixelBlock block, int mode, long costToBeat)
    {
        long cost = 0;
        for (var row = block.Top; row < block.Bottom && cost < costToBeat; row++)
        {
            for (var column = block.Left; column < block.Right; column++)
            {
                var predicted = WebpPredictor.Predict(argbPixels, width, column, row, mode);
                cost += WebpPredictor.ResidualCost(WebpPredictor.Subtract(argbPixels[row * width + column], predicted));
            }
        }

        return cost;
    }

    private static void WriteResiduals(uint[] argbPixels, int width, PixelBlock block, int mode, uint[] residuals)
    {
        for (var row = block.Top; row < block.Bottom; row++)
        {
            for (var column = block.Left; column < block.Right; column++)
            {
                var index = row * width + column;
                residuals[index] = WebpPredictor.Subtract(argbPixels[index],
                    WebpPredictor.Predict(argbPixels, width, column, row, mode));
            }
        }
    }
}
