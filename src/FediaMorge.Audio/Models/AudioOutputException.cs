// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Audio.Models;

/// <summary>The system has no usable sound output, or refused to play.</summary>
public sealed class AudioOutputException(string message, Exception? inner = null) : Exception(message, inner);
