// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Numerics;
using System.Text;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     A tiny pickle virtual machine supporting the opcodes PyTorch emits for state dicts (protocols 2–4).
///     It never executes code (see <see cref="PickleObjectFactory" />).
/// </summary>
internal sealed class PickleReader(Stream stream)
{
    private const int FrameLengthSize = 8;
    private const int BitsPerByte = 8;
    private const int MaximumInlineLongBytes = 8;
    private readonly Stack<int> _markPositions = new();

    private readonly Dictionary<long, object?> _memo = [];
    private readonly Stack<object?> _stack = new();

    /// <summary>Every storage referenced while loading (needed to know storage data types in legacy checkpoints).</summary>
    public List<StorageReference> StorageReferences { get; } = [];

    /// <summary>Executes opcodes until STOP and returns the resulting object.</summary>
    public object? Load()
    {
        while (true)
        {
            var opcode = ReadByte();
            if (opcode == PickleOpcodes.Stop) return _stack.Pop();

            var handled = TryPushValue(opcode) || TryHandleMemo(opcode) || TryBuildCollection(opcode) ||
                          TryHandleObject(opcode);
            if (!handled)
            {
                throw new InvalidDataException(
                    $"Unsupported pickle opcode 0x{opcode:X2} at offset {stream.Position - 1}.");
            }
        }
    }

    private bool TryPushValue(byte opcode)
    {
        object? value;
        switch (opcode)
        {
            case PickleOpcodes.Protocol:
                ReadByte();
                return true;
            case PickleOpcodes.Frame:
                ReadBytes(FrameLengthSize);
                return true;
            case PickleOpcodes.None: value = null; break;
            case PickleOpcodes.True: value = true; break;
            case PickleOpcodes.False: value = false; break;
            case PickleOpcodes.OneByteInteger: value = (long)ReadByte(); break;
            case PickleOpcodes.TwoByteInteger:
                value = (long)BinaryPrimitives.ReadUInt16LittleEndian(ReadBytes(sizeof(ushort))); break;
            case PickleOpcodes.FourByteInteger: value = (long)ReadInt32(); break;
            case PickleOpcodes.ShortLong: value = ReadLong(ReadByte()); break;
            case PickleOpcodes.Long: value = ReadLong(ReadInt32()); break;
            case PickleOpcodes.Float: value = BinaryPrimitives.ReadDoubleBigEndian(ReadBytes(sizeof(double))); break;
            case PickleOpcodes.Unicode: value = Encoding.UTF8.GetString(ReadBytes(ReadInt32())); break;
            case PickleOpcodes.ShortUnicode: value = Encoding.UTF8.GetString(ReadBytes(ReadByte())); break;
            case PickleOpcodes.LongUnicode:
                value = Encoding.UTF8.GetString(
                    ReadBytes((int)BinaryPrimitives.ReadInt64LittleEndian(ReadBytes(sizeof(long))))); break;
            case PickleOpcodes.ShortByteString: value = Encoding.Latin1.GetString(ReadBytes(ReadByte())); break;
            case PickleOpcodes.ByteString: value = Encoding.Latin1.GetString(ReadBytes(ReadInt32())); break;
            case PickleOpcodes.ShortBytes: value = ReadBytes(ReadByte()); break;
            case PickleOpcodes.Bytes: value = ReadBytes(ReadInt32()); break;
            default: return false;
        }

        _stack.Push(value);
        return true;
    }

    private bool TryHandleMemo(byte opcode)
    {
        switch (opcode)
        {
            case PickleOpcodes.MemoPut:
                _memo[ReadByte()] = _stack.Peek();
                return true;
            case PickleOpcodes.LongMemoPut:
                _memo[BinaryPrimitives.ReadUInt32LittleEndian(ReadBytes(sizeof(uint)))] = _stack.Peek();
                return true;
            case PickleOpcodes.Memoize:
                _memo[_memo.Count] = _stack.Peek();
                return true;
            case PickleOpcodes.MemoGet:
                _stack.Push(_memo[ReadByte()]);
                return true;
            case PickleOpcodes.LongMemoGet:
                _stack.Push(_memo[BinaryPrimitives.ReadUInt32LittleEndian(ReadBytes(sizeof(uint)))]);
                return true;
            default: return false;
        }
    }

