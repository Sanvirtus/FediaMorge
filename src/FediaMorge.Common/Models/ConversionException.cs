// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Models;

/// <summary>Raised when a conversion fails; the message is safe to show to users.</summary>
/// <param name="message">User-facing description of the failure.</param>
/// <param name="inner">The underlying technical exception, if any.</param>
public sealed class ConversionException(string message, Exception? inner = null) : Exception(message, inner);
