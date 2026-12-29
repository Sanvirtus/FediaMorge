// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Reads an LZMA2 stream (the default method of 7z and xz): a series of chunks, each either stored or LZMA-coded
///     with its own range coder, which may reset the dictionary, the state or the lc/lp/pb properties.
/// </summary>
public sealed class Lzma2DecoderStream : ReadOnlyDecoderStream
{
    private const byte EndControl = 0x00;
    private const byte StoredWithDictionaryResetControl = 0x01;
    private const byte StoredControl = 0x02;
    private const byte LzmaControlFlag = 0x80;
    private const int ResetShift = 5;
    private const int ResetMask = 0x03;
    private const int ResetState = 1;
    private const int ResetStateAndProperties = 2;
    private const int ResetEverything = 3;
    private const int UnpackedHighMask = 0x1F;
    private const int UnpackedHighShift = 16;
    private const int ChunkBufferSize = 1 << 16;
    private readonly byte[] _chunk = new byte[ChunkBufferSize];
    private readonly LzmaDecoder _decoder = new();
    private readonly RangeDecoder _rangeDecoder = new();

    private readonly Stream _source;
    private readonly LzmaOutputWindow _window;
    private bool _chunkIsLzma;
    private int _chunkRemaining;
    private bool _finished;
    private bool _needDictionaryReset = true;
    private bool _needProperties = true;

    /// <summary>Decodes from <paramref name="source" />; <paramref name="unpackedSize" /> (when known) keeps the window small.</summary>
    public Lzma2DecoderStream(Stream source, uint dictionarySize, long unpackedSize = long.MaxValue)
    {
        _source = source;
        _window = new LzmaOutputWindow(LzmaDecoderStream.WindowSize(dictionarySize, unpackedSize));
    }

    /// <summary>The dictionary size a 7z/xz LZMA2 property byte stands for.</summary>
    public static uint DictionarySizeFromProperty(byte property)
    {
        const int PropertyMaximum = 40;
        const int SizeShift = 11;
        if (property > PropertyMaximum) throw new InvalidDataException("The LZMA2 dictionary size is invalid.");
        if (property == PropertyMaximum) return uint.MaxValue;
        return (2u | (property & 1u)) << (property / 2 + SizeShift);
    }

    /// <inheritdoc />
    protected override int ReadCore(Span<byte> buffer)
    {
        if (_window.Undelivered > 0) return _window.Deliver(buffer);
        while (_chunkRemaining == 0)
        {
            if (_finished || !ReadChunkHeader())
                return 0;
        }

        var step = Math.Min(_chunkRemaining, Math.Min(_window.Size, ChunkBufferSize));
        if (_chunkIsLzma)
        {
            if (_decoder.Decode(_rangeDecoder, _window, step)) throw Damaged();
            if (_chunkRemaining == step && !_rangeDecoder.IsFinishedOk) throw Damaged();
        }
        else
        {
            _source.ReadExactly(_chunk.AsSpan(0, step));
            _window.PutBytes(_chunk.AsSpan(0, step));
        }

        _chunkRemaining -= step;
        return _window.Deliver(buffer);
    }

    /// <summary>Reads the next chunk header; false at the end marker.</summary>
    private bool ReadChunkHeader()
    {
        var control = ReadByte(_source);
        if (control == EndControl)
        {
            _finished = true;
            return false;
        }

        if (control < LzmaControlFlag) return ReadStoredHeader(control);
        var reset = (control >> ResetShift) & ResetMask;
        if (reset == ResetEverything) ResetDictionary();
        else if (_needDictionaryReset) throw Damaged();

        Span<byte> sizes = stackalloc byte[4];
        _source.ReadExactly(sizes);
        _chunkRemaining = ((control & UnpackedHighMask) << UnpackedHighShift) +
                          BinaryPrimitives.ReadUInt16BigEndian(sizes) + 1;
        var packedSize = BinaryPrimitives.ReadUInt16BigEndian(sizes[2..]) + 1;
        if (reset >= ResetStateAndProperties)
        {
            var properties = LzmaProperties.Parse(ReadByte(_source));
            if (properties.LiteralContextBits + properties.LiteralPositionBits > LzmaConstants.LiteralBitsMax)
                throw Damaged();
            _decoder.SetProperties(properties);
            _needProperties = false;
        }
        else if (_needProperties) throw Damaged();

        if (reset >= ResetState) _decoder.ResetState();
        _source.ReadExactly(_chunk.AsSpan(0, packedSize));
        _rangeDecoder.Initialize(_chunk, 0, packedSize);
        _chunkIsLzma = true;
        return true;
    }

    private bool ReadStoredHeader(int control)
    {
        if (control == StoredWithDictionaryResetControl) ResetDictionary();
        else if (control != StoredControl || _needDictionaryReset) throw Damaged();
        Span<byte> size = stackalloc byte[2];
        _source.ReadExactly(size);
        _chunkRemaining = BinaryPrimitives.ReadUInt16BigEndian(size) + 1;
        _chunkIsLzma = false;
        return true;
    }

    private void ResetDictionary()
    {
        _window.Reset();
        _needDictionaryReset = false;
    }

    private static byte ReadByte(Stream source)
    {
        var value = source.ReadByte();
        return value < 0 ? throw new InvalidDataException("The compressed data ends too early.") : (byte)value;
    }

    private static InvalidDataException Damaged()
    {
        return new InvalidDataException("The compressed data is damaged.");
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing) _source.Dispose();
        base.Dispose(disposing);
    }
}
