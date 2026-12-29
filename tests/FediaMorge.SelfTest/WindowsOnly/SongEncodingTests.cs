// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;
using FediaMorge.Media.Services;
using FediaMorge.Music.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>Generated songs saved through the Windows encoders.</summary>
internal static class SongEncodingTests
{
    private const int SignatureBytes = 12;
    private const int ShortSongSeed = 1; // classical seed 1 is under a minute

    private static readonly byte[] AsfSignature = [0x30, 0x26, 0xB2, 0x75]; // the start of the ASF header object's GUID

    private static readonly MusicGeneratorService Generator =
        new(new WindowsAudioFileEncoder(WindowsTestServices.Video));

    [SelfTest]
    public static async Task SavesSongsInEveryFormat()
    {
        var song = Generator.Describe("classical", ShortSongSeed);
        var folder = TestFiles.PathFor("generated-songs");
        Directory.CreateDirectory(folder);
        foreach (var format in Generator.SaveFormats)
        {
            var path = Path.Combine(folder, "song" + format.Extension);
            File.Delete(path);
            await Generator.SaveAsync(song, path, format);
            var header = new byte[SignatureBytes];
            await using (var file = File.OpenRead(path)) file.ReadExactly(header);
            Check.That(HasSignature(format.Extension, header), $"{format.Extension} starts with its signature");
            Console.WriteLine($"    {format.Extension}: {new FileInfo(path).Length / 1024} KB");
        }
    }

    /// <summary>The magic bytes each container starts with.</summary>
    private static bool HasSignature(string extension, byte[] header)
    {
        return extension switch
        {
            ".wav" => Encoding.ASCII.GetString(header, 0, 4) == "RIFF",
            ".flac" => Encoding.ASCII.GetString(header, 0, 4) == "fLaC",
            ".m4a" => Encoding.ASCII.GetString(header, 4, 4) == "ftyp",
            ".mp3" => Encoding.ASCII.GetString(header, 0, 3) == "ID3" || header[0] == byte.MaxValue,
            ".wma" => header.AsSpan(0, AsfSignature.Length).SequenceEqual(AsfSignature),
            _ => false
        };
    }
}
