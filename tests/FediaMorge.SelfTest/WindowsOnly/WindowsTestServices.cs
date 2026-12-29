// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Media.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>The services that need Windows, wired the same way as in the app.</summary>
internal static class WindowsTestServices
{
    public static VideoConversionService Video => new(TestServices.Subtitles, TestServices.Translation);
}
