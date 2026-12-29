// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Reads a plain LZMA stream of known size (the LZMA method of 7z archives): five property bytes give lc/lp/pb and
///     the dictionary size, then the range-coded data follows.
/// </summary>
public sealed class LzmaDecoderStream : ReadOnlyDecoderStream
{
    private const int PropertiesSize = 5;
    private const int MinimumWindow = 1 << 12;
    private const int MaximumWindow = 1 << 30;
    private readonly LzmaDecoder _decoder = new();
    private readonly RangeDecoder _rangeDecoder = new();

    private readonly Stream _source;
    private readonly LzmaOutputWindow _window;
    private long _remaining;
    private bool _started;

    /// <summary>
    ///     Decodes <paramref name="unpackedSize" /> bytes from <paramref name="source" /> using the 5-byte
    ///     <paramref name="properties" />.
    /// </summary>
    public LzmaDecoderStream(Stream source, ReadOnlySpan<byte> properties, long unpackedSize)
    {
        if (properties.Length < PropertiesSize) throw new InvalidDataException("The LZMA properties are missing.");
        _source = source;
        _remaining = unpackedSize;
        var dictionarySize = BitConverter.ToUInt32(properties[1..PropertiesSize]);
        _window = new LzmaOutputWindow(WindowSize(dictionarySize, unpackedSize));
        _decoder.SetProperties(LzmaProperties.Parse(properties[0]));
        _decoder.ResetState();
    }

    /// <summary>
    ///     The ring buffer only needs to hold the dictionary, and never more than the whole output.
    /// </summary>
    internal static int WindowSize(uint dictionarySize, long unpackedSize)
    {
        return (int)Math.Clamp(Math.Min(dictionarySize, Math.Max(unpackedSize, 1)), MinimumWindow, MaximumWindow);
    }

    /// <inheritdoc />
    protected override int ReadCore(Span<byte> buffer)
    {
        if (_window.Undelivered == 0)
        {
            if (_remaining == 0) return 0;
            if (!_started)
            {
                _rangeDecoder.Initialize(_source);
                _started = true;
            }

            var step = (int)Math.Min(_remaining, _window.Size);
            if (_decoder.Decode(_rangeDecoder, _window, step))
                throw new InvalidDataException("The compressed data ends too early.");
            _remaining -= step;
        }

        return _window.Deliver(buffer);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing) _source.Dispose();
        base.Dispose(disposing);
    }
}
