// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.IO.Compression;
using FediaMorge.Compression.Helpers;
using static FediaMorge.Archives.Helpers.SevenZip.SevenZipConstants;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>
///     Builds the stream that decodes a 7z folder: starting from the folder's final output, each coder gets its inputs
///     either from another coder (bind pairs) or from a packed stream in the archive file.
/// </summary>
internal static class SevenZipFolderDecoder
{
    private const int Bcj2StreamCount = 4;

    /// <summary>Opens folder <paramref name="folderIndex" />; <paramref name="archive" /> must stay open while it is read.</summary>
    public static Stream Open(Stream archive, SevenZipStreamsInfo streams, int folderIndex)
    {
        var folder = streams.Folders[folderIndex];
        return OpenOutput(archive, streams, folder, folder.MainOutStream);
    }

    private static Stream OpenOutput(Stream archive, SevenZipStreamsInfo streams, SevenZipFolder folder, int outIndex)
    {
        var firstIn = 0;
        var firstOut = 0;
        foreach (var coder in folder.Coders)
        {
            if (outIndex < firstOut + coder.OutStreamCount)
            {
                if (coder.OutStreamCount != 1) throw Unsupported(coder.MethodId);
                var inputs = new List<Stream>();
                for (var input = firstIn; input < firstIn + coder.InStreamCount; input++)
                    inputs.Add(OpenInput(archive, streams, folder, input));
                return CreateCoder(coder, inputs, folder.UnpackSizes[outIndex]);
            }

            firstIn += coder.InStreamCount;
            firstOut += coder.OutStreamCount;
        }

        throw new InvalidDataException("The 7z header is damaged.");
    }

    private static Stream OpenInput(Stream archive, SevenZipStreamsInfo streams, SevenZipFolder folder, int inIndex)
    {
        foreach (var pair in folder.BindPairs)
        {
            if (pair.InIndex == inIndex)
                return OpenOutput(archive, streams, folder, pair.OutIndex);
        }

        var packed = folder.FirstPackedStream + IndexOf(folder.PackedStreams, inIndex);
        var offset = SignatureHeaderSize + streams.PackPosition + streams.PackSizes.Take(packed).Sum();
        return new BoundedReadStream(archive, offset, streams.PackSizes[packed]);
    }

    private static Stream CreateCoder(SevenZipCoder coder, List<Stream> inputs, long unpackSize)
    {
        var method = coder.MethodId.AsSpan();
        if (method.SequenceEqual(Bcj2Method) && inputs.Count == Bcj2StreamCount)
            return new Bcj2DecoderStream(inputs[0], inputs[1], inputs[2], inputs[3], unpackSize);
        if (inputs.Count != 1 && !method.SequenceEqual(AesMethod)) throw Unsupported(coder.MethodId);
        var input = inputs[0];
        if (method.SequenceEqual(CopyMethod)) return input;
        if (method.SequenceEqual(Lzma2Method))
        {
            if (coder.Properties.Length < 1) throw new InvalidDataException("The 7z header is damaged.");
            return new Lzma2DecoderStream(input, Lzma2DecoderStream.DictionarySizeFromProperty(coder.Properties[0]),
                unpackSize);
        }

        if (method.SequenceEqual(LzmaMethod)) return new LzmaDecoderStream(input, coder.Properties, unpackSize);
        if (method.SequenceEqual(BcjX86Method)) return new BcjX86DecoderStream(input);
        if (method.SequenceEqual(DeflateMethod)) return new DeflateStream(input, CompressionMode.Decompress);
        if (method.SequenceEqual(AesMethod))
            throw new NotSupportedException("Password-protected 7z archives cannot be opened yet.");
        throw Unsupported(coder.MethodId);
    }

    private static int IndexOf(IReadOnlyList<int> list, int value)
    {
        for (var index = 0; index < list.Count; index++)
        {
            if (list[index] == value)
                return index;
        }

        throw new InvalidDataException("The 7z header is damaged.");
    }

    private static NotSupportedException Unsupported(byte[] methodId)
    {
        return new NotSupportedException(
            $"This 7z archive uses a compression method Fedia Morge cannot read yet ({Convert.ToHexString(methodId)}).");
    }
}
