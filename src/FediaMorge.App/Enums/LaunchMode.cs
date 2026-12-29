// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Enums;

/// <summary>How FediaMorge.exe was started.</summary>
public enum LaunchMode
{
    /// <summary>Show the main window (optionally opening a file).</summary>
    Interactive,

    /// <summary>"--convert &lt;file&gt; --to &lt;format&gt;": convert in the background (Explorer context menu).</summary>
    BackgroundConversion,

    /// <summary>"--extract &lt;archive&gt;": open the archive and unpack it next to itself (Explorer "Extract here").</summary>
    ExtractArchive,

    /// <summary>"--archive &lt;file or folder&gt;": the "Compress" window (Explorer "Add to archive").</summary>
    CreateArchive,

    /// <summary>"--register-shell": install the Explorer context menu and exit.</summary>
    RegisterShell,

    /// <summary>"--unregister-shell": remove the Explorer context menu and exit (used by uninstallers).</summary>
    UnregisterShell
}
