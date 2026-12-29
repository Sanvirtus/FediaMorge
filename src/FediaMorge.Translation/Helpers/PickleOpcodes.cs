// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>Pickle opcodes (Python's pickletools) that PyTorch state dicts use.</summary>
internal static class PickleOpcodes
{
    public const byte Protocol = 0x80;
    public const byte Frame = 0x95;
    public const byte Stop = (byte)'.';
    public const byte Mark = (byte)'(';
    public const byte EmptyDictionary = (byte)'}';
    public const byte EmptyList = (byte)']';
    public const byte EmptyTuple = (byte)')';
    public const byte None = (byte)'N';
    public const byte True = 0x88;
    public const byte False = 0x89;
    public const byte OneByteInteger = (byte)'K';
    public const byte TwoByteInteger = (byte)'M';
    public const byte FourByteInteger = (byte)'J';
    public const byte ShortLong = 0x8A;
    public const byte Long = 0x8B;
    public const byte Float = (byte)'G';
    public const byte Unicode = (byte)'X';
    public const byte ShortUnicode = 0x8C;
    public const byte LongUnicode = 0x8D;
    public const byte ShortByteString = (byte)'U';
    public const byte ByteString = (byte)'T';
    public const byte ShortBytes = (byte)'C';
    public const byte Bytes = (byte)'B';
    public const byte MemoPut = (byte)'q';
    public const byte LongMemoPut = (byte)'r';
    public const byte Memoize = 0x94;
    public const byte MemoGet = (byte)'h';
    public const byte LongMemoGet = (byte)'j';
    public const byte Global = (byte)'c';
    public const byte StackGlobal = 0x93;
    public const byte Tuple = (byte)'t';
    public const byte Tuple1 = 0x85;
    public const byte Tuple2 = 0x86;
    public const byte Tuple3 = 0x87;
    public const byte Append = (byte)'a';
    public const byte Appends = (byte)'e';
    public const byte SetItem = (byte)'s';
    public const byte SetItems = (byte)'u';
    public const byte Build = (byte)'b';
    public const byte PersistentId = (byte)'Q';
    public const byte Reduce = (byte)'R';
    public const byte NewObject = 0x81;
}
