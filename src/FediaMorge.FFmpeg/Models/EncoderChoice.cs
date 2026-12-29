// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.FFmpeg.Models;

/// <summary>A video encoder of ffmpeg, and how to ask it for good quality.</summary>
/// <param name="Name">The name of the encoder, such as "libx264".</param>
/// <param name="QualityArguments">Its quality settings; empty when it needs a bit rate instead.</param>
internal sealed record EncoderChoice(string Name, IReadOnlyList<string> QualityArguments);
