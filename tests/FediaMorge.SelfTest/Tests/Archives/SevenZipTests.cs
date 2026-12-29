// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using System.Text;
using FediaMorge.Archives.Enums;
using FediaMorge.Archives.Helpers;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Archives;

/// <summary>
///     7z archives: programs get the x86 filter, single files come out of a solid block, damage is caught, Windows'
///     tar agrees.
/// </summary>
internal static class SevenZipTests
{
    private const int ProgramBytes = 200_000;
    private const int CallEvery = 7;
    private const int TextLines = 3000;
    private const int DamagedOffset = 100;
    private const int TarTimeoutMilliseconds = 60_000;

    private static readonly SevenZipArchiveHandler Handler = new();

    [SelfTest]
    public static void ProgramsAndOtherFilesRoundTrip()
    {
        var source = CreateSource("sevenzip-source");
        var archive = Create(source, "mixed.7z", ArchiveCompressionLevel.Maximum);
        var entries = Handler.List(archive, CancellationToken.None);
        Check.That(entries.Any(entry => entry is { Path: "sevenzip-source/bin/tool.dll", IsDirectory: false }),
            "program listed");
        Check.That(entries.Any(entry => entry is { Path: "sevenzip-source/empty", IsDirectory: true }),
            "empty folder listed");
        Check.That(entries.Any(entry => entry is { Path: "sevenzip-source/zero.txt", Size: 0, IsDirectory: false }),
            "empty file listed");

        var destination = FreshFolder("sevenzip-out");
        Handler.Extract(archive, _ => true, Target(destination), new ArchiveProgress(1, null), CancellationToken.None);
        CheckSameTree(source, Path.Combine(destination, "sevenzip-source"), "7z round trip");
    }

    [SelfTest]
    public static void ExtractsOneFileFromTheMiddleOfASolidBlock()
    {
        var source = CreateSource("sevenzip-pick");
        var archive = Create(source, "pick.7z", ArchiveCompressionLevel.Normal);
        var destination = FreshFolder("sevenzip-pick-out");
        Handler.Extract(archive, entry => entry.Path.EndsWith("b.txt", StringComparison.Ordinal), Target(destination),
            new ArchiveProgress(1, null),
            CancellationToken.None);
        var picked = Path.Combine(destination, "sevenzip-pick", "texts", "b.txt");
        Check.SequenceEqual(File.ReadAllBytes(Path.Combine(source, "texts", "b.txt")), File.ReadAllBytes(picked),
            "picked file");
        Check.Equal(1, Directory.GetFiles(destination, "*", SearchOption.AllDirectories).Length,
            "only the picked file written");
    }

    [SelfTest]
    public static void DamagedDataIsReported()
    {
        var source = CreateSource("sevenzip-damage");
        var archive = Create(source, "damaged.7z", ArchiveCompressionLevel.Store);
        using (var file = File.Open(archive, FileMode.Open, FileAccess.ReadWrite))
        {
            file.Position = DamagedOffset;
            var original = file.ReadByte();
            file.Position = DamagedOffset;
            file.WriteByte((byte)~original);
        }

        var reported = false;
        try
        {
            Handler.Extract(archive, _ => true, Target(FreshFolder("sevenzip-damage-out")),
                new ArchiveProgress(1, null), CancellationToken.None);
        }
        catch (InvalidDataException)
        {
            reported = true;
        }

        Check.That(reported, "CRC mismatch reported");
    }

    [SelfTest]
    public static void WindowsTarReadsAndWritesTheSameArchives()
    {
        var tar = Path.Combine(Environment.SystemDirectory, "tar.exe");
        if (!File.Exists(tar)) throw new SelfTestSkippedException("Windows tar.exe is not available");
        var source = CreateSource("sevenzip-tar");
        var ours = Create(source, "for-tar.7z", ArchiveCompressionLevel.Ultra);
        var unpackedByTar = FreshFolder("sevenzip-tar-out");
        RunTar(tar, $"-xf \"{ours}\" -C \"{unpackedByTar}\"");
        CheckSameTree(source, Path.Combine(unpackedByTar, "sevenzip-tar"), "tar.exe unpacks our 7z");

        var theirs = Path.Combine(TestFiles.PathFor("archives"), "from-tar.7z");
        File.Delete(theirs);
        RunTar(tar, $"-cf \"{theirs}\" --format 7zip -C \"{Path.GetDirectoryName(source)}\" sevenzip-tar");
        var unpackedByUs = FreshFolder("sevenzip-tar-ours");
        Handler.Extract(theirs, _ => true, Target(unpackedByUs), new ArchiveProgress(1, null),
            CancellationToken.None);
        CheckSameTree(source, Path.Combine(unpackedByUs, "sevenzip-tar"), "we unpack tar.exe's 7z");
    }

