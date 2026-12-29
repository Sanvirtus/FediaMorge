// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>A 2-second MP4 with one video and two audio tracks (created once per run).</summary>
internal static class SyntheticClip
{
    private const int DurationSeconds = 2;

    private static readonly Lazy<string> LazyPath = new(Create);

    /// <summary>Where the clip is.</summary>
    public static string FilePath => LazyPath.Value;

    private static string Create()
    {
        var path = TestFiles.PathFor("synthetic.mp4");
        try
        {
            SyntheticMediaWriter.Write(path, DurationSeconds);
            return path;
        }
        catch (Exception exception) when (exception is COMException or DllNotFoundException)
        {
            // Windows Server / N editions may lack the Media Foundation encoders needed to build the test clip.
            throw new SelfTestSkippedException($"Media Foundation encoders unavailable ({exception.Message})");
        }
    }
}
