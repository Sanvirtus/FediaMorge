// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Services;

namespace FediaMorge.FFmpeg.Models;

/// <summary>ffmpeg is not installed on this computer. The message tells the user how to install it.</summary>
public sealed class FFmpegMissingException()
    : Exception(LocalizationService.Instance.Format("FFmpeg_Missing", InstallCommand))
{
    private static string InstallCommand => OperatingSystem.IsMacOS() ? "brew install ffmpeg"
        : OperatingSystem.IsWindows() ? "winget install ffmpeg" : "sudo apt install ffmpeg";
}
