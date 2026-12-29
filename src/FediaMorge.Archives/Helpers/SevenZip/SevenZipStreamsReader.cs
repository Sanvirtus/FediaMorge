// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Archives.Helpers.SevenZip.SevenZipConstants;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>Parses the "streams info" of a 7z header: packed streams, folders (coder chains) and per-file streams.</summary>
internal static class SevenZipStreamsReader
{
    private const int CountLimit = 1 << 24;

    /// <summary>Reads a streams info block, from the id after its opening id up to and including its end.</summary>
    public static SevenZipStreamsInfo Read(SevenZipHeaderReader reader)
    {
        var info = new SevenZipStreamsInfo();
        var id = reader.ReadNumber();
        if (id == PackInfo)
        {
            ReadPackInfo(reader, info);
            id = reader.ReadNumber();
        }

        if (id == UnpackInfo)
        {
            ReadUnpackInfo(reader, info);
            id = reader.ReadNumber();
        }

        info.StreamsPerFolder = Enumerable.Repeat(1, info.Folders.Count).ToArray();
        if (id == SubStreamsInfo)
        {
            ReadSubStreams(reader, info);
            id = reader.ReadNumber();
        }
        else
        {
            foreach (var folder in info.Folders)
            {
                info.StreamSizes.Add(folder.UnpackSize);
                info.StreamCrcs.Add(folder.UnpackCrc);
            }
        }

        return id == End ? info : throw Damaged();
    }

    private static void ReadPackInfo(SevenZipHeaderReader reader, SevenZipStreamsInfo info)
    {
        info.PackPosition = (long)reader.ReadNumber();
        var count = reader.ReadCount(CountLimit);
        info.PackSizes = new long[count];
        for (var id = reader.ReadNumber(); id != End; id = reader.ReadNumber())
        {
            if (id == Size)
            {
                for (var index = 0; index < count; index++)
                    info.PackSizes[index] = (long)reader.ReadNumber();
            }
            else if (id == Crc) reader.ReadDigests(count);
            else throw Damaged();
        }
    }

    private static void ReadUnpackInfo(SevenZipHeaderReader reader, SevenZipStreamsInfo info)
    {
        reader.Expect(Folder);
        var count = reader.ReadCount(CountLimit);
        if (reader.ReadByte() != 0)
            throw new NotSupportedException("This 7z archive uses an unsupported header layout.");
        var folders = new List<SevenZipFolder>(count);
        var packedStream = 0;
        for (var index = 0; index < count; index++)
        {
            var folder = ReadFolder(reader);
            folder.FirstPackedStream = packedStream;
            packedStream += folder.PackedStreams.Count;
            folders.Add(folder);
        }

        reader.Expect(CodersUnpackSize);
        foreach (var folder in folders)
        {
            folder.UnpackSizes = new long[folder.Coders.Sum(coder => coder.OutStreamCount)];
            for (var output = 0; output < folder.UnpackSizes.Length; output++)
                folder.UnpackSizes[output] = (long)reader.ReadNumber();
        }

        for (var id = reader.ReadNumber(); id != End; id = reader.ReadNumber())
        {
            if (id != Crc) throw Damaged();
            var crcs = reader.ReadDigests(count);
            for (var index = 0; index < count; index++) folders[index].UnpackCrc = crcs[index];
        }

        info.Folders = folders;
    }

    private static SevenZipFolder ReadFolder(SevenZipHeaderReader reader)
    {
        const int CoderLimit = 64;
        var coders = new List<SevenZipCoder>();
        var coderCount = reader.ReadCount(CoderLimit);
        for (var index = 0; index < coderCount; index++)
        {
            var flags = reader.ReadByte();
            if ((flags & CoderHasAlternatives) != 0)
                throw new NotSupportedException("This 7z archive uses an unsupported coder layout.");
            var methodId = reader.ReadBytes(flags & CoderIdSizeMask).ToArray();
            var isComplex = (flags & CoderIsComplex) != 0;
            var inCount = isComplex ? reader.ReadCount(CoderLimit) : 1;
            var outCount = isComplex ? reader.ReadCount(CoderLimit) : 1;
            var properties = (flags & CoderHasProperties) != 0
                ? reader.ReadBytes(reader.ReadCount(CountLimit)).ToArray()
                : [];
            coders.Add(new SevenZipCoder(methodId, inCount, outCount, properties));
        }

        var totalIn = coders.Sum(coder => coder.InStreamCount);
        var totalOut = coders.Sum(coder => coder.OutStreamCount);
        var bindPairs = new List<SevenZipBindPair>();
        for (var index = 0; index < totalOut - 1; index++)
            bindPairs.Add(new SevenZipBindPair(reader.ReadCount(totalIn - 1), reader.ReadCount(totalOut - 1)));

        var packedCount = totalIn - bindPairs.Count;
        var packedStreams = new List<int>();
        if (packedCount == 1)
        {
            packedStreams.Add(Enumerable.Range(0, totalIn)
                .First(input => bindPairs.All(pair => pair.InIndex != input)));
        }
        else
        {
            for (var index = 0; index < packedCount; index++)
                packedStreams.Add(reader.ReadCount(totalIn - 1));
        }

        return new SevenZipFolder { Coders = coders, BindPairs = bindPairs, PackedStreams = packedStreams };
    }

    private static void ReadSubStreams(SevenZipHeaderReader reader, SevenZipStreamsInfo info)
    {
        var id = reader.ReadNumber();
        if (id == NumUnpackStream)
        {
            for (var index = 0; index < info.Folders.Count; index++)
                info.StreamsPerFolder[index] = reader.ReadCount(CountLimit);
            id = reader.ReadNumber();
        }

        var hasSizes = id == Size;
        for (var index = 0; index < info.Folders.Count; index++)
        {
            var count = info.StreamsPerFolder[index];
            if (count == 0) continue;
            long sum = 0;
            for (var stream = 0; stream < count - 1 && hasSizes; stream++)
            {
                var size = (long)reader.ReadNumber();
                info.StreamSizes.Add(size);
                sum += size;
            }

            if (!hasSizes && count > 1) throw Damaged();
            info.StreamSizes.Add(info.Folders[index].UnpackSize - sum);
        }

        if (hasSizes) id = reader.ReadNumber();
        ReadSubStreamCrcs(reader, info, id);
    }

    /// <summary>A folder with one file and a folder CRC uses that CRC; the CRCs of all other files are listed.</summary>
    private static void ReadSubStreamCrcs(SevenZipHeaderReader reader, SevenZipStreamsInfo info, ulong id)
    {
        bool KnownFromFolder(int folder)
        {
            return info.StreamsPerFolder[folder] == 1 && info.Folders[folder].UnpackCrc is not null;
        }

        var unknownCount = Enumerable.Range(0, info.Folders.Count).Where(folder => !KnownFromFolder(folder))
            .Sum(folder => info.StreamsPerFolder[folder]);
        uint?[] listed = [];
        for (; id != End; id = reader.ReadNumber())
        {
            if (id == Crc) listed = reader.ReadDigests(unknownCount);
            else throw Damaged();
        }

        var next = 0;
        for (var folder = 0; folder < info.Folders.Count; folder++)
        {
            if (KnownFromFolder(folder))
            {
                info.StreamCrcs.Add(info.Folders[folder].UnpackCrc);
                continue;
            }

            for (var stream = 0; stream < info.StreamsPerFolder[folder]; stream++)
                info.StreamCrcs.Add(next < listed.Length ? listed[next++] : null);
        }
    }

    private static InvalidDataException Damaged()
    {
        return new InvalidDataException("The 7z header is damaged.");
    }
}
