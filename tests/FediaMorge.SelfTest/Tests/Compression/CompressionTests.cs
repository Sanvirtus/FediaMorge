// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;
using FediaMorge.Compression.Helpers;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Compression;

/// <summary>The LZMA2 coder written from the specification: every level decodes back to the input, in any piece sizes.</summary>
internal static class CompressionTests
{
    private const int TextLines = 30_000;
    private const int RandomBytes = 300_000;
    private const int ZeroBytes = 3_000_000;
    private const int WritePiece = 77_777;
    private const int StoredOverheadLimit = 64;

    private static readonly ArchiveCompressionLevel[] Levels =
    [
        ArchiveCompressionLevel.Fastest, ArchiveCompressionLevel.Normal, ArchiveCompressionLevel.Maximum,
        ArchiveCompressionLevel.Ultra
    ];

    [SelfTest]
    public static void Lzma2RoundTripsAtEveryLevel()
    {
        var samples = new (string Name, byte[] Data)[]
        {
            ("empty", []),
            ("one byte", [42]),
            ("text over several chunks", MixedText()),
            ("random", RandomData()),
            ("zeros", new byte[ZeroBytes])
        };
        foreach (var (name, data) in samples)
        {
            foreach (var level in Levels)
            {
                var (packed, property) = Encode(data, level);
                Check.SequenceEqual(data, Decode(packed, property), $"{name} at {level}");
            }
        }
    }

    [SelfTest]
    public static void IncompressibleDataIsStoredNotExpanded()
    {
        var data = RandomData();
        var (packed, _) = Encode(data, ArchiveCompressionLevel.Ultra);
        Check.That(packed.Length <= data.Length + StoredOverheadLimit,
            $"random data grows by {packed.Length - data.Length} bytes only");
    }

    [SelfTest]
    public static void TextShrinksMoreAtHigherLevels()
    {
        var data = MixedText();
        var fastest = Encode(data, ArchiveCompressionLevel.Fastest).Packed.Length;
        var ultra = Encode(data, ArchiveCompressionLevel.Ultra).Packed.Length;
        Check.That(ultra <= fastest, $"ultra {ultra} bytes, fastest {fastest} bytes");
        Check.That(ultra * 10 < data.Length, $"text packs below a tenth ({ultra} of {data.Length} bytes)");
    }

    [SelfTest]
    public static void Crc32MatchesTheStandardCheckValue()
    {
        const uint StandardCheck = 0xCBF43926;
        Check.Equal(StandardCheck, Crc32.Compute("123456789"u8), "CRC-32 of \"123456789\"");
        var running = Crc32.Append(Crc32.Start(), "12345"u8);
        Check.Equal(StandardCheck, Crc32.Finish(Crc32.Append(running, "6789"u8)), "CRC-32 in two pieces");
    }

    private static (byte[] Packed, byte Property) Encode(byte[] data, ArchiveCompressionLevel level)
    {
        var settings = LzmaEncoderSettings.For(level).FitTo(data.Length);
        using var packed = new MemoryStream();
        var encoder = new Lzma2Encoder(packed, settings);
        for (var offset = 0; offset < data.Length; offset += WritePiece)
            encoder.Write(data.AsSpan(offset, Math.Min(WritePiece, data.Length - offset)));
        encoder.Finish();
        return (packed.ToArray(), Lzma2Encoder.DictionaryProperty(settings.DictionarySize));
    }

    private static byte[] Decode(byte[] packed, byte property)
    {
        using var decoder = new Lzma2DecoderStream(new MemoryStream(packed),
            Lzma2DecoderStream.DictionarySizeFromProperty(property));
        using var output = new MemoryStream();
        decoder.CopyTo(output);
        return output.ToArray();
    }

    /// <summary>Repetitive text with numbers and some noise: matches of every length and distance, about 1.7 MB.</summary>
    private static byte[] MixedText()
    {
        var random = new Random(7);
        var text = new StringBuilder();
        for (var line = 0; line < TextLines; line++)
        {
            text.Append("Line ").Append(line).Append(": value=").Append(random.Next(1000))
                .Append(" Fedia Morge, LZMA2 test\n");
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    private static byte[] RandomData()
    {
        var data = new byte[RandomBytes];
        new Random(3).NextBytes(data);
        return data;
    }
}
