// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Enums;

/// <summary>The compression wrapped around a whole TAR archive.</summary>
public enum StreamCompression
{
    /// <summary>A plain .tar.</summary>
    None,

    /// <summary>.tar.gz / .tgz (Deflate).</summary>
    Gzip,

    /// <summary>.tar.br (Brotli: noticeably smaller than gzip).</summary>
    Brotli
}
