// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Models;

/// <summary>Progress report for a running conversion.</summary>
/// <param name="Fraction">0..1, or null when the total is unknown.</param>
/// <param name="Stage">Stage of the work.</param>
public sealed record ConversionProgress(double? Fraction, ConversionStage Stage);
