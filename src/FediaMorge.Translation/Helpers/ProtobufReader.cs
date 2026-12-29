// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Translation.Helpers;

/// <summary>Minimal protocol-buffers wire-format reader (enough to read SentencePiece model files).</summary>
internal sealed class ProtobufReader(ReadOnlyMemory<byte> data)
{
    /// <summary>Wire type: base-128 varint.</summary>
    public const int VarintWireType = 0;

    /// <summary>Wire type: 64-bit fixed.</summary>
    public const int Fixed64WireType = 1;

    /// <summary>Wire type: length-delimited bytes / nested message.</summary>
    public const int LengthDelimitedWireType = 2;

    /// <summary>Wire type: 32-bit fixed.</summary>
    public const int Fixed32WireType = 5;

    private const int WireTypeBits = 3;
    private const int WireTypeMask = 0x7;
    private const int VarintPayloadMask = 0x7F;
    private const int VarintContinuationFlag = 0x80;
    private const int VarintPayloadBits = 7;

    private int _position;

    /// <summary>True when all bytes have been consumed.</summary>
    public bool IsAtEnd => _position >= data.Length;

    /// <summary>Reads a field key: field number in the upper bits, wire type in the low 3 bits.</summary>
    public (int FieldNumber, int WireType) ReadKey()
    {
        var key = ReadVarint();
        return ((int)(key >> WireTypeBits), (int)(key & WireTypeMask));
    }

    /// <summary>Reads a varint: 7 payload bits per byte, least significant group first, high bit = "more follows".</summary>
    public ulong ReadVarint()
    {
        ulong value = 0;
        for (var shift = 0;; shift += VarintPayloadBits)
        {
            var current = data.Span[_position++];
            value |= (ulong)(current & VarintPayloadMask) << shift;
            if ((current & VarintContinuationFlag) == 0) return value;
        }
    }

    /// <summary>Reads a little-endian 32-bit float.</summary>
    public float ReadFloat()
    {
        var value = BinaryPrimitives.ReadSingleLittleEndian(data.Span[_position..]);
        _position += sizeof(float);
        return value;
    }

    /// <summary>Reads a length-delimited payload.</summary>
    public ReadOnlyMemory<byte> ReadBytes()
    {
        var length = (int)ReadVarint();
        var slice = data.Slice(_position, length);
        _position += length;
        return slice;
    }

    /// <summary>Reads a length-delimited UTF-8 string.</summary>
    public string ReadString()
    {
        return Encoding.UTF8.GetString(ReadBytes().Span);
    }

    /// <summary>Skips a field of the given wire type.</summary>
    public void Skip(int wireType)
    {
        switch (wireType)
        {
            case VarintWireType: ReadVarint(); break;
            case Fixed64WireType: _position += sizeof(ulong); break;
            case LengthDelimitedWireType: ReadBytes(); break;
            case Fixed32WireType: _position += sizeof(uint); break;
            default: throw new InvalidDataException($"Unsupported protobuf wire type {wireType}.");
        }
    }
}
