// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Thrown by a test that cannot run on this machine (e.g. a missing optional codec or model).</summary>
internal sealed class SelfTestSkippedException(string reason) : Exception(reason);
