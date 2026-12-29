// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;
using FediaMorge.Music.Helpers.Generation.Mixing;

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>Renders a song into a 16-bit stereo RIFF/WAVE file.</summary>
public static class WaveFileWriter
{
    private const int HeaderBytes = 44;
    private const int FormatChunkBytes = 16;
    private const short PcmFormat = 1;
    private const int BitsPerSample = 16;
    private const int RiffSizeOffset = 8; // the RIFF size counts everything after its own field
    private const int ChunkFrames = 8192;

    /// <summary>
    ///     Renders <paramref name="renderer" /> from its position to the end and writes it to <paramref name="output" />.
    /// </summary>
    public static async Task WriteAsync(SongRenderer renderer, Stream output, IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        var total = renderer.TotalFrames - renderer.Position;
        await output.WriteAsync(Header(total), cancellationToken).ConfigureAwait(false);
        var left = new float[ChunkFrames];
        var right = new float[ChunkFrames];
        var bytes = new byte[ChunkFrames * PcmConverter.BytesPerFrame];
        long written = 0;
        while (written < total)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frames = (int)Math.Min(ChunkFrames, total - written);
            renderer.Render(left, right, 0, frames);
            PcmConverter.WriteInt16(left, right, frames, bytes);
            await output.WriteAsync(bytes.AsMemory(0, frames * PcmConverter.BytesPerFrame), cancellationToken)
                .ConfigureAwait(false);
            written += frames;
            progress?.Report(written / (double)total);
        }
    }

    private static byte[] Header(long frames)
    {
        var dataBytes = (int)Math.Min(int.MaxValue - HeaderBytes, frames * PcmConverter.BytesPerFrame);
        var header = new byte[HeaderBytes];
        var span = header.AsSpan();
        Encoding.ASCII.GetBytes("RIFF").CopyTo(span);
        BinaryPrimitives.WriteInt32LittleEndian(span[4..], HeaderBytes - RiffSizeOffset + dataBytes);
        Encoding.ASCII.GetBytes("WAVEfmt ").CopyTo(span[8..]);
        BinaryPrimitives.WriteInt32LittleEndian(span[16..], FormatChunkBytes);
        BinaryPrimitives.WriteInt16LittleEndian(span[20..], PcmFormat);
        BinaryPrimitives.WriteInt16LittleEndian(span[22..], MusicEngineConstants.Channels);
        BinaryPrimitives.WriteInt32LittleEndian(span[24..], MusicEngineConstants.SampleRate);
        BinaryPrimitives.WriteInt32LittleEndian(span[28..],
            MusicEngineConstants.SampleRate * PcmConverter.BytesPerFrame);
        BinaryPrimitives.WriteInt16LittleEndian(span[32..], PcmConverter.BytesPerFrame);
        BinaryPrimitives.WriteInt16LittleEndian(span[34..], BitsPerSample);
        Encoding.ASCII.GetBytes("data").CopyTo(span[36..]);
        BinaryPrimitives.WriteInt32LittleEndian(span[40..], dataBytes);
        return header;
    }
}
