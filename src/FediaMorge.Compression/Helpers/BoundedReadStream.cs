// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     A window onto part of a seekable stream (a packed stream inside an archive). It seeks before every read, so
///     several windows onto one file can be read in turns. The underlying stream is left open.
/// </summary>
public sealed class BoundedReadStream(Stream inner, long offset, long length) : ReadOnlyDecoderStream
{
    private long _done;

    /// <inheritdoc />
    protected override int ReadCore(Span<byte> buffer)
    {
        var count = (int)Math.Min(buffer.Length, length - _done);
        if (count <= 0) return 0;
        inner.Position = offset + _done;
        var read = inner.Read(buffer[..count]);
        if (read == 0) throw new InvalidDataException("The archive ends too early.");
        _done += read;
        return read;
    }
}
