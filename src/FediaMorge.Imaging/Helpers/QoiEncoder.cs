// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Imaging.Helpers;

/// <summary>QOI encoder implemented from the specification.</summary>
internal sealed class QoiEncoder
{
    private readonly MemoryStream _output;
    private readonly uint[] _recentColors = new uint[QoiFormat.IndexSize];
    private uint _previousPixel = QoiFormat.Pack(0, 0, 0, PixelLayout.OpaqueAlpha);
    private int _runLength;

    private QoiEncoder(int capacity)
    {
        _output = new MemoryStream(capacity);
    }

    /// <summary>Encodes <paramref name="image" /> as a QOI file.</summary>
    public static byte[] Encode(RawImage image)
    {
        var pixelCount = image.Width * image.Height;
        var encoder = new QoiEncoder(QoiFormat.HeaderSize + pixelCount * 2);
        encoder.WriteHeader(image.Width, image.Height);
        encoder.WritePixels(image.Pixels, pixelCount);
        encoder._output.Write(QoiFormat.EndMarker);
        return encoder._output.ToArray();
    }

    private void WriteHeader(int width, int height)
    {
        Span<byte> header = stackalloc byte[QoiFormat.HeaderSize];
        QoiFormat.Magic.CopyTo(header);
        BinaryPrimitives.WriteUInt32BigEndian(header[QoiFormat.WidthOffset..], (uint)width);
        BinaryPrimitives.WriteUInt32BigEndian(header[QoiFormat.HeightOffset..], (uint)height);
        header[QoiFormat.ChannelsOffset] = QoiFormat.RgbaChannels;
        header[QoiFormat.ColorSpaceOffset] = QoiFormat.SrgbColorSpace;
        _output.Write(header);
    }

    private void WritePixels(byte[] bgraPixels, int pixelCount)
    {
        for (var pixelIndex = 0; pixelIndex < pixelCount; pixelIndex++)
        {
            var byteOffset = pixelIndex * PixelLayout.BytesPerPixel;
            var pixel = QoiFormat.Pack(
                bgraPixels[byteOffset + PixelLayout.RedOffset],
                bgraPixels[byteOffset + PixelLayout.GreenOffset],
                bgraPixels[byteOffset + PixelLayout.BlueOffset],
                bgraPixels[byteOffset + PixelLayout.AlphaOffset]);

            if (pixel == _previousPixel)
            {
                _runLength++;
                var isLastPixel = pixelIndex == pixelCount - 1;
                if (_runLength == QoiFormat.MaxRunLength || isLastPixel) FlushRun();
                continue;
            }

            FlushRun();
            WritePixel(pixel);
            _previousPixel = pixel;
        }
    }

    /// <summary>Emits the pending run; the stored value is the run length minus one.</summary>
    private void FlushRun()
    {
        if (_runLength == 0) return;
        _output.WriteByte((byte)(QoiFormat.RunTag | (_runLength - 1)));
        _runLength = 0;
    }

    private void WritePixel(uint pixel)
    {
        var hash = QoiFormat.Hash(pixel);
        if (_recentColors[hash] == pixel)
        {
            _output.WriteByte((byte)(QoiFormat.IndexTag | hash));
            return;
        }

        _recentColors[hash] = pixel;
        if (QoiFormat.Alpha(pixel) == QoiFormat.Alpha(_previousPixel)) WriteColorChange(pixel);
        else WriteFullPixel(QoiFormat.RgbaTag, pixel, true);
    }

    /// <summary>Same alpha as the previous pixel: use the smallest of the DIFF, LUMA or RGB chunks that fits.</summary>
    private void WriteColorChange(uint pixel)
    {
        // Differences wrap around (e.g. 1 − 255 = 2), which is why they are computed as signed bytes.
        var redDifference = (sbyte)(QoiFormat.Red(pixel) - QoiFormat.Red(_previousPixel));
        var greenDifference = (sbyte)(QoiFormat.Green(pixel) - QoiFormat.Green(_previousPixel));
        var blueDifference = (sbyte)(QoiFormat.Blue(pixel) - QoiFormat.Blue(_previousPixel));
        var redMinusGreen = redDifference - greenDifference;
        var blueMinusGreen = blueDifference - greenDifference;

        if (IsSmallDifference(redDifference) && IsSmallDifference(greenDifference) && IsSmallDifference(blueDifference))
        {
            // DIFF chunk: tag | dr+2 (bits 5-4) | dg+2 (bits 3-2) | db+2 (bits 1-0).
            var bias = QoiFormat.SmallDifferenceBias;
            _output.WriteByte((byte)(QoiFormat.DifferenceTag | ((redDifference + bias) << 4) |
                                     ((greenDifference + bias) << 2) | (blueDifference + bias)));
        }
        else if (FitsLuma(greenDifference, redMinusGreen, blueMinusGreen))
        {
            // LUMA chunk: tag | dg+32, then (dr−dg+8) in the high nibble and (db−dg+8) in the low nibble.
            _output.WriteByte((byte)(QoiFormat.LumaTag | (greenDifference + QoiFormat.LumaGreenBias)));
            _output.WriteByte((byte)(((redMinusGreen + QoiFormat.LumaRedBlueBias) << 4) |
                                     (blueMinusGreen + QoiFormat.LumaRedBlueBias)));
        }
        else
            WriteFullPixel(QoiFormat.RgbTag, pixel, false);
    }

    private static bool IsSmallDifference(int difference)
    {
        return difference is >= -2 and <= 1;
    }

    private static bool FitsLuma(int greenDifference, int redMinusGreen, int blueMinusGreen)
    {
        return greenDifference is >= -32 and <= 31 && redMinusGreen is >= -8 and <= 7 &&
               blueMinusGreen is >= -8 and <= 7;
    }

    private void WriteFullPixel(byte tag, uint pixel, bool includeAlpha)
    {
        _output.WriteByte(tag);
        _output.WriteByte(QoiFormat.Red(pixel));
        _output.WriteByte(QoiFormat.Green(pixel));
        _output.WriteByte(QoiFormat.Blue(pixel));
        if (includeAlpha) _output.WriteByte(QoiFormat.Alpha(pixel));
    }
}
