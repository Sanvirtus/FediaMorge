// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Presentation.Enums;

/// <summary>TBPFLAG values for the taskbar button progress indicator.</summary>
public enum TaskbarProgressState
{
    /// <summary>No progress shown.</summary>
    None = 0x0,

    /// <summary>Pulsing bar of unknown length.</summary>
    Indeterminate = 0x1,

    /// <summary>Green bar.</summary>
    Normal = 0x2,

    /// <summary>Red bar.</summary>
    Error = 0x4,

    /// <summary>Yellow bar.</summary>
    Paused = 0x8
}
