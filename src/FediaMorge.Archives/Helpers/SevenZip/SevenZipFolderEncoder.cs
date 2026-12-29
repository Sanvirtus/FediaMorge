// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Compression.Helpers;
using static FediaMorge.Archives.Helpers.SevenZip.SevenZipConstants;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>
///     Packs the data of one 7z folder into the archive: stored as is, LZMA2-compressed, or (for x86 programs) first
///     passed through the BCJ filter, which turns relative call/jump targets into absolute ones that repeat more.
/// </summary>
internal sealed class SevenZipFolderEncoder
{
    private const int FilterBufferSize = 1 << 16;
    private readonly byte _dictionaryProperty;
    private readonly Lzma2Encoder? _encoder;
    private readonly byte[]? _filterBuffer;

    private readonly Stream _output;
    private readonly long _start;
    private int _filterPending;
    private uint _filterPosition;
    private uint _filterState;
    private long _unpackSize;

    /// <summary>
    ///     Starts a folder at the current end of <paramref name="output" />; <paramref name="dataSize" /> sizes the
    ///     dictionary.
    /// </summary>
    public SevenZipFolderEncoder(Stream output, ArchiveCompressionLevel level, long dataSize, bool x86Filter)
    {
        _output = output;
        _start = output.Position;
        if (level == ArchiveCompressionLevel.Store) return;
        var settings = LzmaEncoderSettings.For(level).FitTo(dataSize);
        _encoder = new Lzma2Encoder(output, settings);
        _dictionaryProperty = Lzma2Encoder.DictionaryProperty(settings.DictionarySize);
        if (x86Filter) _filterBuffer = new byte[FilterBufferSize];
    }

    /// <summary>Packs the next bytes of the folder.</summary>
    public void Write(ReadOnlySpan<byte> data)
    {
        _unpackSize += data.Length;
        if (_encoder is null) _output.Write(data);
        else if (_filterBuffer is null) _encoder.Write(data);
        else Filter(data);
    }

    /// <summary>Ends the folder; returns how it decodes, with the size it takes in the archive.</summary>
    public (SevenZipFolder Folder, long PackSize) Finish()
    {
        if (_encoder is null)
            return (Describe([new SevenZipCoder([.. CopyMethod], 1, 1, [])], []), _output.Position - _start);
        if (_filterBuffer is not null) _encoder.Write(_filterBuffer.AsSpan(0, _filterPending));
        _encoder.Finish();
        var lzma2 = new SevenZipCoder([.. Lzma2Method], 1, 1, [_dictionaryProperty]);
        var folder = _filterBuffer is null
            ? Describe([lzma2], [])
            : Describe([lzma2, new SevenZipCoder([.. BcjX86Method], 1, 1, [])], [new SevenZipBindPair(1, 0)]);
        return (folder, _output.Position - _start);
    }

    /// <summary>Converts through the filter; the few bytes it cannot decide on yet wait for the next data.</summary>
    private void Filter(ReadOnlySpan<byte> data)
    {
        while (!data.IsEmpty)
        {
            var count = Math.Min(data.Length, _filterBuffer!.Length - _filterPending);
            data[..count].CopyTo(_filterBuffer.AsSpan(_filterPending));
            data = data[count..];
            _filterPending += count;
            var done = BcjX86Filter.Convert(_filterBuffer.AsSpan(0, _filterPending), _filterPosition, ref _filterState,
                true);
            _encoder!.Write(_filterBuffer.AsSpan(0, done));
            _filterBuffer.AsSpan(done, _filterPending - done).CopyTo(_filterBuffer);
            _filterPending -= done;
            _filterPosition += (uint)done;
        }
    }

    /// <summary>
    ///     A folder whose coders all pass the full size along: the first reads the one packed stream, each next one the
    ///     output of the one before (the order 7-Zip writes, which other readers expect).
    /// </summary>
    private SevenZipFolder Describe(IReadOnlyList<SevenZipCoder> coders, IReadOnlyList<SevenZipBindPair> bindPairs)
    {
        return new SevenZipFolder
        {
            Coders = coders,
            BindPairs = bindPairs,
            PackedStreams = [0],
            UnpackSizes = Enumerable.Repeat(_unpackSize, coders.Count).ToArray()
        };
    }
}
