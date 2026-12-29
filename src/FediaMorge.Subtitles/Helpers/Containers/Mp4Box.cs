// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>An ISO-BMFF box: four-character type plus the location of its payload.</summary>
/// <param name="Type">Four-character code such as "moov" or "trak".</param>
/// <param name="PayloadStart">Absolute position of the first payload byte.</param>
/// <param name="PayloadSize">Payload size in bytes (header excluded).</param>
internal readonly record struct Mp4Box(string Type, long PayloadStart, long PayloadSize);
