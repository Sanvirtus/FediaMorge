// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Enums;

/// <summary>Lifecycle of one file in the background conversion queue.</summary>
public enum ConversionJobState
{
    /// <summary>Waiting for a free conversion slot.</summary>
    Queued,

    /// <summary>Converting.</summary>
    Running,

    /// <summary>Paused by the user.</summary>
    Paused,

    /// <summary>Finished successfully.</summary>
    Completed,

    /// <summary>Finished with an error.</summary>
    Failed,

    /// <summary>Stopped by the user.</summary>
    Cancelled
}
