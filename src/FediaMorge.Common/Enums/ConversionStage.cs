// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Enums;

/// <summary>Stage of a running conversion, used for progress reporting.</summary>
public enum ConversionStage
{
    /// <summary>Reading and analyzing the input.</summary>
    Preparing,

    /// <summary>Extracting or translating subtitles.</summary>
    Translating,

    /// <summary>Encoding the output.</summary>
    Encoding,

    /// <summary>Writing and moving the final file.</summary>
    Finalizing
}
