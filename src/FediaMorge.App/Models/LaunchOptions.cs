// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Enums;

namespace FediaMorge.App.Models;

/// <summary>Parsed command line.</summary>
/// <param name="Mode">What to do.</param>
/// <param name="FilePath">The file to open or convert, if any.</param>
/// <param name="FormatId">Target format id for background conversions.</param>
public sealed record LaunchOptions(LaunchMode Mode, string? FilePath, string? FormatId);
