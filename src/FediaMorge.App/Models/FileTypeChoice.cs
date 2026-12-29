// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Models;

/// <summary>One "Save as type" entry of a save dialog.</summary>
/// <param name="Description">What the user sees, e.g. "M3U playlist".</param>
/// <param name="Extensions">Extensions including the dot; the first is the default.</param>
public sealed record FileTypeChoice(string Description, IReadOnlyList<string> Extensions);
