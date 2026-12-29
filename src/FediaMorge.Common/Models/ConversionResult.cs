// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Models;

/// <summary>Result of a finished conversion.</summary>
/// <param name="OutputPath">The main output file.</param>
/// <param name="AdditionalFiles">Side-car files (e.g. extracted or translated subtitles).</param>
/// <param name="Warnings">Non-fatal issues, e.g. tracks that had to be dropped.</param>
public sealed record ConversionResult(
    string OutputPath,
    IReadOnlyList<string> AdditionalFiles,
    IReadOnlyList<string> Warnings);
