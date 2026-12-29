// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>Parameters of one transcoding attempt.</summary>
/// <param name="InputPath">Source file.</param>
/// <param name="OutputPath">Destination file (its extension selects the container).</param>
/// <param name="Profile">Target codecs.</param>
/// <param name="AudioSelection">Audio tracks to keep.</param>
/// <param name="AllowStreamCopy">Pass compatible streams through unchanged.</param>
/// <param name="UseHardware">Allow GPU encoders/decoders.</param>
internal sealed record TranscodeJob(
    string InputPath,
    string OutputPath,
    TranscodeProfile Profile,
    TrackSelection AudioSelection,
    bool AllowStreamCopy,
    bool UseHardware);
