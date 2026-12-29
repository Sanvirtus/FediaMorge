// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Undoes the BCJ2 x86 filter, which splits code into four streams: the main bytes, the absolute targets of CALL
///     (E8) instructions, those of JMP (E9) and conditional jumps (0F 8x), and a range-coded bit per branch saying
///     whether its target was moved out. Moved targets are turned back into the relative form the code had.
/// </summary>
public sealed class Bcj2DecoderStream : ReadOnlyDecoderStream
{
    private const int StreamBufferSize = 1 << 16;
    private const int AddressSize = 4;
    private const int BitsPerByte = 8;
    private const byte CallOpcode = 0xE8;
    private const byte JumpOpcode = 0xE9;
    private const byte OpcodeEvenMask = 0xFE;
    private const byte ConditionalPrefix = 0x0F;
    private const byte ConditionalMask = 0xF0;
    private const byte ConditionalOpcode = 0x80;
    private const int JumpProbability = 256;
    private const int ConditionalProbability = 257;
    private const int ProbabilityCount = 258;
    private readonly byte[] _address = new byte[AddressSize];
    private readonly Stream _bits;
    private readonly Stream _calls;
    private readonly RangeDecoder _decoder = new();
    private readonly Stream _jumps;

    private readonly Stream _main;
    private readonly ushort[] _probabilities = new ushort[ProbabilityCount];
    private int _addressIndex = AddressSize;
    private long _left;
    private uint _outputPosition;
    private byte _previous;

    /// <summary>Decodes <paramref name="unpackSize" /> bytes from the four BCJ2 streams, in the order 7z stores them.</summary>
    public Bcj2DecoderStream(Stream main, Stream calls, Stream jumps, Stream bits, long unpackSize)
    {
        _main = new BufferedStream(main, StreamBufferSize);
        _calls = new BufferedStream(calls, StreamBufferSize);
        _jumps = new BufferedStream(jumps, StreamBufferSize);
        _bits = bits;
        _left = unpackSize;
        Array.Fill(_probabilities, LzmaConstants.ProbabilityInitial);
        _decoder.Initialize(bits);
    }

    /// <inheritdoc />
    protected override int ReadCore(Span<byte> buffer)
    {
        var written = 0;
        while (written < buffer.Length && _left > 0)
        {
            if (_addressIndex < AddressSize)
            {
                Emit(buffer, ref written, _address[_addressIndex++]);
                continue;
            }

            var value = _main.ReadByte();
            if (value < 0) throw new InvalidDataException("The compressed data is damaged or incomplete.");
            var opcode = (byte)value;
            Emit(buffer, ref written, opcode);
            if (!IsBranch(_previous, opcode))
            {
                _previous = opcode;
                continue;
            }

            if (_left > 0) DecodeBranch(opcode);
        }

        return written;
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _main.Dispose();
            _calls.Dispose();
            _jumps.Dispose();
            _bits.Dispose();
        }

        base.Dispose(disposing);
    }

    private static bool IsBranch(byte previous, byte opcode)
    {
        return (opcode & OpcodeEvenMask) == CallOpcode ||
               (previous == ConditionalPrefix && (opcode & ConditionalMask) == ConditionalOpcode);
    }

    private void Emit(Span<byte> buffer, ref int written, byte value)
    {
        buffer[written++] = value;
        _outputPosition++;
        _left--;
    }

    /// <summary>Reads whether this branch's target was moved out and, if so, queues it back in relative form.</summary>
    private void DecodeBranch(byte opcode)
    {
        var index = opcode switch
        {
            CallOpcode => _previous,
            JumpOpcode => JumpProbability,
            _ => ConditionalProbability
        };
        if (_decoder.DecodeBit(_probabilities, index) == 0)
        {
            _previous = opcode;
            return;
        }

        var source = opcode == CallOpcode ? _calls : _jumps;
        Span<byte> target = stackalloc byte[AddressSize];
        source.ReadExactly(target);
        var relative = BinaryPrimitives.ReadUInt32BigEndian(target) - (_outputPosition + AddressSize);
        BinaryPrimitives.WriteUInt32LittleEndian(_address, relative);
        _addressIndex = 0;
        _previous = (byte)(relative >> (BitsPerByte * (AddressSize - 1)));
    }
}
