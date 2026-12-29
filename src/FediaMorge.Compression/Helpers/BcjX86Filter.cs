// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     The x86 branch filter ("BCJ") of 7z and xz. x86 CALL and JMP instructions (E8/E9) hold relative targets; the
///     encoder turns them into absolute addresses, which repeat across a program and so compress better. Decoding turns
///     them back. A small state remembers recent E8/E9 bytes so the same bytes are converted on both sides.
/// </summary>
public static class BcjX86Filter
{
    public const int InstructionSize = 5;
    private const uint MaskBits = 0x7;
    private const int OpcodeMask = 0xFE;
    private const int CallOpcode = 0xE8;
    private const int MaskReachLimit = 3;
    private const int AddressBits = 32;
    private const int HighByteShift = 24;
    private const int BitsPerByte = 8;
    private const uint LowAddressMask = 0x00FFFFFFu;
    private const uint HighByteSet = 0xFF000000u;

    private static ReadOnlySpan<bool> AllowedByMask => [true, true, true, false, true, false, false, false];

    private static ReadOnlySpan<byte> ByteIndexByMask => [0, 1, 2, 2, 3, 3, 3, 3];

    /// <summary>
    ///     Converts the instructions in <paramref name="data" />, which starts at stream offset
    ///     <paramref name="startPosition" />.
    ///     Returns how many bytes are final; the rest (at most four) must be passed again with the following data.
    /// </summary>
    public static int Convert(Span<byte> data, uint startPosition, ref uint state, bool encoding)
    {
        if (data.Length < InstructionSize) return 0;
        var instructionEnd = startPosition + InstructionSize;
        var mask = state & MaskBits;
        var position = 0;
        var previous = -1;
        var limit = data.Length - (InstructionSize - 1);
        while (true)
        {
            while (position < limit && (data[position] & OpcodeMask) != CallOpcode) position++;
            if (position >= limit) break;

            var gap = position - previous;
            if (gap > MaskReachLimit) mask = 0;
            else
            {
                mask = (mask << (gap - 1)) & MaskBits;
                if (mask != 0 && (!AllowedByMask[(int)mask] ||
                                  IsAddressHighByte(data[position + 4 - ByteIndexByMask[(int)mask]])))
                {
                    previous = position;
                    mask = ((mask << 1) & MaskBits) | 1;
                    position++;
                    continue;
                }
            }

            previous = position;
            if (!IsAddressHighByte(data[position + 4]))
            {
                mask = ((mask << 1) & MaskBits) | 1;
                position++;
                continue;
            }

            ConvertAddress(data.Slice(position + 1, sizeof(uint)), instructionEnd + (uint)position, mask, encoding);
            position += InstructionSize;
        }

        var tail = position - previous;
        state = tail > MaskReachLimit ? 0 : (mask << (tail - 1)) & MaskBits;
        return position;
    }

    private static void ConvertAddress(Span<byte> address, uint instructionEnd, uint mask, bool encoding)
    {
        var source = BinaryPrimitives.ReadUInt32LittleEndian(address);
        uint target;
        while (true)
        {
            target = encoding ? instructionEnd + source : source - instructionEnd;
            if (mask == 0) break;
            var shift = ByteIndexByMask[(int)mask] * BitsPerByte;
            if (!IsAddressHighByte((byte)(target >> (HighByteShift - shift)))) break;
            source = target ^ ((1u << (AddressBits - shift)) - 1);
        }

        // The top byte becomes 00 or FF again, following bit 24.
        target = (target & LowAddressMask) | (((target >> HighByteShift) & 1) != 0 ? HighByteSet : 0u);
        BinaryPrimitives.WriteUInt32LittleEndian(address, target);
    }

    /// <summary>Near targets have a top address byte of 00 or FF; only those are converted.</summary>
    private static bool IsAddressHighByte(byte value)
    {
        return value is 0 or byte.MaxValue;
    }
}
