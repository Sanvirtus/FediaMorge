// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     The decoder's dictionary: a ring buffer of the most recent output that matches copy from. Bytes written since
///     the last <see cref="Deliver" /> are handed to the reader in order.
/// </summary>
internal sealed class LzmaOutputWindow(int size)
{
    private readonly byte[] _buffer = new byte[size];
    private int _position;

    /// <summary>Bytes written since the last dictionary reset (the position used for the position contexts).</summary>
    public long TotalPosition { get; private set; }

    /// <summary>Bytes written but not yet handed out.</summary>
    public int Undelivered { get; private set; }

    public int Size => _buffer.Length;

    /// <summary>Forgets the history (LZMA2 dictionary reset).</summary>
    public void Reset()
    {
        TotalPosition = 0;
    }

    /// <summary>True when a match <paramref name="distance" /> (zero-based) points at bytes that exist.</summary>
    public bool IsValidDistance(uint distance)
    {
        return distance < TotalPosition && distance < (uint)_buffer.Length;
    }

    public void PutByte(byte value)
    {
        _buffer[_position] = value;
        if (++_position == _buffer.Length) _position = 0;
        TotalPosition++;
        Undelivered++;
    }

    /// <summary>The byte <paramref name="distance" /> + 1 positions back (distance is zero-based).</summary>
    public byte GetByte(uint distance)
    {
        var index = _position - (int)distance - 1;
        return _buffer[index < 0 ? index + _buffer.Length : index];
    }

    /// <summary>
    ///     Repeats <paramref name="length" /> bytes from <paramref name="distance" /> + 1 back (they may overlap the
    ///     output).
    /// </summary>
    public void CopyMatch(uint distance, int length)
    {
        var source = _position - (int)distance - 1;
        if (source < 0) source += _buffer.Length;
        for (var remaining = length; remaining > 0; remaining--)
        {
            _buffer[_position] = _buffer[source];
            if (++_position == _buffer.Length) _position = 0;
            if (++source == _buffer.Length) source = 0;
        }

        TotalPosition += length;
        Undelivered += length;
    }

    /// <summary>Writes uncompressed bytes (an LZMA2 stored chunk).</summary>
    public void PutBytes(ReadOnlySpan<byte> data)
    {
        foreach (var value in data) PutByte(value);
    }

    /// <summary>Copies up to <paramref name="target" />.Length undelivered bytes out, oldest first.</summary>
    public int Deliver(Span<byte> target)
    {
        var count = Math.Min(target.Length, Undelivered);
        var start = _position - Undelivered;
        if (start < 0) start += _buffer.Length;
        var firstPart = Math.Min(count, _buffer.Length - start);
        _buffer.AsSpan(start, firstPart).CopyTo(target);
        _buffer.AsSpan(0, count - firstPart).CopyTo(target[firstPart..]);
        Undelivered -= count;
        return count;
    }
}
