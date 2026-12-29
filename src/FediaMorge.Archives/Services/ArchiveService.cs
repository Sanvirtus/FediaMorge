// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Helpers;
using FediaMorge.Common.Helpers;

namespace FediaMorge.Archives.Services;

/// <summary>Opens, unpacks and creates archives through the format handlers in <see cref="ArchiveFormats" />.</summary>
public sealed class ArchiveService : IArchiveService
{
    private const string PartialSuffix = ".part";
    private const int FirstDuplicateNumber = 2;

    /// <inheritdoc />
    public IReadOnlyList<ArchiveFormat> CreatableFormats { get; } =
        ArchiveFormats.Handlers.Select(handler => handler.Format).Where(format => format.CanCreate).ToList();

    /// <inheritdoc />
    public IReadOnlyList<string> Extensions => ArchiveFormats.Extensions;

    /// <inheritdoc />
    public bool IsArchive(string path)
    {
        return ArchiveFormats.Find(path) is not null;
    }

    /// <inheritdoc />
    public Task<ArchiveContents> OpenAsync(string archivePath, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var handler = HandlerFor(archivePath);
            var entries = ArchivePaths.WithImpliedFolders(handler.List(archivePath, cancellationToken));
            return new ArchiveContents(archivePath, handler.Format, entries, new FileInfo(archivePath).Length);
        }, cancellationToken);
    }

    /// <inheritdoc />
    public Task ExtractAsync(ArchiveContents contents, IReadOnlyCollection<string>? selectedPaths, string destination,
        ExistingFileAction existingFiles = ExistingFileAction.KeepBoth, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            bool Include(ArchiveEntry entry)
            {
                return IsSelected(entry, selectedPaths);
            }

            var totalBytes = contents.Entries.Where(Include).Sum(entry => entry.Size);
            Directory.CreateDirectory(destination);
            HandlerFor(contents.ArchivePath).Extract(contents.ArchivePath, Include,
                new ExtractionTarget(destination, existingFiles), new ArchiveProgress(totalBytes, progress),
                cancellationToken);
            progress?.Report(1);
        }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> CountExistingFilesAsync(ArchiveContents contents, IReadOnlyCollection<string>? selectedPaths,
        string destination, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            if (!Directory.Exists(destination)) return 0;
            return contents.Entries.Where(entry => !entry.IsDirectory && IsSelected(entry, selectedPaths))
                .Select(entry => ArchivePaths.ResolveInside(destination, entry.Path))
                .Distinct(FileNameComparison.Comparer)
                .Count(path =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    return File.Exists(path);
                });
        }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<string> ExtractForViewingAsync(ArchiveContents contents, string entryPath,
        CancellationToken cancellationToken = default)
    {
        var folder = Path.Combine(AppPaths.TempDirectory, ArchiveConstants.ViewingFolderName,
            Guid.NewGuid().ToString("N"));
        await ExtractAsync(contents, [entryPath], folder, cancellationToken: cancellationToken);
        return ArchivePaths.ResolveInside(folder, entryPath);
    }

    /// <inheritdoc />
    public Task CreateAsync(ArchiveCreateOptions options, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var files = ArchiveSourceCollector.Collect(options.Sources, options.OutputPath);
            var partialPath = options.OutputPath + PartialSuffix;
            try
            {
                var tracker = new ArchiveProgress(files.Sum(file => file.Size), progress);
                ArchiveFormats.For(options.Format)
                    .Create(partialPath, files, options.Level, tracker, cancellationToken);
                File.Move(partialPath, options.OutputPath, true);
                progress?.Report(1);
            }
            finally
            {
                if (File.Exists(partialPath)) File.Delete(partialPath);
            }
        }, cancellationToken);
    }

    /// <inheritdoc />
    public string SuggestExtractFolder(string archivePath)
    {
        var parent = Path.GetDirectoryName(Path.GetFullPath(archivePath))!;
        return Unique(Path.Combine(parent, ArchiveFormats.NameWithoutExtension(archivePath)), string.Empty);
    }

    /// <inheritdoc />
    public string SuggestArchivePath(IReadOnlyList<string> sources, ArchiveFormat format)
    {
        var first = Path.GetFullPath(sources[0]).TrimEnd(Path.DirectorySeparatorChar);
        var parent = Path.GetDirectoryName(first) ?? first;
        var name = sources.Count == 1 && File.Exists(first) ? Path.GetFileNameWithoutExtension(first)
            : sources.Count == 1 ? Path.GetFileName(first) : Path.GetFileName(parent);
        if (string.IsNullOrEmpty(name)) name = "Archive";
        return Unique(Path.Combine(parent, name), format.Extension);
    }

    /// <inheritdoc />
    public string FreeArchivePath(string pathWithoutExtension, ArchiveFormat format)
    {
        return Unique(pathWithoutExtension, format.Extension);
    }

    /// <inheritdoc />
    public void DeleteViewingFiles()
    {
        var folder = Path.Combine(AppPaths.TempDirectory, ArchiveConstants.ViewingFolderName);
        try
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // A file still open in another program stays until the next start.
        }
    }

    private static bool IsSelected(ArchiveEntry entry, IReadOnlyCollection<string>? selectedPaths)
    {
        return selectedPaths is null ||
               selectedPaths.Any(selected => ArchivePaths.IsSameOrInside(entry.Path, selected));
    }

    private static IArchiveHandler HandlerFor(string archivePath)
    {
        return ArchiveFormats.Find(archivePath) ??
               throw new NotSupportedException(
                   $"\"{Path.GetFileName(archivePath)}\" is not an archive Fedia Morge can open.");
    }

    private static string Unique(string pathWithoutExtension, string extension)
    {
        var candidate = pathWithoutExtension + extension;
        for (var number = FirstDuplicateNumber; File.Exists(candidate) || Directory.Exists(candidate); number++)
            candidate = $"{pathWithoutExtension} ({number}){extension}";

        return candidate;
    }
}
