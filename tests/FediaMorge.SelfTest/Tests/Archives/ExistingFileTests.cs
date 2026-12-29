// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Enums;
using FediaMorge.Archives.Helpers;
using FediaMorge.Archives.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Archives;

/// <summary>Unpacking into a folder that already has files of the same name never loses them unasked.</summary>
internal static class ExistingFileTests
{
    private const string FileName = "note.txt";
    private const string OldText = "the user's own file";
    private const string NewText = "from the archive";
    private const string OtherFileName = "other.txt";

    private static readonly ArchiveService Archives = new();

    [SelfTest]
    public static async Task KeepsBothUnlessToldOtherwise()
    {
        await ForEveryFormatAsync("keep", async (contents, destination, format) =>
        {
            Check.Equal(1, await Archives.CountExistingFilesAsync(contents, null, destination),
                $"{format}: collisions");
            await Archives.ExtractAsync(contents, null, destination);
            Check.Equal(OldText, Read(destination, FileName), $"{format}: existing file untouched");
            Check.Equal(NewText, Read(destination, "note (2).txt"), $"{format}: new file numbered");
        });
    }

    [SelfTest]
    public static async Task ReplacesWhenAsked()
    {
        await ForEveryFormatAsync("replace", async (contents, destination, format) =>
        {
            await Archives.ExtractAsync(contents, null, destination, ExistingFileAction.Replace);
            Check.Equal(NewText, Read(destination, FileName), $"{format}: file replaced");
            Check.Equal(2, Directory.GetFiles(destination).Length, $"{format}: no copies or temporary files left");
        });
    }

    [SelfTest]
    public static async Task SkipsWhenAskedAndStillUnpacksTheRest()
    {
        await ForEveryFormatAsync("skip", async (contents, destination, format) =>
        {
            await Archives.ExtractAsync(contents, null, destination, ExistingFileAction.Skip);
            Check.Equal(OldText, Read(destination, FileName), $"{format}: existing file untouched");
            Check.Equal(NewText, Read(destination, OtherFileName), $"{format}: the file after it unpacked intact");
            Check.Equal(2, Directory.GetFiles(destination).Length, $"{format}: nothing else written");
        });
    }

    [SelfTest]
    public static void FailedWriteKeepsTheExistingFile()
    {
        var destination = FreshFolder("existing-failure");
        File.WriteAllText(Path.Combine(destination, FileName), OldText);
        var target = new ExtractionTarget(destination, ExistingFileAction.Replace);
        var isReported = false;
        try
        {
            target.WriteFile(FileName, null, output =>
            {
                output.WriteByte(0);
                throw new InvalidDataException("damaged");
            });
        }
        catch (InvalidDataException)
        {
            isReported = true;
        }

        Check.That(isReported, "damage reported");
        Check.Equal(OldText, Read(destination, FileName), "existing file survives a damaged archive");
        Check.Equal(1, Directory.GetFiles(destination).Length, "temporary file removed");
    }

    [SelfTest]
    public static void RepeatedEntriesReplaceTheirEarlierVersion()
    {
        var destination = FreshFolder("existing-repeated");
        var target = new ExtractionTarget(destination, ExistingFileAction.KeepBoth);
        target.WriteFile(FileName, null, output => output.Write("old"u8));
        target.WriteFile(FileName, null, output => output.Write("new"u8));
        Check.Equal("new", Read(destination, FileName), "last version wins, as in an updated TAR");
        Check.Equal(1, Directory.GetFiles(destination).Length, "one file");
    }

    private static async Task ForEveryFormatAsync(string name, Func<ArchiveContents, string, string, Task> test)
    {
        foreach (var format in Archives.CreatableFormats)
        {
            var source = FreshFolder($"existing-{name}-source-{format.Id}");
            var sources = new[] { Path.Combine(source, FileName), Path.Combine(source, OtherFileName) };
            foreach (var path in sources) File.WriteAllText(path, NewText);
            var archive = Path.Combine(source, "archive" + format.Extension);
            await Archives.CreateAsync(new ArchiveCreateOptions
                { Sources = sources, OutputPath = archive, Format = format });

            var destination = FreshFolder($"existing-{name}-out-{format.Id}");
            File.WriteAllText(Path.Combine(destination, FileName), OldText);
            await test(await Archives.OpenAsync(archive), destination, format.Id);
        }
    }

    private static string Read(string folder, string fileName)
    {
        return File.ReadAllText(Path.Combine(folder, fileName));
    }

    private static string FreshFolder(string name)
    {
        var folder = Path.Combine(TestFiles.PathFor("archives"), name);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        Directory.CreateDirectory(folder);
        return folder;
    }
}
