// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Marks a public static method (sync or async) as a self-test.</summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class SelfTestAttribute : Attribute;