    private bool TryBuildCollection(byte opcode)
    {
        switch (opcode)
        {
            case PickleOpcodes.Mark:
                _markPositions.Push(_stack.Count);
                return true;
            case PickleOpcodes.EmptyDictionary:
                _stack.Push(new Dictionary<object, object?>());
                return true;
            case PickleOpcodes.EmptyList:
                _stack.Push(new List<object?>());
                return true;
            case PickleOpcodes.EmptyTuple:
                _stack.Push(Array.Empty<object?>());
                return true;
            case PickleOpcodes.Tuple:
                _stack.Push(PopToMark().ToArray());
                return true;
            case PickleOpcodes.Tuple1:
                _stack.Push(PopItems(1));
                return true;
            case PickleOpcodes.Tuple2:
                _stack.Push(PopItems(2));
                return true;
            case PickleOpcodes.Tuple3:
                _stack.Push(PopItems(3));
                return true;
            case PickleOpcodes.Append:
            {
                var item = _stack.Pop();
                ((List<object?>)_stack.Peek()!).Add(item);
                return true;
            }
            case PickleOpcodes.Appends:
            {
                var items = PopToMark();
                ((List<object?>)_stack.Peek()!).AddRange(items);
                return true;
            }
            case PickleOpcodes.SetItem:
            {
                var value = _stack.Pop();
                var key = _stack.Pop()!;
                ((Dictionary<object, object?>)_stack.Peek()!)[key] = value;
                return true;
            }
            case PickleOpcodes.SetItems:
                SetItemsFromMark();
                return true;
            default: return false;
        }
    }

    private bool TryHandleObject(byte opcode)
    {
        switch (opcode)
        {
            case PickleOpcodes.Global:
                _stack.Push(new PickleGlobal(ReadLine(), ReadLine()));
                return true;
            case PickleOpcodes.StackGlobal:
            {
                var name = (string)_stack.Pop()!;
                var module = (string)_stack.Pop()!;
                _stack.Push(new PickleGlobal(module, name));
                return true;
            }

            case PickleOpcodes.PersistentId:
            {
                var reference = PickleObjectFactory.CreateStorageReference(_stack.Pop());
                StorageReferences.Add(reference);
                _stack.Push(reference);
                return true;
            }

            case PickleOpcodes.Reduce or PickleOpcodes.NewObject:
            {
                var arguments = (object?[])_stack.Pop()!;
                var callable = _stack.Pop();
                _stack.Push(PickleObjectFactory.Reduce(callable, arguments));
                return true;
            }

            case PickleOpcodes.Build:
                _stack.Pop(); // object state (e.g. OrderedDict metadata) is irrelevant for weights
                return true;
            default:
                return false;
        }
    }

    private void SetItemsFromMark()
    {
        var items = PopToMark();
        var dictionary = (Dictionary<object, object?>)_stack.Peek()!;
        for (var pairStart = 0; pairStart + 1 < items.Count; pairStart += 2)
            dictionary[items[pairStart]!] = items[pairStart + 1];
    }

    private List<object?> PopToMark()
    {
        var mark = _markPositions.Pop();
        var items = new List<object?>(_stack.Count - mark);
        while (_stack.Count > mark) items.Add(_stack.Pop());
        items.Reverse();
        return items;
    }

    private object?[] PopItems(int count)
    {
        var items = new object?[count];
        for (var position = count - 1; position >= 0; position--) items[position] = _stack.Pop();
        return items;
    }

    /// <summary>Little-endian two's-complement integer of arbitrary length.</summary>
    private object ReadLong(int length)
    {
        var bytes = ReadBytes(length);
        if (length == 0) return 0L;
        if (length > MaximumInlineLongBytes) return new BigInteger(bytes);

        long value = 0;
        for (var byteIndex = length - 1; byteIndex >= 0; byteIndex--) value = (value << BitsPerByte) | bytes[byteIndex];
        var unusedBits = (MaximumInlineLongBytes - length) * BitsPerByte;
        return (value << unusedBits) >> unusedBits; // shift up and back down to sign-extend
    }

    private int ReadInt32()
    {
        return BinaryPrimitives.ReadInt32LittleEndian(ReadBytes(sizeof(int)));
    }

    private byte ReadByte()
    {
        var value = stream.ReadByte();
        if (value < 0) throw new EndOfStreamException("Unexpected end of pickle data.");
        return (byte)value;
    }

    private byte[] ReadBytes(int count)
    {
        var buffer = new byte[count];
        stream.ReadExactly(buffer);
        return buffer;
    }

    private string ReadLine()
    {
        var builder = new StringBuilder();
        for (var character = ReadByte(); character != '\n'; character = ReadByte()) builder.Append((char)character);
        return builder.ToString();
    }
}
