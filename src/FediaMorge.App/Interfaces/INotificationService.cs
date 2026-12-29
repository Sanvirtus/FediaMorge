// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Interfaces;

/// <summary>Windows toast notifications.</summary>
public interface INotificationService
{
    /// <summary>Registers the app with the Windows notification platform (call once at startup, in every launch mode).</summary>
    void Initialize();

    /// <summary>
    ///     "<paramref name="fileCount" /> files converted" after the background window closed itself; clicking opens the
    ///     last output and a button shows it in Explorer.
    /// </summary>
    void ShowBatchCompleted(int fileCount, string lastOutputPath);

    /// <summary>Releases the notification COM server when the process exits.</summary>
    void Shutdown();
}
