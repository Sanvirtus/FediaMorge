// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Writes an LZMA2 stream. Input is coded with LZMA into chunks of at most 2 MiB that pack into at most 64 KiB; a
///     chunk that would not shrink is stored instead, and the coder state is reset after it, as the format requires.
/// </summary>
public sealed class Lzma2Encoder
{
    private const int ChunkUnpackedMax = 1 << 21;
    private const int ChunkPackedMax = 1 << 16;
    private const int StoredChunkMax = 1 << 16;

    /// <summary>Room kept in a chunk for the largest symbol and the range coder's flush.</summary>
    private const int SymbolMargin = 64;

    private const byte EndControl = 0x00;
    private const byte StoredWithDictionaryResetControl = 0x01;
    private const byte StoredControl = 0x02;
    private const byte LzmaControlFlag = 0x80;
    private const int ResetShift = 5;
    private const int UnpackedHighShift = 16;
    private const int MaximumDictionaryProperty = 40;
    private readonly LzmaEncoder _encoder = new(LzmaProperties.Default);
    private readonly LzmaMatchFinder _finder;
    private readonly byte[] _header = new byte[6];

    private readonly Stream _output;
    private readonly ILzmaParser _parser;
    private readonly List<LzmaDecision> _pending = [];
    private bool _needDictionaryReset = true;
    private bool _needProperties = true;
    private bool _needStateReset;
    private int _pendingIndex;
    private long _position;

    /// <summary>Starts a stream into <paramref name="output" /> (left open).</summary>
    public Lzma2Encoder(Stream output, LzmaEncoderSettings settings)
    {
        _output = output;
        _finder = new LzmaMatchFinder(settings);
        _parser = settings.UseOptimalParsing
            ? new LzmaOptimalParser(_finder, _encoder.Prices, _encoder.Properties, settings.NiceLength)
            : new LzmaGreedyParser(_finder);
    }

    /// <summary>The smallest 7z/xz LZMA2 property byte whose dictionary holds <paramref name="dictionarySize" /> bytes.</summary>
    public static byte DictionaryProperty(int dictionarySize)
    {
        for (byte property = 0; property < MaximumDictionaryProperty; property++)
        {
            if (Lzma2DecoderStream.DictionarySizeFromProperty(property) >= (uint)dictionarySize)
                return property;
        }

        return MaximumDictionaryProperty;
    }

    /// <summary>Compresses <paramref name="data" />; output is written as chunks fill up.</summary>
    public void Write(ReadOnlySpan<byte> data)
    {
        while (!data.IsEmpty)
        {
            var added = _finder.Append(data, _position);
            data = data[added..];
            EncodeAvailable(false);
        }
    }

    /// <summary>Compresses what is left and writes the end marker.</summary>
    public void Finish()
    {
        EncodeAvailable(true);
        _output.WriteByte(EndControl);
    }

    /// <summary>Codes chunks while there is input (keeping enough look-ahead for the parser unless finishing).</summary>
    private void EncodeAvailable(bool finishing)
    {
        while (_finder.End > _position && (finishing || _finder.End - _position >= LzmaMatchFinder.Lookahead))
            EncodeChunk(finishing);
    }

    private void EncodeChunk(bool finishing)
    {
        var range = _encoder.Range;
        range.Reset();
        var chunkStart = _position;
        while (true)
        {
            if (_pendingIndex == _pending.Count)
            {
                var available = _finder.End - _position;
                if (available == 0 || (!finishing && available < LzmaMatchFinder.Lookahead)) break;
                _pending.Clear();
                _pendingIndex = 0;
                _parser.Parse(_position, _encoder.State, _encoder.Repeats, _pending);
            }

            var decision = _pending[_pendingIndex];
            if (_position - chunkStart + decision.Length > ChunkUnpackedMax ||
                range.PendingSize > ChunkPackedMax - SymbolMargin) break;
            _encoder.Encode(decision, _finder.Buffer, (int)(_position - _finder.BufferBase), _position);
            _position += decision.Length;
            _pendingIndex++;
        }

        if (_position == chunkStart) return;
        range.Flush();
        var unpacked = (int)(_position - chunkStart);
        if (range.Output.Length >= unpacked) WriteStored(chunkStart, unpacked);
        else WriteLzmaChunk(unpacked);
    }

    private void WriteLzmaChunk(int unpacked)
    {
        var packed = _encoder.Range.Output;
        var reset = _needDictionaryReset ? 3 : _needProperties ? 2 : _needStateReset ? 1 : 0;
        _header[0] = (byte)(LzmaControlFlag | (reset << ResetShift) | ((unpacked - 1) >> UnpackedHighShift));
        BinaryPrimitives.WriteUInt16BigEndian(_header.AsSpan(1), (ushort)(unpacked - 1));
        BinaryPrimitives.WriteUInt16BigEndian(_header.AsSpan(3), (ushort)(packed.Length - 1));
        _header[5] = _encoder.Properties.ToByte();
        _output.Write(_header, 0, reset >= 2 ? _header.Length : _header.Length - 1);
        _output.Write(packed);
        _needDictionaryReset = _needProperties = _needStateReset = false;
    }

    /// <summary>
    ///     Stores bytes that did not compress. The coder has already changed its state for them, so it starts over and
    ///     the next LZMA chunk says so; decisions made for later bytes may use distances that are gone and are dropped.
    /// </summary>
    private void WriteStored(long chunkStart, int unpacked)
    {
        for (var offset = 0; offset < unpacked; offset += StoredChunkMax)
        {
            var size = Math.Min(StoredChunkMax, unpacked - offset);
            _header[0] = _needDictionaryReset ? StoredWithDictionaryResetControl : StoredControl;
            BinaryPrimitives.WriteUInt16BigEndian(_header.AsSpan(1), (ushort)(size - 1));
            _output.Write(_header, 0, 3);
            _output.Write(_finder.Buffer, (int)(chunkStart + offset - _finder.BufferBase), size);
            _needDictionaryReset = false;
        }

        _encoder.ResetState();
        _needStateReset = true;
        _pending.Clear();
        _pendingIndex = 0;
    }
}
