// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Archives.Helpers.SevenZip.SevenZipConstants;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>
///     Parses the file list of a 7z header (names, which entries have data, folders, times, attributes) and gives each
///     file with data its stream: the n-th such file gets the n-th file stream of the folders, in order.
/// </summary>
internal static class SevenZipFilesReader
{
    private const int FileLimit = 1 << 24;

    public static IReadOnlyList<SevenZipItem> Read(SevenZipHeaderReader reader, SevenZipStreamsInfo streams)
    {
        var count = reader.ReadCount(FileLimit);
        var items = Enumerable.Range(0, count).Select(_ => new SevenZipItem()).ToList();
        bool[] emptyFile = [];
        for (var type = reader.ReadNumber(); type != End; type = reader.ReadNumber())
        {
            var size = reader.ReadCount();
            var next = reader.Position + size;
            switch ((int)type)
            {
                case EmptyStream:
                    var empty = reader.ReadBitVector(count);
                    for (var index = 0; index < count; index++) items[index].HasStream = !empty[index];
                    break;
                case EmptyFile:
                    emptyFile = reader.ReadBitVector(items.Count(item => !item.HasStream));
                    break;
                case Anti:
                    MarkAnti(reader, items);
                    break;
                case Name:
                    if (reader.ReadByte() != 0)
                        throw new NotSupportedException("This 7z archive uses an unsupported header layout.");
                    foreach (var item in items) item.Name = reader.ReadName();
                    break;
                case ModificationTime:
                    ReadTimes(reader, items);
                    break;
            }

            reader.Position = next;
        }

        MarkDirectories(items, emptyFile);
        AssignStreams(items, streams);
        return items;
    }

    private static void MarkAnti(SevenZipHeaderReader reader, List<SevenZipItem> items)
    {
        var emptyItems = items.Where(item => !item.HasStream).ToList();
        var anti = reader.ReadBitVector(emptyItems.Count);
        for (var index = 0; index < emptyItems.Count; index++) emptyItems[index].IsAnti = anti[index];
    }

    private static void ReadTimes(SevenZipHeaderReader reader, List<SevenZipItem> items)
    {
        var defined = reader.ReadDefinedVector(items.Count);
        if (reader.ReadByte() != 0)
            throw new NotSupportedException("This 7z archive uses an unsupported header layout.");
        for (var index = 0; index < items.Count; index++)
        {
            if (!defined[index]) continue;
            var fileTime = reader.ReadUInt64();
            items[index].Modified = fileTime <= (ulong)DateTime.MaxValue.ToFileTimeUtc()
                ? DateTimeOffset.FromFileTime((long)fileTime)
                : null;
        }
    }

    /// <summary>An entry without data is a folder unless it is marked as an empty file.</summary>
    private static void MarkDirectories(List<SevenZipItem> items, bool[] emptyFile)
    {
        var emptyIndex = 0;
        foreach (var item in items)
        {
            if (item.HasStream)
            {
                item.IsDirectory = false;
                continue;
            }

            var isEmptyFile = emptyIndex < emptyFile.Length && emptyFile[emptyIndex];
            item.IsDirectory = !isEmptyFile;
            emptyIndex++;
        }
    }

    private static void AssignStreams(List<SevenZipItem> items, SevenZipStreamsInfo streams)
    {
        var folder = 0;
        var inFolder = 0;
        var stream = 0;
        foreach (var item in items.Where(item => item.HasStream))
        {
            while (folder < streams.Folders.Count && inFolder >= streams.StreamsPerFolder[folder])
            {
                folder++;
                inFolder = 0;
            }

            if (folder >= streams.Folders.Count || stream >= streams.StreamSizes.Count)
                throw new InvalidDataException("The 7z header is damaged (more files than data).");
            item.FolderIndex = folder;
            item.Size = streams.StreamSizes[stream];
            item.Crc = streams.StreamCrcs[stream];
            inFolder++;
            stream++;
        }
    }
}
