// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Thrown when a self-test check fails.</summary>
internal sealed class CheckFailedException(string message) : Exception(message);
