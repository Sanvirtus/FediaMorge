// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Shell.Interfaces;

/// <summary>Manages the Windows Explorer right-click menu entries.</summary>
public interface IShellIntegrationService
{
    /// <summary>Installs or refreshes the "Convert to" / "Open in FediaMorge" entries for all supported file types.</summary>
    void Register(ShellRegistration registration);

    /// <summary>Removes every registry key FediaMorge created.</summary>
    void Unregister();

    /// <summary>True when the context menu is currently installed.</summary>
    bool IsRegistered();

    /// <summary>True when the menu is installed for <paramref name="extension" /> (e.g. ".mp3").</summary>
    bool IsRegisteredFor(string extension);

    /// <summary>The FediaMorge.exe the installed menu launches, or null when the menu is not installed.</summary>
    string? GetRegisteredExecutablePath();
}
