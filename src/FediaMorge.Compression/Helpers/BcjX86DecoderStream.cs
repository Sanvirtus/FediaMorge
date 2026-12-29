// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Helpers;

/// <summary>Undoes the x86 branch filter on the data read from <paramref name="source" />.</summary>
public sealed class BcjX86DecoderStream(Stream source) : ReadOnlyDecoderStream
{
    private const int BufferSize = 1 << 16;

    private readonly byte[] _buffer = new byte[BufferSize];
    private uint _bufferPosition;
    private int _converted;
    private int _end;
    private bool _sourceEnded;
    private int _start;
    private uint _state;

    /// <inheritdoc />
    protected override int ReadCore(Span<byte> buffer)
    {
        while (_start == _converted)
        {
            if (_sourceEnded && _converted == _end) return 0;
            Refill();
        }

        var count = Math.Min(buffer.Length, _converted - _start);
        _buffer.AsSpan(_start, count).CopyTo(buffer);
        _start += count;
        return count;
    }

    /// <summary>Keeps the unconverted tail, reads more after it and converts what is final.</summary>
    private void Refill()
    {
        var tail = _end - _start;
        _buffer.AsSpan(_start, tail).CopyTo(_buffer);
        _bufferPosition += (uint)_start;
        _start = 0;
        _end = tail;
        while (!_sourceEnded && _end < _buffer.Length)
        {
            var read = source.Read(_buffer, _end, _buffer.Length - _end);
            if (read == 0) _sourceEnded = true;
            _end += read;
        }

        _converted = BcjX86Filter.Convert(_buffer.AsSpan(0, _end), _bufferPosition, ref _state, false);
        if (_sourceEnded) _converted = _end;
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing) source.Dispose();
        base.Dispose(disposing);
    }
}
