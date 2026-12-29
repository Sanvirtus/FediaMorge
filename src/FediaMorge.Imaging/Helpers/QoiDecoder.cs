// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Imaging.Helpers;

/// <summary>QOI decoder implemented from the specification.</summary>
internal sealed class QoiDecoder
{
    private const long MaxPixelCount = 400_000_000;

    private readonly byte[] _data;
    private readonly uint[] _recentColors = new uint[QoiFormat.IndexSize];
    private uint _currentPixel = QoiFormat.Pack(0, 0, 0, PixelLayout.OpaqueAlpha);
    private int _readPosition = QoiFormat.HeaderSize;
    private int _remainingRun;

    private QoiDecoder(byte[] data)
    {
        _data = data;
    }

    /// <summary>Decodes a QOI file.</summary>
    public static RawImage Decode(byte[] data)
    {
        if (data.Length < QoiFormat.HeaderSize + QoiFormat.EndMarker.Length || !QoiFormat.IsQoi(data))
            throw new InvalidDataException("Not a QOI image.");

        var width = (int)BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(QoiFormat.WidthOffset));
        var height = (int)BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(QoiFormat.HeightOffset));
        if (width <= 0 || height <= 0 || (long)width * height > MaxPixelCount)
            throw new InvalidDataException("Invalid QOI dimensions.");

        var pixels = new byte[width * height * PixelLayout.BytesPerPixel];
        new QoiDecoder(data).DecodeInto(pixels);
        return new RawImage(width, height, pixels);
    }

    private void DecodeInto(byte[] bgraPixels)
    {
        var chunksEnd = _data.Length - QoiFormat.EndMarker.Length;
        for (var byteOffset = 0; byteOffset < bgraPixels.Length; byteOffset += PixelLayout.BytesPerPixel)
        {
            if (_remainingRun > 0)
                _remainingRun--;
            else if (_readPosition < chunksEnd)
            {
                ReadChunk();

                // The decoder remembers every pixel it produces, mirroring the encoder's color index.
                _recentColors[QoiFormat.Hash(_currentPixel)] = _currentPixel;
            }

            bgraPixels[byteOffset + PixelLayout.BlueOffset] = QoiFormat.Blue(_currentPixel);
            bgraPixels[byteOffset + PixelLayout.GreenOffset] = QoiFormat.Green(_currentPixel);
            bgraPixels[byteOffset + PixelLayout.RedOffset] = QoiFormat.Red(_currentPixel);
            bgraPixels[byteOffset + PixelLayout.AlphaOffset] = QoiFormat.Alpha(_currentPixel);
        }
    }

    private void ReadChunk()
    {
        var tagByte = _data[_readPosition++];
        if (tagByte == QoiFormat.RgbTag)
        {
            _currentPixel = QoiFormat.Pack(_data[_readPosition], _data[_readPosition + 1], _data[_readPosition + 2],
                QoiFormat.Alpha(_currentPixel));
            _readPosition += 3;
        }
        else if (tagByte == QoiFormat.RgbaTag)
        {
            _currentPixel = QoiFormat.Pack(_data[_readPosition], _data[_readPosition + 1], _data[_readPosition + 2],
                _data[_readPosition + 3]);
            _readPosition += 4;
        }
        else
            ReadTwoBitTagChunk(tagByte);
    }

    private void ReadTwoBitTagChunk(byte tagByte)
    {
        var payload = tagByte & QoiFormat.SixBitPayloadMask;
        switch (tagByte & QoiFormat.TwoBitTagMask)
        {
            case QoiFormat.IndexTag:
                _currentPixel = _recentColors[payload];
                break;
            case QoiFormat.DifferenceTag:
                // Payload bits: dr (5-4), dg (3-2), db (1-0), each stored with a bias of 2.
                AddDifference(
                    ((payload >> 4) & QoiFormat.TwoBitMask) - QoiFormat.SmallDifferenceBias,
                    ((payload >> 2) & QoiFormat.TwoBitMask) - QoiFormat.SmallDifferenceBias,
                    (payload & QoiFormat.TwoBitMask) - QoiFormat.SmallDifferenceBias);
                break;
            case QoiFormat.LumaTag:
                ReadLumaChunk(payload);
                break;
            default:
                _remainingRun = payload; // stored as length − 1; this pixel is the first of the run
                break;
        }
    }

    /// <summary>LUMA: green difference in the tag byte, red/blue differences relative to green in the next byte.</summary>
    private void ReadLumaChunk(int greenPayload)
    {
        var secondByte = _data[_readPosition++];
        var greenDifference = greenPayload - QoiFormat.LumaGreenBias;
        var redMinusGreen = ((secondByte >> 4) & QoiFormat.FourBitMask) - QoiFormat.LumaRedBlueBias;
        var blueMinusGreen = (secondByte & QoiFormat.FourBitMask) - QoiFormat.LumaRedBlueBias;
        AddDifference(greenDifference + redMinusGreen, greenDifference, greenDifference + blueMinusGreen);
    }

    /// <summary>Adds per-channel differences with byte wrap-around.</summary>
    private void AddDifference(int redDifference, int greenDifference, int blueDifference)
    {
        var red = (byte)(QoiFormat.Red(_currentPixel) + redDifference);
        var green = (byte)(QoiFormat.Green(_currentPixel) + greenDifference);
        var blue = (byte)(QoiFormat.Blue(_currentPixel) + blueDifference);
        _currentPixel = QoiFormat.Pack(red, green, blue, QoiFormat.Alpha(_currentPixel));
    }
}
