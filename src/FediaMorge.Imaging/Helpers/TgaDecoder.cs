// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Reads uncompressed and RLE true-color (24/32-bit) and grayscale (8-bit) TGA images.</summary>
internal sealed class TgaDecoder
{
    private const int BitsPerByte = 8;

    private readonly byte[] _data;
    private int _readPosition;

    private TgaDecoder(byte[] data)
    {
        _data = data;
    }

    private int Width => TgaFormat.ReadUInt16(_data, TgaFormat.WidthOffset);

    private int Height => TgaFormat.ReadUInt16(_data, TgaFormat.HeightOffset);

    private int ImageType => _data[TgaFormat.ImageTypeOffset];

    private int BitsPerPixel => _data[TgaFormat.BitsPerPixelOffset];

    private int BytesPerSourcePixel => BitsPerPixel / BitsPerByte;

    private int Descriptor => _data[TgaFormat.DescriptorOffset];

    private bool IsGrayscale => ImageType is TgaFormat.UncompressedGrayscale or TgaFormat.RleGrayscale;

    private bool IsRunLengthEncoded => ImageType is TgaFormat.RleTrueColor or TgaFormat.RleGrayscale;

    /// <summary>Decodes a TGA file.</summary>
    public static RawImage Decode(byte[] data)
    {
        if (data.Length < TgaFormat.HeaderSize) throw new InvalidDataException("TGA file is truncated.");
        var decoder = new TgaDecoder(data);
        decoder.ValidateAndLocatePixels();
        return decoder.Orient(decoder.ReadPixels());
    }

    private void ValidateAndLocatePixels()
    {
        if (ImageType is not (TgaFormat.UncompressedTrueColor or TgaFormat.UncompressedGrayscale
            or TgaFormat.RleTrueColor or TgaFormat.RleGrayscale))
            throw new InvalidDataException($"Unsupported TGA image type {ImageType}.");
        if (IsGrayscale ? BitsPerPixel != 8 : BitsPerPixel is not (24 or 32))
            throw new InvalidDataException($"Unsupported TGA bit depth {BitsPerPixel}.");
        if (Width == 0 || Height == 0) throw new InvalidDataException("Invalid TGA dimensions.");

        // Pixel data follows the header, the optional image id and the optional color map.
        var hasColorMap = _data[TgaFormat.ColorMapTypeOffset] != 0;
        var colorMapEntryBytes = (_data[TgaFormat.ColorMapEntryBitsOffset] + BitsPerByte - 1) / BitsPerByte;
        var colorMapBytes = hasColorMap
            ? TgaFormat.ReadUInt16(_data, TgaFormat.ColorMapLengthOffset) * colorMapEntryBytes
            : 0;
        _readPosition = TgaFormat.HeaderSize + _data[TgaFormat.IdLengthOffset] + colorMapBytes;
    }

    private byte[] ReadPixels()
    {
        var pixelCount = Width * Height;
        var decoded = new byte[pixelCount * PixelLayout.BytesPerPixel];
        var pixelsWritten = 0;
        while (pixelsWritten < pixelCount)
        {
            var (repeatCount, literalCount) = IsRunLengthEncoded ? ReadPacketHeader() : (1, 1);
            for (var literal = 0; literal < literalCount && pixelsWritten < pixelCount; literal++)
            {
                var pixel = ReadPixel();
                for (var repeat = 0; repeat < repeatCount && pixelsWritten < pixelCount; repeat++, pixelsWritten++)
                    pixel.CopyTo(decoded.AsSpan(pixelsWritten * PixelLayout.BytesPerPixel));
            }
        }

        FixMissingAlpha(decoded);
        return decoded;
    }

    /// <summary>RLE packet header: high bit = run packet, low 7 bits = pixel count − 1.</summary>
    private (int RepeatCount, int LiteralCount) ReadPacketHeader()
    {
        var packetHeader = _data[_readPosition++];
        var count = (packetHeader & TgaFormat.PacketCountMask) + 1;
        return (packetHeader & TgaFormat.RunPacketFlag) != 0 ? (count, 1) : (1, count);
    }

    /// <summary>Reads one source pixel and returns it as BGRA.</summary>
    private byte[] ReadPixel()
    {
        if (_readPosition + BytesPerSourcePixel > _data.Length)
            throw new InvalidDataException("TGA file is truncated.");
        var start = _readPosition;
        _readPosition += BytesPerSourcePixel;
        if (IsGrayscale) return [_data[start], _data[start], _data[start], PixelLayout.OpaqueAlpha];

        var alpha = BytesPerSourcePixel == PixelLayout.BytesPerPixel
            ? _data[start + PixelLayout.AlphaOffset]
            : PixelLayout.OpaqueAlpha;
        return
        [
            _data[start + PixelLayout.BlueOffset], _data[start + PixelLayout.GreenOffset],
            _data[start + PixelLayout.RedOffset], alpha
        ];
    }

    /// <summary>Some writers declare 32 bits but leave alpha at zero; treat a fully transparent image as opaque.</summary>
    private void FixMissingAlpha(byte[] decoded)
    {
        var declaresNoAlphaBits = (Descriptor & TgaFormat.AlphaBitsMask) == 0;
        if (BytesPerSourcePixel != PixelLayout.BytesPerPixel || !declaresNoAlphaBits) return;

        for (var alphaIndex = PixelLayout.AlphaOffset;
             alphaIndex < decoded.Length;
             alphaIndex += PixelLayout.BytesPerPixel)
        {
            if (decoded[alphaIndex] != 0)
                return;
        }

        for (var alphaIndex = PixelLayout.AlphaOffset;
             alphaIndex < decoded.Length;
             alphaIndex += PixelLayout.BytesPerPixel)
            decoded[alphaIndex] = PixelLayout.OpaqueAlpha;
    }

    /// <summary>Default TGA origin is bottom-left; the descriptor can flip rows and/or columns.</summary>
    private RawImage Orient(byte[] decoded)
    {
        var topDown = (Descriptor & TgaFormat.TopToBottomFlag) != 0;
        var rightToLeft = (Descriptor & TgaFormat.RightToLeftFlag) != 0;
        if (topDown && !rightToLeft) return new RawImage(Width, Height, decoded);

        var oriented = new byte[decoded.Length];
        for (var row = 0; row < Height; row++)
        {
            var sourceRow = topDown ? row : Height - 1 - row;
            for (var column = 0; column < Width; column++)
            {
                var sourceColumn = rightToLeft ? Width - 1 - column : column;
                var sourceOffset = (sourceRow * Width + sourceColumn) * PixelLayout.BytesPerPixel;
                var targetOffset = (row * Width + column) * PixelLayout.BytesPerPixel;
                Buffer.BlockCopy(decoded, sourceOffset, oriented, targetOffset, PixelLayout.BytesPerPixel);
            }
        }

        return new RawImage(Width, Height, oriented);
    }
}