    private static ExtractionTarget Target(string folder)
    {
        return new ExtractionTarget(folder, ExistingFileAction.KeepBoth);
    }

    private static string Create(string source, string name, ArchiveCompressionLevel level)
    {
        var archive = Path.Combine(TestFiles.PathFor("archives"), name);
        File.Delete(archive);
        Handler.Create(archive, ArchiveSourceCollector.Collect([source], archive), level, new ArchiveProgress(1, null),
            CancellationToken.None);
        return archive;
    }

    /// <summary>ASCII names only, so Windows tar.exe can write them under any code page.</summary>
    private static string CreateSource(string name)
    {
        var root = FreshFolder(name);
        Directory.CreateDirectory(Path.Combine(root, "bin"));
        Directory.CreateDirectory(Path.Combine(root, "texts"));
        Directory.CreateDirectory(Path.Combine(root, "empty"));
        File.WriteAllBytes(Path.Combine(root, "bin", "tool.dll"), FakeProgram());
        var text = new StringBuilder();
        for (var line = 0; line < TextLines; line++) text.AppendLine($"Entry {line} of the archive test.");
        File.WriteAllText(Path.Combine(root, "texts", "a.txt"), text.ToString());
        File.WriteAllText(Path.Combine(root, "texts", "b.txt"), text.ToString().ToUpperInvariant());
        File.WriteAllText(Path.Combine(root, "texts", "c.txt"), "short");
        File.WriteAllBytes(Path.Combine(root, "zero.txt"), []);
        return root;
    }

    /// <summary>Bytes with a CALL instruction (E8 + nearby target) every few bytes, as in x86 code.</summary>
    private static byte[] FakeProgram()
    {
        var data = new byte[ProgramBytes];
        var random = new Random(5);
        random.NextBytes(data);
        for (var position = 0; position + CallEvery < data.Length; position += CallEvery)
        {
            data[position] = 0xE8;
            BitConverter.TryWriteBytes(data.AsSpan(position + 1), random.Next(-4096, 4096));
        }

        return data;
    }

    private static string FreshFolder(string name)
    {
        var folder = Path.Combine(TestFiles.PathFor("archives"), name);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        Directory.CreateDirectory(folder);
        return folder;
    }

    private static void CheckSameTree(string expected, string actual, string what)
    {
        foreach (var folder in Directory.EnumerateDirectories(expected, "*", SearchOption.AllDirectories))
        {
            Check.That(Directory.Exists(Path.Combine(actual, Path.GetRelativePath(expected, folder))),
                $"{what}: folder {Path.GetFileName(folder)}");
        }

        foreach (var file in Directory.EnumerateFiles(expected, "*", SearchOption.AllDirectories))
        {
            var copy = Path.Combine(actual, Path.GetRelativePath(expected, file));
            Check.That(File.Exists(copy), $"{what}: {Path.GetFileName(file)} exists");
            Check.SequenceEqual(File.ReadAllBytes(file), File.ReadAllBytes(copy), $"{what}: {Path.GetFileName(file)}");
        }
    }

    private static void RunTar(string tar, string arguments)
    {
        using var process = Process.Start(new ProcessStartInfo(tar, arguments)
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true })!;
        var errors = process.StandardError.ReadToEnd();
        if (!process.WaitForExit(TarTimeoutMilliseconds)) process.Kill();
        Check.Equal(0, process.ExitCode, $"tar.exe {arguments}: {errors}");
    }
}
