// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Desktop.Models;

/// <summary>A text the user is asked for.</summary>
/// <param name="Label">The text above the box.</param>
/// <param name="Value">What the box contains at first.</param>
/// <param name="IsValid">Decides whether a text can be accepted; null accepts everything.</param>
public sealed record PromptField(string Label, string? Value = null, Func<string, bool>? IsValid = null);
