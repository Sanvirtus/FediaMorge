// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>Numbers from the published 7z format description (7zFormat.txt).</summary>
internal static class SevenZipConstants
{
    /// <summary>The fixed part at the start of every 7z file: signature, version and where the header is.</summary>
    public const int SignatureHeaderSize = 32;

    public const byte FormatMajorVersion = 0;

    public const byte FormatMinorVersion = 4;

    /// <summary>Property identifiers of the header.</summary>
    public const int End = 0x00;

    public const int Header = 0x01;
    public const int ArchiveProperties = 0x02;
    public const int AdditionalStreamsInfo = 0x03;
    public const int MainStreamsInfo = 0x04;
    public const int FilesInfo = 0x05;
    public const int PackInfo = 0x06;
    public const int UnpackInfo = 0x07;
    public const int SubStreamsInfo = 0x08;
    public const int Size = 0x09;
    public const int Crc = 0x0A;
    public const int Folder = 0x0B;
    public const int CodersUnpackSize = 0x0C;
    public const int NumUnpackStream = 0x0D;
    public const int EmptyStream = 0x0E;
    public const int EmptyFile = 0x0F;
    public const int Anti = 0x10;
    public const int Name = 0x11;
    public const int ModificationTime = 0x14;
    public const int WindowsAttributes = 0x15;
    public const int EncodedHeader = 0x17;

    /// <summary>Coder flags: low four bits are the method id length.</summary>
    public const int CoderIdSizeMask = 0x0F;

    public const int CoderIsComplex = 0x10;
    public const int CoderHasProperties = 0x20;
    public const int CoderHasAlternatives = 0x80;

    public const uint DirectoryAttribute = 0x10;
    public const uint ArchiveAttribute = 0x20;

    /// <summary>"7z" BC AF 27 1C.</summary>
    public static ReadOnlySpan<byte> Signature => [0x37, 0x7A, 0xBC, 0xAF, 0x27, 0x1C];

    /// <summary>Method ids of the coders Fedia Morge reads.</summary>
    public static ReadOnlySpan<byte> CopyMethod => [0x00];

    public static ReadOnlySpan<byte> Lzma2Method => [0x21];
    public static ReadOnlySpan<byte> LzmaMethod => [0x03, 0x01, 0x01];
    public static ReadOnlySpan<byte> BcjX86Method => [0x03, 0x03, 0x01, 0x03];
    public static ReadOnlySpan<byte> Bcj2Method => [0x03, 0x03, 0x01, 0x1B];
    public static ReadOnlySpan<byte> DeflateMethod => [0x04, 0x01, 0x08];
    public static ReadOnlySpan<byte> AesMethod => [0x06, 0xF1, 0x07, 0x01];
}
