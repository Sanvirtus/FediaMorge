// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Models;

/// <summary>Remembered position and size of a window, in physical screen pixels.</summary>
public sealed class WindowPlacement
{
    /// <summary>Left edge.</summary>
    public int X { get; set; }

    /// <summary>Top edge.</summary>
    public int Y { get; set; }

    /// <summary>Width of the restored (non-maximized) window.</summary>
    public int Width { get; set; }

    /// <summary>Height of the restored (non-maximized) window.</summary>
    public int Height { get; set; }

    /// <summary>Whether the window was maximized when it closed.</summary>
    public bool IsMaximized { get; set; }
}
