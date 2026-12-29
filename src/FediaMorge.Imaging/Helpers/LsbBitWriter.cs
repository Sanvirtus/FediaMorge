// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Bit writer that packs values least-significant-bit first, as required by WebP lossless (VP8L).</summary>
internal sealed class LsbBitWriter(int capacityHint)
{
    private const int BitsPerByte = 8;
    private const int MaxBitsPerWrite = 32;
    private const int MinimumCapacity = 1024;

    private readonly MemoryStream _stream = new(Math.Max(MinimumCapacity, capacityHint));
    private int _pendingBitCount;
    private ulong _pendingBits;

    /// <summary>Appends the low <paramref name="bitCount" /> bits of <paramref name="value" /> (0–32 bits).</summary>
    public void Write(uint value, int bitCount)
    {
        if (bitCount == 0) return;

        // Keep only the requested low bits, then place them above the bits already pending.
        var mask = bitCount == MaxBitsPerWrite ? uint.MaxValue : (1u << bitCount) - 1;
        _pendingBits |= (ulong)(value & mask) << _pendingBitCount;
        _pendingBitCount += bitCount;

        // Emit every complete byte, lowest bits first.
        while (_pendingBitCount >= BitsPerByte)
        {
            _stream.WriteByte((byte)_pendingBits);
            _pendingBits >>= BitsPerByte;
            _pendingBitCount -= BitsPerByte;
        }
    }

    /// <summary>Flushes pending bits (zero-padded to a full byte) and returns everything written.</summary>
    public byte[] ToArray()
    {
        if (_pendingBitCount > 0)
        {
            _stream.WriteByte((byte)_pendingBits);
            _pendingBits = 0;
            _pendingBitCount = 0;
        }

        return _stream.ToArray();
    }
}
