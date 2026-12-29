// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.IO.Compression;
using System.Text;
using FediaMorge.Archives.Helpers;
using FediaMorge.Archives.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Archives;

/// <summary>Archives: every creatable format round-trips files, folders and dates; nothing escapes the destination.</summary>
internal static class ArchiveTests
{
    private const int RepeatedLines = 4000;
    private const int RandomBytes = 70_000;

    private static readonly ArchiveService Archives = new();

    [SelfTest]
    public static async Task EveryFormatRoundTripsFilesAndFolders()
    {
        var source = CreateSampleFolder();
        foreach (var format in Archives.CreatableFormats)
        {
            var archive = Path.Combine(TestFiles.PathFor("archives"), "sample" + format.Extension);
            File.Delete(archive);
            await Archives.CreateAsync(new ArchiveCreateOptions
                { Sources = [source], OutputPath = archive, Format = format, Level = ArchiveCompressionLevel.Ultra });

            var contents = await Archives.OpenAsync(archive);
            Check.Equal(format.Id, contents.Format.Id, $"{format.Id} detected");
            Check.That(contents.Entries.Any(entry => entry is { Path: "sample/empty", IsDirectory: true }),
                $"{format.Id} keeps empty folders");
            Check.Equal(3, contents.FileCount, $"{format.Id} file count");

            var destination = Path.Combine(TestFiles.PathFor("archives"), "out-" + format.Id);
            if (Directory.Exists(destination)) Directory.Delete(destination, true);
            await Archives.ExtractAsync(contents, null, destination);
            foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
            {
                var copy = Path.Combine(destination, "sample", Path.GetRelativePath(source, file));
                Check.That(File.ReadAllBytes(copy).AsSpan().SequenceEqual(File.ReadAllBytes(file)),
                    $"{format.Id}: {Path.GetFileName(file)} identical");
            }

            Console.WriteLine($"    {format.Id}: {new FileInfo(archive).Length / 1024} KB");
        }
    }

    [SelfTest]
    public static async Task ExtractsOnlyTheSelectedFolder()
    {
        var source = CreateSampleFolder();
        var format = Archives.CreatableFormats[0];
        var archive = Path.Combine(TestFiles.PathFor("archives"), "selection" + format.Extension);
        File.Delete(archive);
        await Archives.CreateAsync(new ArchiveCreateOptions
            { Sources = [source], OutputPath = archive, Format = format });
        var contents = await Archives.OpenAsync(archive);
        var destination = Path.Combine(TestFiles.PathFor("archives"), "selection");
        if (Directory.Exists(destination)) Directory.Delete(destination, true);
        await Archives.ExtractAsync(contents, ["sample/texts"], destination);
        Check.That(File.Exists(Path.Combine(destination, "sample", "texts", "notes.txt")), "selected folder unpacked");
        Check.That(!File.Exists(Path.Combine(destination, "sample", "random.bin")), "other files left in the archive");

        var viewed = await Archives.ExtractForViewingAsync(contents, "sample/random.bin");
        Check.Equal(RandomBytes, (int)new FileInfo(viewed).Length, "single file unpacked for viewing");
        Archives.DeleteViewingFiles();
        Check.That(!File.Exists(viewed), "viewing copies removed");
    }

    [SelfTest]
    public static async Task RefusesEntriesThatEscapeTheDestination()
    {
        var archive = Path.Combine(TestFiles.PathFor("archives"), "evil.zip");
        File.Delete(archive);
        using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create))
        {
            using var writer = new StreamWriter(zip.CreateEntry("../../escaped.txt").Open());
            writer.Write("should never be written");
        }

        var contents = await Archives.OpenAsync(archive);
        var destination = Path.Combine(TestFiles.PathFor("archives"), "evil-out");
        var refused = false;
        try
        {
            await Archives.ExtractAsync(contents, null, destination);
        }
        catch (InvalidDataException)
        {
            refused = true;
        }

        Check.That(refused, "zip slip refused");
        Check.That(!File.Exists(Path.GetFullPath(Path.Combine(destination, "..", "..", "escaped.txt"))),
            "nothing written outside");
    }

    [SelfTest]
    public static void DetectsFormatsByTheirLongestExtension()
    {
        Check.Equal("tar.gz", ArchiveFormats.Find("photos.TAR.GZ")?.Format.Id, ".tar.gz before .gz");
        Check.Equal("gz", ArchiveFormats.Find("log.txt.gz")?.Format.Id, "single gzip file");
        Check.Equal("photos", ArchiveFormats.NameWithoutExtension(Path.Combine("a", "photos.tar.br")),
            "name without extensions");
        Check.That(ArchiveFormats.Find("movie.mp4") is null, "not an archive");
    }

    [SelfTest]
    public static async Task KeepsFilesThatDifferOnlyInCase()
    {
        var source = Path.Combine(TestFiles.PathFor("archives"), "case");
        Directory.CreateDirectory(source);
        File.WriteAllText(Path.Combine(source, "Name.txt"), "upper");
        File.WriteAllText(Path.Combine(source, "name.txt"), "lower");
        if (Directory.GetFiles(source).Length == 1)
            throw new SelfTestSkippedException("this file system does not tell upper and lower case apart");

        foreach (var format in Archives.CreatableFormats)
        {
            var archive = Path.Combine(TestFiles.PathFor("archives"), "case" + format.Extension);
            await Archives.CreateAsync(new ArchiveCreateOptions
                { Sources = [source], OutputPath = archive, Format = format, Level = ArchiveCompressionLevel.Fastest });
            var destination = TestFiles.PathFor("case-" + format.Id);
            await Archives.ExtractAsync(await Archives.OpenAsync(archive), null, destination);
            Check.Equal("upper", File.ReadAllText(Path.Combine(destination, "case", "Name.txt")), $"{format.Id} upper");
            Check.Equal("lower", File.ReadAllText(Path.Combine(destination, "case", "name.txt")), $"{format.Id} lower");
        }
    }

    private static string CreateSampleFolder()
    {
        var root = Path.Combine(TestFiles.PathFor("archives"), "sample");
        if (Directory.Exists(root)) Directory.Delete(root, true);
        Directory.CreateDirectory(Path.Combine(root, "texts"));
        Directory.CreateDirectory(Path.Combine(root, "empty"));
        var text = new StringBuilder();
        for (var line = 0; line < RepeatedLines; line++)
            text.AppendLine($"Line {line}: Fedia Morge packs this text very small.");
        File.WriteAllText(Path.Combine(root, "texts", "notes.txt"), text.ToString());
        File.WriteAllText(Path.Combine(root, "texts", "Привет.txt"), "Юникод в имени файла");
        var random = new byte[RandomBytes];
        new Random(1).NextBytes(random);
        File.WriteAllBytes(Path.Combine(root, "random.bin"), random);
        return root;
    }
}
