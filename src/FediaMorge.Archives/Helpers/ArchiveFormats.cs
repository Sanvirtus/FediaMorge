// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Helpers;

/// <summary>The archive formats Fedia Morge knows, and which handler reads a given file.</summary>
public static class ArchiveFormats
{
    /// <summary>Every handler, the default format for new archives first.</summary>
    public static IReadOnlyList<IArchiveHandler> Handlers { get; } =
    [
        new SevenZipArchiveHandler(),
        new ZipArchiveHandler(),
        new TarArchiveHandler(new ArchiveFormat("tar.br", "TAR.BR (Brotli)", [".tar.br", ".tbr"], true, true),
            StreamCompression.Brotli),
        new TarArchiveHandler(new ArchiveFormat("tar.gz", "TAR.GZ", [".tar.gz", ".tgz"], true, true),
            StreamCompression.Gzip),
        new TarArchiveHandler(new ArchiveFormat("tar", "TAR", [".tar"], true, false), StreamCompression.None),
        new GzipFileHandler()
    ];

    /// <summary>Every extension that opens as an archive (".tar.gz" included).</summary>
    public static IReadOnlyList<string> Extensions { get; } =
        Handlers.SelectMany(handler => handler.Format.Extensions).ToList();

    /// <summary>
    ///     The handler for <paramref name="path" /> by its extension (longest match wins: ".tar.gz" before ".gz"), or
    ///     null.
    /// </summary>
    public static IArchiveHandler? Find(string path)
    {
        var name = Path.GetFileName(path);
        return Handlers
            .SelectMany(handler => handler.Format.Extensions.Select(extension => (handler, extension)))
            .Where(pair => name.EndsWith(pair.extension, StringComparison.OrdinalIgnoreCase) &&
                           name.Length > pair.extension.Length)
            .OrderByDescending(pair => pair.extension.Length)
            .Select(pair => pair.handler)
            .FirstOrDefault();
    }

    /// <summary>The handler that writes <paramref name="format" />.</summary>
    public static IArchiveHandler For(ArchiveFormat format)
    {
        return Handlers.First(handler => handler.Format.Id == format.Id);
    }

    /// <summary>"photos.tar.gz" → "photos" (the archive name without any of its archive extensions).</summary>
    public static string NameWithoutExtension(string path)
    {
        var name = Path.GetFileName(path);
        var extension = Find(path)?.Format.Extensions
            .Where(candidate => name.EndsWith(candidate, StringComparison.OrdinalIgnoreCase))
            .MaxBy(candidate => candidate.Length);
        return extension is null ? Path.GetFileNameWithoutExtension(path) : name[..^extension.Length];
    }
}
