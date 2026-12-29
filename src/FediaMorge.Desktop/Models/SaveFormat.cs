// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Desktop.Models;

/// <summary>A format offered when a file is saved.</summary>
/// <param name="Name">The name the user sees.</param>
/// <param name="Extensions">Its file extensions with the dot, the usual one first.</param>
public sealed record SaveFormat(string Name, IReadOnlyList<string> Extensions);
